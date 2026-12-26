using System.Collections;
using ExcelReportLib.DSL;
using ExcelReportLib.ExpressionEngine;
using ExcelReportLib.Logger;
using ExcelReportLib.Renderer;

namespace ExcelReportLib;

/// <summary>1つのモデルとDSLから、入力順に独立したブックを生成します。</summary>
public sealed class WorkbookBatchGenerator
{
    /// <summary>ブック反復元とセル式を評価するエンジン。</summary>
    private readonly IExpressionEngine _expressions;
    /// <summary>各項目に対して独立したシートの配置を展開します。</summary>
    private readonly LayoutEngine.LayoutEngine _layout;
    /// <summary>成功した冊をそれぞれXLSXへ変換します。</summary>
    private readonly IRenderer _renderer;

    /// <summary>ブック生成器を作成します。</summary>
    /// <param name="expressions">モデルとDSLの式を評価するエンジン。</param>
    /// <param name="renderer">1冊分のシートをXLSXに変換するレンダラー。</param>
    public WorkbookBatchGenerator(IExpressionEngine? expressions = null, IRenderer? renderer = null)
    {
        _expressions = expressions ?? new ExpressionEngine.ExpressionEngine();
        _layout = new LayoutEngine.LayoutEngine(_expressions);
        _renderer = renderer ?? new XlsxRenderer();
    }

    /// <summary>DSLテキストを一度解析し、各項目のXLSXを生成します。</summary>
    /// <param name="dsl">DSLテキスト。</param>
    /// <param name="data">全ブックに共通するルートモデル。</param>
    /// <param name="options">検証、ログ、描画の設定。</param>
    /// <param name="cancellationToken">中断要求。</param>
    /// <returns>入力全体の診断と各冊の結果。</returns>
    public WorkbookBatchResult Generate(string dsl, object? data, ReportGeneratorOptions? options = null,
        CancellationToken cancellationToken = default) =>
        GenerateCore(parserOptions => DslParser.ParseFromText(dsl, parserOptions), data, options, cancellationToken);

    /// <summary>DSLファイルを一度解析し、各項目のXLSXを生成します。相対インポートはDSLファイルを基準にします。</summary>
    /// <param name="path">DSLのファイルパス。</param>
    /// <param name="data">全ブックに共通するルートモデル。</param>
    /// <param name="options">検証、ログ、描画の設定。</param>
    /// <param name="cancellationToken">中断要求。</param>
    /// <returns>入力全体の診断と各冊の結果。</returns>
    public WorkbookBatchResult GenerateFromFile(string path, object? data, ReportGeneratorOptions? options = null,
        CancellationToken cancellationToken = default) =>
        GenerateCore(parserOptions => DslParser.ParseFromFile(path, parserOptions), data, options, cancellationToken);

    /// <summary>テンプレートを一度解析し、入力順に各冊を別々に生成します。</summary>
    /// <param name="parse">DSLの文字列またはファイルを読み込む処理。</param>
    /// <param name="data">すべての冊で共有するルートモデル。</param>
    /// <param name="options">描画・診断・ログの設定。</param>
    /// <param name="token">中断要求。</param>
    /// <returns>入力全体の診断と、各冊の出力または失敗理由。</returns>
    private WorkbookBatchResult GenerateCore(Func<DslParserOptions, DslParseResult> parse, object? data,
        ReportGeneratorOptions? options, CancellationToken token)
    {
        var settings = options ?? new();
        var issues = new List<Issue>();
        var books = new List<ReportGeneratorResult>();
        var inputStage = IssueKind.LoadFile;
        void AddInputIssue(Issue issue)
        {
            issues.Add(issue);
            if (settings.Logger is { } sink)
                ReportLogger.NotifyIssue(sink, issue, inputStage == IssueKind.LoadFile ? ReportPhase.Parsing : ReportPhase.LayoutExpanding,
                    settings.RenderOptions?.DiagnosticCulture);
        }

        try
        {
            token.ThrowIfCancellationRequested();
            var parsed = parse(new() { DiagnosticCulture = settings.RenderOptions?.DiagnosticCulture, EnableSchemaValidation = settings.EnableSchemaValidation,
                TreatExpressionSyntaxErrorAsFatal = settings.TreatExpressionSyntaxErrorAsFatal });
            foreach (var issue in parsed.Issues) AddInputIssue(issue);
            if (parsed.Root is not { } workbook || issues.Any(i => i.Severity == IssueSeverity.Fatal || (i.Severity == IssueSeverity.Error && !i.InvalidElementSkipped)))
                return new(books.AsReadOnly(), issues.AsReadOnly());

            inputStage = IssueKind.ExpressionRuntimeError;
            var inputs = new List<object?>();
            if (workbook.FromExpression is { } from)
            {
                var selected = _expressions.Evaluate(from, new ExpressionContext(data, data));
                foreach (var issue in selected.Issues) AddInputIssue(issue);
                if (selected.HasError)
                    return new(books.AsReadOnly(), issues.AsReadOnly());
                if (selected.Value is not IEnumerable sequence || selected.Value is string)
                {
                    AddInputIssue(new Issue { Severity = IssueSeverity.Fatal, Kind = inputStage, Message = "workbook の from にはコレクションを指定してください。", EnglishMessage = "The workbook from expression must return a collection." });
                    return new(books.AsReadOnly(), issues.AsReadOnly());
                }

                // 列挙に途中失敗した入力を、正常な短いコレクションとして処理しない。
                foreach (var item in sequence)
                {
                    token.ThrowIfCancellationRequested();
                    inputs.Add(item);
                }
            }
            else inputs.Add(data);

            foreach (var item in inputs)
            {
                token.ThrowIfCancellationRequested();
                var culture = settings.RenderOptions?.DiagnosticCulture;
                IReportLogger logger = settings.Logger is { } sink
                    ? new BookLogger(sink, culture)
                    : new ReportLogger { DiagnosticCulture = culture };
                try
                {
                    var vars = workbook.FromExpression is null ? null
                        : new Dictionary<string, object?> { [workbook.VarName] = item };
                    var engine = culture is { TwoLetterISOLanguageName: "en" } ? _layout.ForCellDiagnostics(culture) : _layout;
                    var layout = engine.ExpandBook(workbook, new ExpressionContext(data, item, vars));
                    books.Add(ReportGenerator.RenderLayout(layout, settings, logger, new(), token,
                        new WorksheetState.WorksheetStateBuilder(books.Count), _renderer, batch: true));
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.Error(ex.Message, ReportPhase.Rendering);
                    books.Add(new(null, null, logger.GetEntries(), unhandledException: ex));
                }
            }
        }
        catch (OperationCanceledException)
        {
            foreach (var book in books) book.Output?.Dispose();
            throw;
        }
        catch (Exception ex)
        {
            AddInputIssue(new Issue { Severity = IssueSeverity.Fatal, Kind = inputStage, Message = ex.Message });
        }

        return new(books.AsReadOnly(), issues.AsReadOnly());
    }


