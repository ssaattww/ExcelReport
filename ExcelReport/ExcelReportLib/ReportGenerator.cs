using ExcelReportLib.DSL;
using ExcelReportLib.ExpressionEngine;
using ExcelReportLib.LayoutEngine;
using ExcelReportLib.Logger;
using ExcelReportLib.Renderer;
using ExcelReportLib.Styles;
using ExcelReportLib.WorksheetState;
using DefaultExpressionEngine = ExcelReportLib.ExpressionEngine.ExpressionEngine;
using DefaultLayoutEngine = ExcelReportLib.LayoutEngine.LayoutEngine;
using DefaultRenderer = ExcelReportLib.Renderer.XlsxRenderer;
using DefaultStyleResolver = ExcelReportLib.Styles.StyleResolver;
using DefaultWorksheetStateBuilder = ExcelReportLib.WorksheetState.WorksheetStateBuilder;
using WorksheetStateModel = ExcelReportLib.WorksheetState.WorksheetState;

namespace ExcelReportLib;

/// <summary>
/// Represents report generator.
/// </summary>
public sealed class ReportGenerator
{
    private readonly IExpressionEngine _expressionEngine;
    private readonly ILayoutEngine _layoutEngine;
    private readonly IWorksheetStateBuilder _worksheetStateBuilder;
    private readonly IRenderer _renderer;

    /// <summary>
    /// <see cref="ReportGenerator"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="expressionEngine">式評価エンジン。省略時は既定実装を使用します。</param>
    /// <param name="layoutEngine">レイアウト展開エンジン。省略時は既定実装を使用します。</param>
    /// <param name="worksheetStateBuilder">ワークシート状態ビルダー。省略時は既定実装を使用します。</param>
    /// <param name="renderer">レンダラー。省略時は既定実装を使用します。</param>
    public ReportGenerator(
        IExpressionEngine? expressionEngine = null,
        ILayoutEngine? layoutEngine = null,
        IWorksheetStateBuilder? worksheetStateBuilder = null,
        IRenderer? renderer = null)
    {
        _expressionEngine = expressionEngine ?? new DefaultExpressionEngine();
        _layoutEngine = layoutEngine ?? new DefaultLayoutEngine(_expressionEngine);
        _worksheetStateBuilder = worksheetStateBuilder ?? new DefaultWorksheetStateBuilder();
        _renderer = renderer ?? new DefaultRenderer();
    }

    /// <summary>
    /// DSL テキストからレポートを生成します。
    /// </summary>
    /// <param name="dsl">レポート定義 DSL。</param>
    /// <param name="data">式評価で参照するデータ。</param>
    /// <param name="options">生成オプション。</param>
    /// <param name="cancellationToken">キャンセルトークン。</param>
    /// <returns>生成結果。</returns>
    public ReportGeneratorResult Generate(
        string dsl,
        object? data,
        ReportGeneratorOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveOptions = options ?? new ReportGeneratorOptions();
        var logger = effectiveOptions.Logger ?? new ReportLogger { DiagnosticCulture = effectiveOptions.RenderOptions?.DiagnosticCulture };
        var issues = new List<Issue>();

        try
        {
            if (string.IsNullOrWhiteSpace(dsl))
            {
                var issue = CreateFatalIssue("DSL text is required.");
                return CreateFatalResult(issues, logger, issue, ReportPhase.Parsing, effectiveOptions.RenderOptions?.DiagnosticCulture);
            }

            logger.Info("Parsing DSL.", ReportPhase.Parsing);
            var parseResult = DslParser.ParseFromText(
                dsl,
                new DslParserOptions
                {
                    DiagnosticCulture = effectiveOptions.RenderOptions?.DiagnosticCulture,
                    EnableSchemaValidation = effectiveOptions.EnableSchemaValidation,
                    TreatExpressionSyntaxErrorAsFatal = effectiveOptions.TreatExpressionSyntaxErrorAsFatal,
                });

            return GenerateFromParsedResult(parseResult, data, effectiveOptions, logger, issues, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message, ReportPhase.Rendering);
            return CreateResult(renderResult: null, issues, logger, unhandledException: ex);
        }
    }

