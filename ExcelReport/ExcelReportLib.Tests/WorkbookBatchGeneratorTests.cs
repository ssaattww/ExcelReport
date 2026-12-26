using System.IO.Compression;
using System.Xml.Linq;
using ExcelReportLib.DSL;
using ExcelReportLib.Renderer;
using ExcelReportLib.WorksheetState;
using Xunit;

namespace ExcelReportLib.Tests;

/// <summary>ブック単位の反復と独立した式の解決を実XLSXで検証します。</summary>
public sealed class WorkbookBatchGeneratorTests
{
    /// <summary>冊ごとに異なる値と数式を出力する共通テンプレート。</summary>
    private const string Repeated = """
        <workbook xmlns="urn:excelreport:v2" from="@(root.Items)" var="book">
          <sheet name="Data">
            <cell r="1" c="1" value="@(book.Value)" formulaRef="amount"/>
            <cell r="1" c="2" value="@(root.Title)"/>
            <cell r="2" c="1" value="@(data.Formula)"/>
          </sheet>
        </workbook>
        """;
    /// <summary>出力シートのセルを特定するためのXML名前空間。</summary>
    private static readonly XNamespace Excel = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    /// <summary>冊ごとの参照解決とレンダー前の失敗を、前後の正常な冊とともに確認します。</summary>
    /// <param name="missing">片端または単独の未解決名を含む式。</param>
    [Theory]
    [InlineData("=SUM(#{missing})")]
    [InlineData("=SUM(#{amount:missing})")]
    [InlineData("=SUM(#{missing:amount})")]
    [InlineData("=SUM(#{amount: })")]
    [InlineData("=SUM(#{ })")]
    [InlineData("=SUM(#{})")]
    [InlineData("=SUM(#{amount:})")]
    [InlineData("=SUM(#{:amount})")]
    public void UnknownReferenceFailsOnlyItsBookAndNeverReachesRenderer(string missing)
    {
        // A と C にだけ marker がある。B は他の冊で定義された名前を借りられない。
        var dsl = Repeated.Replace("</sheet>", """<cell r="3" c="1" value="1" formulaRef="missing" when="@(data.Marker)"/></sheet>""");
        var model = new { Title = "Match", Items = new[] {
            new { Value = 17, Formula = "=SUM(#{amount:missing})", Marker = true },
            new { Value = 23, Formula = missing, Marker = false },
            new { Value = 29, Formula = "=SUM(#{amount})", Marker = true },
        }};
        var renderer = new CountingRenderer();
        var result = new WorkbookBatchGenerator(renderer: renderer).Generate(dsl, model);
        Assert.False(result.Succeeded);
        Assert.Empty(result.Issues);
        Assert.Equal(2, renderer.Calls);
        Assert.Equal(3, result.Books.Count);
        var first = Read(result.Books[0]);
        var last = Read(result.Books[2]);
        Assert.Equal(("17", "Match", "SUM(A1:A3)"), first);
        Assert.Equal(("29", "Match", "SUM(A1)"), last);
        var middle = result.Books[1];
        Assert.Null(middle.Output);
        Assert.Contains(middle.Issues, x => x.Kind == IssueKind.UnresolvedFormulaReference && x.Message.Contains("Book[1] Data!A2") && x.Message.Contains(missing.Contains("missing") ? "'missing'" : "''"));
    }

    /// <summary>外部ログに全冊の記録を残しながら、個々の結果には対象冊の記録だけを返します。</summary>
    /// <param name="language">診断の表示言語。</param>
    [Theory]
    [InlineData("ja-JP"), InlineData("en-GB")]
    public void SharedLoggerKeepsOnlyTheFailingBooksDiagnosticInItsResult(string language)
    {
        var sink = new Logger.ReportLogger();
        sink.Info("before batch");
        var culture = System.Globalization.CultureInfo.GetCultureInfo(language);
        var batch = new WorkbookBatchGenerator().Generate(Repeated, new
        {
            Title = "Test",
            Items = new[] { new { Value = 1, Formula = "=SUM(#{amount})" },
                new { Value = 2, Formula = "=SUM(#{absent})" }, new { Value = 3, Formula = "=SUM(#{amount})" } },
        }, new() { Logger = sink, RenderOptions = new RenderOptions { DiagnosticCulture = culture } });

        Assert.Equal(new[] {true, false, true}, batch.Books.Select(b => b.Succeeded));
        Assert.Equal(new[] {0, 1, 0}, batch.Books.Select(b => b.LogEntries.Count(e => e.Issue != null)));
        var middle = Assert.Single(batch.Books[1].Issues);
        var forwarded = Assert.Single(sink.GetEntries().Where(e => e.Issue != null));
        Assert.Same(middle, forwarded.Issue);
        Assert.Equal(middle.GetMessage(culture), forwarded.Message);
        Assert.Contains(sink.GetEntries(), e => e.Message == "before batch");
        foreach (var book in batch.Books)
        {
            Assert.DoesNotContain(book.LogEntries, e => e.Message == "before batch");
            book.Output?.Dispose();
        }
    }