    /// <summary>冊のログを分離し、同じ通知を外部ロガーに一度だけ転送します。</summary>
    /// <param name="sink">呼出側が指定したロガー。</param>
    /// <param name="culture">診断の表示言語。</param>
    private sealed class BookLogger(IReportLogger sink, System.Globalization.CultureInfo? culture) : IReportLogger
    {
        /// <summary>この冊に属する記録だけを保持するロガー。</summary>
        private readonly ReportLogger _book = new() { DiagnosticCulture = culture ?? (sink as ReportLogger)?.DiagnosticCulture };
        /// <summary>同じログを対象の冊と呼出元に一度ずつ渡します。</summary>
        /// <param name="entry">記録するログ。</param>
        public void Log(LogEntry entry) { _book.Log(entry); sink.Log(entry); }
        /// <summary>指定した重大度で両方に記録します。</summary>
        /// <param name="level">重大度。</param>
        /// <param name="message">記録内容。</param>
        /// <param name="phase">工程。</param>
        /// <param name="issue">関連診断。</param>
        public void Log(LogLevel level, string message, ReportPhase? phase = null, Issue? issue = null)
        { _book.Log(level, message, phase, issue); sink.Log(level, message, phase, issue); }
        /// <summary>調査用メッセージを両方に記録します。</summary>
        /// <param name="message">記録内容。</param>
        /// <param name="phase">工程。</param>
        public void Debug(string message, ReportPhase? phase = null) { _book.Debug(message, phase); sink.Debug(message, phase); }
        /// <summary>通常の経過を両方に記録します。</summary>
        /// <param name="message">記録内容。</param>
        /// <param name="phase">工程。</param>
        public void Info(string message, ReportPhase? phase = null) { _book.Info(message, phase); sink.Info(message, phase); }
        /// <summary>警告を両方に記録します。</summary>
        /// <param name="message">記録内容。</param>
        /// <param name="phase">工程。</param>
        public void Warning(string message, ReportPhase? phase = null) { _book.Warning(message, phase); sink.Warning(message, phase); }
        /// <summary>エラーを両方に記録します。</summary>
        /// <param name="message">記録内容。</param>
        /// <param name="phase">工程。</param>
        public void Error(string message, ReportPhase? phase = null) { _book.Error(message, phase); sink.Error(message, phase); }
        /// <summary>冊に診断を記録し、呼出元へ転送します。</summary>
        /// <param name="issue">報告する診断。</param>
        /// <param name="phase">発生工程。</param>
        public void LogIssue(Issue issue, ReportPhase? phase = null) { _book.LogIssue(issue, phase); sink.LogIssue(issue, phase); }
        /// <summary>この冊に記録したログを返します。</summary>
        /// <returns>この冊のログ一覧。</returns>
        public IReadOnlyList<LogEntry> GetEntries() => _book.GetEntries();
        /// <summary>この冊のログを重大度で絞ります。</summary>
        /// <param name="level">抽出する重大度。</param>
        /// <returns>条件に合うログ一覧。</returns>
        public IReadOnlyList<LogEntry> GetEntries(LogLevel level) => _book.GetEntries(level);
        /// <summary>この冊の監査記録を取り出します。</summary>
        /// <returns>この冊の操作履歴。</returns>
        public IReadOnlyList<LogEntry> GetAuditTrail() => _book.GetAuditTrail();
        /// <summary>この冊のログだけを消去します。</summary>
        public void Clear() => _book.Clear();
    }

    /// <summary>結果を不成功とする重大度を判定します。</summary>
    /// <param name="issue">判定する診断。</param>
    /// <returns>エラーまたは致命的なエラーなら true。</returns>
    internal static bool IsError(Issue issue) => issue.Severity is IssueSeverity.Error or IssueSeverity.Fatal;
}

/// <summary>全入力の診断と、入力順の個別結果。成功した各 Output の破棄は呼出側が行います。</summary>
/// <param name="Books">0始まりの入力順。失敗した冊も位置を保持し、Output は null。</param>
/// <param name="Issues">DSLや入力コレクションの診断。空コレクションの正常終了と区別できます。</param>
public sealed record WorkbookBatchResult(IReadOnlyList<ReportGeneratorResult> Books, IReadOnlyList<Issue> Issues)
{
    /// <summary>入力が有効で、すべての冊の生成が成功したか。</summary>
    public bool Succeeded => !Issues.Any(WorkbookBatchGenerator.IsError) && Books.All(book => book.Succeeded);
}