    /// <summary>
    /// DSL ファイルからレポートを生成します。
    /// </summary>
    /// <param name="dslFilePath">レポート定義 DSL ファイルパス。</param>
    /// <param name="data">式評価で参照するデータ。</param>
    /// <param name="options">生成オプション。</param>
    /// <param name="cancellationToken">キャンセルトークン。</param>
    /// <returns>生成結果。</returns>
    public ReportGeneratorResult GenerateFromFile(
        string dslFilePath,
        object? data,
        ReportGeneratorOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveOptions = options ?? new ReportGeneratorOptions();
        var logger = effectiveOptions.Logger ?? new ReportLogger { DiagnosticCulture = effectiveOptions.RenderOptions?.DiagnosticCulture };
        var issues = new List<Issue>();

        try
        {
            if (string.IsNullOrWhiteSpace(dslFilePath))
            {
                var issue = CreateFatalIssue("DSL file path is required.", IssueKind.LoadFile);
                return CreateFatalResult(issues, logger, issue, ReportPhase.Parsing, effectiveOptions.RenderOptions?.DiagnosticCulture);
            }

            if (!File.Exists(dslFilePath))
            {
                var issue = CreateFatalIssue($"DSL file not found: {dslFilePath}", IssueKind.LoadFile);
                return CreateFatalResult(issues, logger, issue, ReportPhase.Parsing, effectiveOptions.RenderOptions?.DiagnosticCulture);
            }

            logger.Info("Parsing DSL.", ReportPhase.Parsing);
            var parseResult = DslParser.ParseFromFile(
                dslFilePath,
                new DslParserOptions
                {
                    DiagnosticCulture = effectiveOptions.RenderOptions?.DiagnosticCulture,
                    EnableSchemaValidation = effectiveOptions.EnableSchemaValidation,
                    TreatExpressionSyntaxErrorAsFatal = effectiveOptions.TreatExpressionSyntaxErrorAsFatal,
                });

            return GenerateFromParsedResult(parseResult, data, effectiveOptions, logger, issues, cancellationToken);
        }
        catch (IOException ex)
        {
            var issue = CreateFatalIssue(ex.Message, IssueKind.LoadFile);
            return CreateFatalResult(issues, logger, issue, ReportPhase.Parsing, effectiveOptions.RenderOptions?.DiagnosticCulture);
        }
        catch (UnauthorizedAccessException ex)
        {
            var issue = CreateFatalIssue(ex.Message, IssueKind.LoadFile);
            return CreateFatalResult(issues, logger, issue, ReportPhase.Parsing, effectiveOptions.RenderOptions?.DiagnosticCulture);
        }
        catch (Exception ex)
        {
            logger.Error(ex.Message, ReportPhase.Rendering);
            return CreateResult(renderResult: null, issues, logger, unhandledException: ex);
        }
    }

    /// <summary>解析済みの単冊を配置・描画し、複数冊の宣言なら対応APIを案内します。</summary>
    private ReportGeneratorResult GenerateFromParsedResult(
        DslParseResult parseResult,
        object? data,
        ReportGeneratorOptions effectiveOptions,
        IReportLogger logger,
        List<Issue> issues,
        CancellationToken cancellationToken)
    {
        issues.AddRange(parseResult.Issues);
        LogIssues(logger, parseResult.Issues, ReportPhase.Parsing, effectiveOptions.RenderOptions?.DiagnosticCulture);

        if (parseResult.HasFatal || parseResult.Root is null)
        {
            logger.Warning("Parsing aborted due to fatal issues.", ReportPhase.Parsing);
            return CreateResult(renderResult: null, issues, logger, abortedByFatal: true);
        }

        if (parseResult.Root.FromExpression is not null)
        {
            return CreateFatalResult(issues, logger, CreateFatalIssue("ブック反復には WorkbookBatchGenerator.Generate を使用してください。", englishMessage: "Use WorkbookBatchGenerator.Generate for a repeating workbook."), ReportPhase.Parsing, effectiveOptions.RenderOptions?.DiagnosticCulture);
        }

        logger.Info("Resolving styles.", ReportPhase.StyleResolving);
        IStyleResolver styleResolver = new DefaultStyleResolver(parseResult.Root.Styles);
        logger.Debug(
            $"Resolved {styleResolver.GlobalStyles.Count} global style(s).",
            ReportPhase.StyleResolving);

        logger.Info("Expanding layout.", ReportPhase.LayoutExpanding);
        var engine = _layoutEngine is DefaultLayoutEngine builtIn && effectiveOptions.RenderOptions?.DiagnosticCulture is { TwoLetterISOLanguageName: "en" } culture
            ? builtIn.ForCellDiagnostics(culture) : _layoutEngine;
        var layoutPlan = engine.Expand(parseResult.Root, data);
        return RenderLayout(layoutPlan, effectiveOptions, logger, issues, cancellationToken, _worksheetStateBuilder, _renderer);
    }