    /// <summary>冊を生成する前の診断も外部ログへ元の診断のまま一度だけ通知します。</summary>
    [Theory]
    [InlineData("ja-JP", "missing-file"), InlineData("en-GB", "missing-file")]
    [InlineData("ja-JP", "missing-from"), InlineData("en-GB", "missing-from")]
    [InlineData("ja-JP", "broken-input"), InlineData("en-GB", "broken-input")]
    public void BatchInputIssueReachesSharedLoggerOnce(string language, string source)
    {
        static IEnumerable<int> Broken() { yield return 1; throw new InvalidOperationException("interrupted"); }
        var sink = new Logger.ReportLogger();
        sink.Info("before batch");
        var culture = System.Globalization.CultureInfo.GetCultureInfo(language);
        var options = new ReportGeneratorOptions { Logger = sink, RenderOptions = new() { DiagnosticCulture = culture } };
        var generator = new WorkbookBatchGenerator();
        var batch = source switch
        {
            "missing-file" => generator.GenerateFromFile(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.xml"), null, options),
            "missing-from" => generator.Generate("""<workbook xmlns="urn:excelreport:v2" var="book"><sheet name="s"/></workbook>""", null, options),
            _ => generator.Generate(Repeated, new { Items = Broken() }, options),
        };
        Assert.False(batch.Succeeded);
        Assert.Empty(batch.Books);
        var issue = Assert.Single(batch.Issues);
        Assert.Equal(source switch { "missing-file" => IssueKind.LoadFile, "missing-from" => IssueKind.UndefinedRequiredAttribute, _ => IssueKind.ExpressionRuntimeError }, issue.Kind);
        var entry = Assert.Single(sink.GetEntries().Where(e => e.Issue != null));
        Assert.Same(issue, entry.Issue);
        Assert.Equal(issue.GetMessage(culture), entry.Message);
        Assert.Contains(sink.GetEntries(), e => e.Message == "before batch");
    }

    /// <summary>空集合・構文不正・途中列挙失敗を区別します。</summary>
    [Fact]
    public void EmptyInvalidAndInterruptedInputsRemainDistinct()
    {
        var generator = new WorkbookBatchGenerator();
        var empty = generator.Generate(Repeated, new { Items = Array.Empty<object>() });
        Assert.True(empty.Succeeded);
        Assert.Empty(empty.Books);
        Assert.Empty(empty.Issues);
        static IEnumerable<int> Broken() { yield return 1; throw new InvalidOperationException("interrupted"); }
        foreach (var result in new[] {
            generator.Generate("<workbook>", null),
            generator.Generate(Repeated, new { Items = "abc" }),
            generator.Generate(Repeated, new { Items = Broken() }),
            generator.Generate(Repeated, new { NotItems = 9 }),
            generator.Generate(Repeated, new { Items = (object?)null }),
        })
        {
            Assert.False(result.Succeeded);
            Assert.Empty(result.Books);
            Assert.NotEmpty(result.Issues);
        }
    }

    /// <summary>旧APIが検証有無にかかわらず反復定義を拒否することを確認します。</summary>
    /// <param name="validate">XSD検証を行うか。</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SingleApiRejectsWorkbookRepeatRegardlessOfSchema(bool validate)
    {
        var result = new ReportGenerator().Generate(Repeated, new { }, new() { EnableSchemaValidation = validate });
        Assert.Null(result.Output);
        Assert.Contains(result.Issues, i => i.Message.Contains("WorkbookBatchGenerator"));
    }

    /// <summary>ブックとシートの反復を重ねてもスコープを維持します。</summary>
    [Fact]
    public void ElementSpellingAndDefaultVariableWorkAlongsideSheetRepeat()
    {
        const string dsl = """
            <workbook xmlns="urn:excelreport:v2"><from>@(root.Items)</from>
              <sheet from="@(data.Rows)" name="@(row.Name)" var="row">
                <cell r="1" c="1" value="@(item.Parent)"/>
                <cell r="1" c="2" value="@(root.Title)"/>
                <cell r="2" c="1" value="@(row.Name)"/>
                <cell r="2" c="2" value="@(root.Title + vars[&quot;item&quot;].Parent + data.Name)"/>
              </sheet>
            </workbook>
            """;
        var model = new { Title="ROOT", Items = new[] { new { Parent="Book", Rows = new[] {new { Name="North"},new {Name="South"} } } } };
        var result = new WorkbookBatchGenerator().Generate(dsl, model);
        Assert.True(result.Succeeded);
        var book = Assert.Single(result.Books);
        using var output = book.Output!;
        using var zip = new ZipArchive(output, ZipArchiveMode.Read);
        foreach (var (id, label) in new[] { (1,"North"), (2,"South") })
        {
            var sheet = Part(zip, $"xl/worksheets/sheet{id}.xml");
            Assert.Equal("Book", Cell(sheet,"A1"));
            Assert.Equal("ROOT", Cell(sheet,"B1"));
            Assert.Equal(label, Cell(sheet,"A2"));
            Assert.Equal("ROOTBook" + label, Cell(sheet,"B2"));
        }
    }

    /// <summary>属性優先の警告と既存単一APIの未解決時の動作を確認します。</summary>
    [Fact]
    public void PreferredAttributesAndLegacyUnresolvedFormulaRetainTheirSemantics()
    {
        var model = new { Title="Title", Items=new[]{ new {Value=4,Formula="=SUM(#{amount})"} } };
        var both = Repeated.Replace("<sheet", "<from>@(root.Missing)</from><var>unused</var><sheet");
        var result = new WorkbookBatchGenerator().Generate(both, model);
        Assert.True(result.Succeeded);
        Assert.Equal(2, result.Issues.Count(i => i.Severity == IssueSeverity.Warning));
        Assert.Equal(("4","Title","SUM(A1)"),Read(Assert.Single(result.Books)));

        var single = new ReportGenerator().Generate("""
            <workbook xmlns="urn:excelreport:v2"><sheet name="Data">
            <cell r="1" c="1" value="=SUM(#{undefined})"/></sheet></workbook>
            """, data:null);
        Assert.True(single.Succeeded);
        using var output = single.Output!;
        using var zip = new ZipArchive(output, ZipArchiveMode.Read);
        Assert.Equal("SUM(#{undefined})",Cell(Part(zip,"xl/worksheets/sheet1.xml"),"A1"));
    }

    /// <summary>条件付き書式の生のセル参照は有効で、別冊の名前には解決されません。</summary>
    [Fact]
    public void ConditionalFormattingResolvesInsideBookAndAcceptsRawTargets()
    {
        const string dsl = """
            <workbook xmlns="urn:excelreport:v2" from="@(root.Items)">
              <sheet name="Data">
                <conditionalFormatting at="A1:A2" formulaRef="Flag" fillColor="#FFEEDD"/>
                <conditionalFormatting at="C1:C2" formulaRef="B1" fillColor="#FFEEDD"/>
                <cell r="2" c="1" value="1" formulaRef="Flag" when="@(data.Marker)"/>
              </sheet>
            </workbook>
            """;
        var result = new WorkbookBatchGenerator().Generate(dsl, new { Items = new[] {new { Marker=true },new { Marker=false }} });
        Assert.True(result.Succeeded);
        var expected = new[] {"NOT(ISBLANK(A2))","NOT(ISBLANK(Flag))"};
        for (int index=0; index<2; index++)
        {
            using var output=result.Books[index].Output!;
            using var zip=new ZipArchive(output,ZipArchiveMode.Read);
            var formulas=Part(zip,"xl/worksheets/sheet1.xml").Descendants(Excel+"formula").Select(e=>e.Value).ToArray();
            Assert.Contains(expected[index],formulas);
            Assert.Contains("NOT(ISBLANK(B1))",formulas);
        }
    }

    /// <summary>別シートの定義も参照に使わず、その冊を描画しません。</summary>
    [Fact]
    public void RefInSiblingSheetDoesNotSatisfyThisSheetsFormula()
    {
        const string dsl = """
            <workbook xmlns="urn:excelreport:v2" from="@(root)">
              <sheet name="Defined"><cell value="1" formulaRef="onlyHere"/></sheet>
              <sheet name="Used"><cell value="=SUM(#{onlyHere})"/></sheet>
            </workbook>
            """;
        var batch=new WorkbookBatchGenerator().Generate(dsl,new[]{1});
        Assert.True(batch.Issues.Count == 0, string.Join("; ",batch.Issues.Select(i => i.Message)));
        var book=Assert.Single(batch.Books);
        Assert.Null(book.Output);
        Assert.Contains(book.Issues,x=>x.Message.Contains("Used!A1"));
    }

    /// <summary>ファイルAPIの入力なし、非反復の単一出力、キャンセルを区別します。</summary>
    [Fact]
    public void FileAndCancellationUseTheSameBatchBoundaries()
    {
        var generator = new WorkbookBatchGenerator();
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.xml");
        try
        {
            var missing = generator.GenerateFromFile(path, null);
            Assert.False(missing.Succeeded);
            Assert.Empty(missing.Books);
            Assert.Contains(missing.Issues, i => i.Kind == IssueKind.LoadFile);
            File.WriteAllText(path, """<workbook xmlns="urn:excelreport:v2"><sheet name="One"><cell value="7"/></sheet></workbook>""");
            var batch = generator.GenerateFromFile(path, null);
            Assert.True(batch.Succeeded);
            using var output = Assert.Single(batch.Books).Output!;
            using var zip = new ZipArchive(output, ZipArchiveMode.Read);
            Assert.Equal("7", Cell(Part(zip, "xl/worksheets/sheet1.xml"), "A1"));
            Assert.Throws<OperationCanceledException>(() => generator.GenerateFromFile(path, null, cancellationToken: new(true)));
        }
        finally { File.Delete(path); }
    }

    /// <summary>シェイプの未対応宣言を捨てて単一帳票を成功にしないことを検証します。</summary>
    /// <param name="meta">属性または子要素で反復を宣言したシェイプのXML。</param>
    [Theory]
    [InlineData("""<workbook from="@(root.Items)"><sheets><sheet templateSheet="InvoiceTemplate" name="Invoice"/></sheets></workbook>""")]
    [InlineData("""<workbook><from>@(root.Items)</from><sheets><sheet templateSheet="InvoiceTemplate" name="Invoice"/></sheets></workbook>""")]
    public void WorkbookRepeatInExcelTemplateIsExplicitlyRejected(string meta)
    {
        var path = ExcelTemplateTestWorkbookFactory.CreateWorkbookMetaSheetRepeatWorkbookFile(meta);
        try
        {
            var converted = new ExcelTemplate.ExcelTemplateConverter().ConvertToDsl(path);
            Assert.Empty(converted.Text);
            Assert.Contains(converted.Issues, i => i.Kind == IssueKind.UnsupportedExcelTemplateFeature && i.Severity == IssueSeverity.Fatal);
            var report = new ExcelTemplate.ExcelTemplateReportGenerator().GenerateFromExcelTemplate(path, null);
            Assert.False(report.Succeeded);
            Assert.Null(report.Output);
        }
        finally { File.Delete(path); }
    }

    /// <summary>出力した冊のセル値と数式を読み取り、外部リンクが作られていないことを確認します。</summary>
    private static (string, string, string) Read(ReportGeneratorResult book)
    {
        Assert.True(book.Succeeded, string.Join("; ",book.Issues.Select(i => i.Message)));
        using var output=book.Output!;
        using var zip=new ZipArchive(output,ZipArchiveMode.Read);
        Assert.DoesNotContain(zip.Entries,e=>e.FullName.StartsWith("xl/externalLinks/",StringComparison.Ordinal));
        var sheet=Part(zip,"xl/worksheets/sheet1.xml");
        return (Cell(sheet,"A1"),Cell(sheet,"B1"),Cell(sheet,"A2"));
    }

    /// <summary>XLSXの指定パートをXMLとして読み込みます。</summary>
    private static XDocument Part(ZipArchive zip,string path) { using var entry=zip.GetEntry(path)!.Open(); return XDocument.Load(entry); }
    /// <summary>指定した座標のセルの値を取得します。</summary>
    private static string Cell(XDocument sheet,string cell) => sheet.Descendants(Excel+"c").Single(e=>(string?)e.Attribute("r")==cell).Value;

    /// <summary>描画した冊数を計測しつつ、本物のXLSXレンダラーへ処理を委譲します。</summary>
    private sealed class CountingRenderer : IRenderer
    {
        /// <summary>レンダラーが実際に呼ばれた回数。</summary>
        public int Calls { get; private set; }
        /// <summary>呼出回数を記録してXLSXを生成します。</summary>
        public RenderResult Render(IReadOnlyList<WorksheetState.WorksheetState> worksheets, RenderOptions? options=null,
            IReadOnlyList<Issue>? issues=null, CancellationToken cancellationToken=default)
        {
            Calls++;
            return new XlsxRenderer().Render(worksheets, options, issues, cancellationToken);
        }
    }
}