    /// <summary>配置済みの1冊からシート状態を組み立て、出力と診断を返します。</summary>
    /// <param name="layoutPlan">この冊のシート配置と診断。</param>
    /// <param name="effectiveOptions">描画と表示言語の設定。</param>
    /// <param name="logger">この冊に対応したロガー。</param>
    /// <param name="issues">描画前からの診断に新しい結果を追加する一覧。</param>
    /// <param name="cancellationToken">中断要求。</param>
    /// <param name="builder">配置からシート状態を構築する処理。</param>
    /// <param name="renderer">シートをXLSXへ書き出す処理。</param>
    /// <param name="batch">複数冊の呼出で、この冊のエラー時に出力を止める場合は true。</param>
    /// <returns>1冊の出力ストリームと診断。</returns>
    internal static ReportGeneratorResult RenderLayout(
        LayoutPlan layoutPlan, ReportGeneratorOptions effectiveOptions, IReportLogger logger,
        List<Issue> issues, CancellationToken cancellationToken, IWorksheetStateBuilder builder, IRenderer renderer, bool batch = false)
    {
        issues.AddRange(layoutPlan.Issues);
        LogIssues(logger, layoutPlan.Issues, ReportPhase.LayoutExpanding, effectiveOptions.RenderOptions?.DiagnosticCulture);

        if (batch ? layoutPlan.Issues.Any(WorkbookBatchGenerator.IsError) : HasFatal(layoutPlan.Issues))
        {
            logger.Warning("Layout expansion aborted due to fatal issues.", ReportPhase.LayoutExpanding);
            return CreateResult(renderResult: null, issues, logger, abortedByFatal: true);
        }

        logger.Info("Building worksheet state.", ReportPhase.LayoutExpanding);
        IReadOnlyList<WorksheetStateModel> worksheets;
        var worksheetStateIssues = new List<Issue>();
        try
        {
            worksheets = builder.Build(layoutPlan, worksheetStateIssues);
        }
        catch (InvalidOperationException ex)
        {
            var kind = ex is NonRectangularFormulaRefException ? IssueKind.FormulaRefSeriesNotRectangular : IssueKind.InvalidAttributeValue;
            var issue = CreateFatalIssue(ex.Message, kind, (ex as NonRectangularFormulaRefException)?.EnglishMessage);
            return CreateFatalResult(issues, logger, issue, ReportPhase.LayoutExpanding, effectiveOptions.RenderOptions?.DiagnosticCulture);
        }

        if (worksheetStateIssues.Count > 0)
        {
            issues.AddRange(worksheetStateIssues);
            LogIssues(logger, worksheetStateIssues, ReportPhase.LayoutExpanding, effectiveOptions.RenderOptions?.DiagnosticCulture);
        }

        if (batch && worksheetStateIssues.Any(WorkbookBatchGenerator.IsError))
        {
            return CreateResult(renderResult: null, issues, logger, abortedByFatal: true);
        }

        logger.Info("Rendering workbook.", ReportPhase.Rendering);
        var renderResult = renderer.Render(
            worksheets,
            effectiveOptions.RenderOptions,
            issues,
            cancellationToken);
        logger.Info("Rendering complete.", ReportPhase.Rendering);

        return CreateResult(renderResult, issues, logger);
    }

    private static bool HasFatal(IEnumerable<Issue> issues) =>
        issues.Any(issue => issue.Severity == IssueSeverity.Fatal);

    internal static void LogIssues(
        IReportLogger logger,
        IEnumerable<Issue> issues,
        ReportPhase phase, System.Globalization.CultureInfo? culture)
    {
        foreach (var issue in issues)
        {
            ReportLogger.NotifyIssue(logger, issue, phase, culture);
        }
    }

    private static Issue CreateFatalIssue(
        string message,
        IssueKind kind = IssueKind.InvalidAttributeValue, string? englishMessage = null) =>
        new()
        {
            Severity = IssueSeverity.Fatal,
            Kind = kind,
            Message = message,
            EnglishMessage = englishMessage,
        };

    private static ReportGeneratorResult CreateFatalResult(
        List<Issue> issues,
        IReportLogger logger,
        Issue issue,
        ReportPhase phase, System.Globalization.CultureInfo? culture)
    {
        issues.Add(issue);
        ReportLogger.NotifyIssue(logger, issue, phase, culture);
        return CreateResult(renderResult: null, issues, logger, abortedByFatal: true);
    }

    private static ReportGeneratorResult CreateResult(
        RenderResult? renderResult,
        IReadOnlyList<Issue> issues,
        IReportLogger logger,
        bool abortedByFatal = false,
        Exception? unhandledException = null) =>
        new(
            renderResult,
            issues,
            logger.GetEntries(),
            abortedByFatal,
            unhandledException);
}
