using DocumentFormat.OpenXml.Packaging;
using C = DocumentFormat.OpenXml.Drawing.Charts;
using System.IO.Compression;
using System.Xml.Linq;
using System.Xml.Schema;
using Xunit;

namespace ExcelReportLib.Tests;

/// <summary>展開した参照対象と Excel 数式の範囲が一致することを確認します。</summary>
public sealed class FormulaRefRectangleTests
{
    private const string Cells = "<cell r='1' c='1' value='1'/><cell r='1' c='2' value='2'/><cell r='2' c='1' value='3'/><cell r='2' c='2' value='4'/>";
    private const string Sum = "<cell r='4' c='1' value='=SUM(#{M:MEnd})'/>";
    private const string Nested = "<repeat direction='down' from='@(root.Rows)' var='row'><repeat direction='right' from='@(row.Values)' var='v'><cell value='@(v)'/></repeat></repeat>";

    /// <summary>利用者へ配布するスキーマとテスト用スキーマが、同じグループ参照属性を受け付けます。</summary>
    /// <param name="layout">グループ参照を宣言したレイアウト。</param>
    [Theory]
    [InlineData("<grid formulaRef='M'><cell value='1'/></grid>")]
    [InlineData("<repeat direction='down' formulaRef='M' from='@(root.Rows)'><cell value='1'/></repeat>")]
    [InlineData("<grid formulaRef='M' formulaRefScope='local'><repeat direction='down' formulaRef='N' formulaRefScope='local' from='@(root.Rows)'><cell value='1'/></repeat></grid>")]
    public void BothSchemasAcceptGroupReferences(string layout)
    {
        const string ns = "urn:excelreport:v2";
        var workbook = XDocument.Parse($"<workbook xmlns='{ns}'><sheet name='S'>{layout}</sheet></workbook>");
        using var embedded = typeof(ReportGenerator).Assembly.GetManifestResourceStream("ExcelReportLib.DSL.DslDefinition_v2.xsd");
        Assert.NotNull(embedded);
        using var fixture = File.OpenRead(DslTestFixtures.GetPath("DslDefinition_v2.xsd"));
        foreach (var stream in new[] { embedded, fixture })
        {
            var schema = new XmlSchemaSet();
            using var reader = System.Xml.XmlReader.Create(stream);
            schema.Add(ns, reader);
            workbook.Validate(schema, null);
        }
    }

    /// <summary>セル・グリッド・直接ネストした反復のいずれからでも、同じ 2×2 のセル範囲を出力します。</summary>
    /// <param name="target">系列名の付与先。</param>
    [Theory]
    [InlineData("cell")]
    [InlineData("grid")]
    [InlineData("repeat")]
    public void FullRectangleProducesSameRange(string target)
    {
        var layout = target switch
        {
            "cell" => "<grid>" + Cells.Replace("<cell ", "<cell formulaRef='M' ") + "</grid>",
            "grid" => "<grid formulaRef='M'>" + Cells + "</grid>",
            _ => Nested.Replace("direction='down'", "direction='down' formulaRef='M'"),
        };
        var result = Generate(layout + Sum);
        Assert.Empty(result.Issues);
        Assert.Equal("SUM(A1:B2)", Formulas(result)["A4"]);
    }

    /// <summary>未指定の値が矩形内部にある場合、誤集計するブックを出力しません。</summary>
    [Fact]
    public void HoleWithIdenticalEndpointsDoesNotProduceBoundingBox()
    {
        var marked = Cells.Replace("<cell ", "<cell formulaRef='M' ").Replace("formulaRef='M' r='1' c='2' value='2'", "r='1' c='2' value='999'");
        var result = Generate("<grid>" + marked + "</grid>" + Sum);
        Assert.Null(result.Output);
        Assert.True(result.AbortedByFatal);
        var issue = Assert.Single(result.Issues.Where(i => i.Kind == DSL.IssueKind.FormulaRefSeriesNotRectangular));
        Assert.Contains("A1:B2", issue.Message);
        Assert.Contains("M", issue.Message);
    }

    /// <summary>親と子に同じ名前を指定しても二重に数えず、異なる子の参照名を残します。</summary>
    [Fact]
    public void GroupAndCellMembershipsCoexist()
    {
        var marked = Cells.Replace("value='1'", "value='1' formulaRef='M'").Replace("value='2'", "value='2' formulaRef='Second'");
        var result = Generate("<grid formulaRef='M'>" + marked + "</grid>" + Sum + "<cell r='4' c='2' value='=#{Second}'/>");
        Assert.Empty(result.Issues);
        var f = Formulas(result);
        Assert.Equal("SUM(A1:B2)", f["A4"]);
        Assert.Equal("B1", f["B4"]);
    }

    /// <summary>疎な系列でも、矩形化を必要としない一点参照は従来どおりです。</summary>
    [Fact]
    public void SparsePointAliasesStillResolve()
    {
        var result = Generate("<grid><cell value='1' formulaRef='M'/><cell r='2' c='2' value='4' formulaRef='M'/></grid>" +
            "<cell r='4' c='1' value='=#{M}'/><cell r='4' c='2' value='=#{MEnd}'/>");
        Assert.Empty(result.Issues);
        var f = Formulas(result);
        Assert.Equal("A1", f["A4"]);
        Assert.Equal("B2", f["B4"]);
    }

    /// <summary>結合領域を展開して数え、穴のない矩形を一つの範囲にします。</summary>
    [Fact]
    public void MergedCoverageCountsTowardRectangle()
    {
        var result = Generate("<grid formulaRef='M'><cell rowSpan='2' value='1'/><cell c='2' value='2'/><cell r='2' c='2' value='3'/></grid>" + Sum);
        Assert.Empty(result.Issues);
        Assert.Equal("SUM(A1:B2)", Formulas(result)["A4"]);
    }

    /// <summary>数式には二次元を許してもチャート系列は従来どおり一次元です。</summary>
    [Fact]
    public void ChartSeriesStillRequiresOneDimension()
    {
        var result = Generate("<grid formulaRef='M'>" + Cells + "</grid>" + Sum +
            "<chart type='barStacked' r='6' c='3' width='6' height='5' category='M'><series name='v' value='M'/></chart>");
        Assert.Contains(result.Issues, issue => issue.Kind == DSL.IssueKind.FormulaRefSeriesNot1DContinuous);
        Assert.Equal("SUM(A1:B2)", Formulas(result)["A4"]);
    }

    /// <summary>ローカルな反復系列が反復ごとに解決されることを確認します。</summary>
    [Fact]
    public void LocalGroupCanBeReferencedFromASiblingInEachIteration()
    {
        const string layout = """
            <repeat direction="down" from="@(root.Rows)" var="row">
              <grid>
                <repeat direction="right" from="@(row.Values)" var="v" formulaRef="M" formulaRefScope="local">
                  <cell value="@(v)"/>
                </repeat>
                <cell c="4" value="=SUM(#{M:MEnd})"/>
              </grid>
            </repeat>
            """;
        var result = Generate(layout);
        Assert.Empty(result.Issues);
        var formulas = Formulas(result);
        Assert.Equal("SUM(A1:B1)", formulas["D1"]);
        Assert.Equal("SUM(A2:B2)", formulas["D2"]);
    }

    /// <summary>範囲末端が結合セルの内部でも、点参照の従来の行優先順序を維持します。</summary>
    [Fact]
    public void RangeUsesPhysicalExtentWithoutChangingLastPoint()
    {
        const string layout = """
            <grid formulaRef="M">
              <cell value="1"/><cell c="2" rowSpan="2" value="2"/><cell r="2" value="3"/>
            </grid>
            <cell r="4" value="=SUM(#{M:MEnd})"/><cell r="4" c="2" value="=#{MEnd}"/>
            """;
        var result = Generate(layout);
        Assert.Empty(result.Issues);
        var formulas = Formulas(result);
        Assert.Equal("SUM(A1:B2)", formulas["A4"]);
        Assert.Equal("A2", formulas["B4"]);
    }

    /// <summary>明示された area と独立の終点という従来の指定を、同一系列と誤認しません。</summary>
    [Fact]
    public void ExplicitNamedStartKeepsPrecedenceOverSparseSeries()
    {
        const string layout = """
            <grid area="M"><cell value="1"/></grid>
            <cell r="3" formulaRef="M" value="3"/><cell r="5" formulaRef="M" value="5"/>
            <cell c="3" value="=SUM(#{M:MEnd})"/>
            """;
        var result = Generate(layout);
        Assert.Empty(result.Issues);
        Assert.Equal("SUM(A1:A5)", Formulas(result)["C1"]);
    }

    /// <summary>条件付き書式の対象も同じ矩形判定を使います。</summary>
    /// <param name="omitCell">右上のセルを対象から除外するか。</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ConditionalFormattingRespectsSeriesCoverage(bool omitCell)
    {
        var marked = Cells.Replace("<cell ", "<cell formulaRef='M' ");
        if (omitCell)
        {
            marked = marked.Replace("formulaRef='M' r='1' c='2'", "r='1' c='2'");
        }
        var result = Generate("<conditionalFormatting at='M' minColor='#112233' maxColor='#AABBCC'/><grid>" + marked + "</grid>");
        if (omitCell)
        {
            Assert.Null(result.Output);
            Assert.Contains(result.Issues, i => i.Kind == DSL.IssueKind.FormulaRefSeriesNotRectangular);
            return;
        }
        Assert.Empty(result.Issues);
        var worksheet = Worksheet(result);
        Assert.Equal("$A$1:$B$2", worksheet.Descendants(worksheet.Root!.Name.Namespace + "conditionalFormatting").Single().Attribute("sqref")!.Value);
    }

    /// <summary>反復ごとの列数が異なるとき、段差を埋めたかのような範囲を生成しません。</summary>
    [Fact]
    public void RaggedNestedRepeatDoesNotFillMissingCell()
    {
        var layout = Nested.Replace("direction='down'", "direction='down' formulaRef='M'");
        var result = new ReportGenerator().Generate(
            "<workbook xmlns='urn:excelreport:v2'><sheet name='S'>" + layout + Sum + "</sheet></workbook>",
            new TableData([new TableRow([1]), new TableRow([3, 4])]));
        Assert.Null(result.Output);
        Assert.Contains(result.Issues, i => i.Kind == DSL.IssueKind.FormulaRefSeriesNotRectangular);
    }

    /// <summary>同名の自動終点と別系列があっても、範囲は開始系列そのものを使用します。</summary>
    /// <param name="declareEndFirst">終点と同名の別系列を先に宣言するか。</param>
    /// <param name="complete">開始系列が矩形全体を含むか。</param>
    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void SeriesRangeDoesNotUseAnotherSeriesAsEndpoint(bool declareEndFirst, bool complete)
    {
        const string end = "<cell r='1' c='1' formulaRef='MEnd' value='8'/>";
        var mark = "<grid formulaRef='M'><cell c='2' value='1'/>" + (complete ? "<cell c='3' value='2'/>" : "") + "<cell c='4' value='4'/></grid>";
        var layout = (declareEndFirst ? end + mark : mark + end) + (complete ? "" : "<cell c='3' value='999'/>");
        var result = Generate(layout + Sum + "<cell r='4' c='2' value='=#{MEnd}'/><cell r='4' c='3' value='=SUM(#{MEnd:MEndEnd})'/>");
        if (!complete)
        {
            Assert.Null(result.Output);
            Assert.Contains(result.Issues, i => i.Kind == DSL.IssueKind.FormulaRefSeriesNotRectangular);
            return;
        }
        var f = Formulas(result);
        Assert.Equal("SUM(B1:D1)", f["A4"]);
        Assert.Equal("A1", f["B4"]);
        Assert.Equal("SUM(A1:A1)", f["C4"]);
    }

    private const string BandRule = "<conditionalFormatting at='Band' minColor='#112233' maxColor='#AABBCC'/>";
    private const string Band = "formulaRef='Band' formulaRefScope='local'";

    /// <summary>規則がローカルな系列の内側にあれば、定義位置からその矩形を検証します。</summary>
    /// <param name="repeat">系列を repeat に付けるか、親 grid に付けるか。</param>
    /// <param name="complete">欠けのない系列を生成するか。</param>
    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void ConditionalFormattingSeesEnclosingLocalSeries(bool repeat, bool complete)
    {
        var cells = "<cell value='1'/>" + (complete ? "" : "<cell c='3' value='3'/>");
        var layout = repeat
            ? $"<repeat direction='down' from='@(root.Rows)' {Band}>{BandRule}<grid>{cells}</grid></repeat>"
            : $"<grid {Band}><grid>{BandRule}{cells}</grid></grid>";
        var result = Generate(layout);
        if (!complete)
        {
            Assert.Null(result.Output);
            Assert.Contains(result.Issues, i => i.Kind == DSL.IssueKind.FormulaRefSeriesNotRectangular);
            return;
        }
        Assert.Empty(result.Issues);
        var expected = repeat ? "$A$1:$A$2" : "$A$1:$A$1";
        var refs = ConditionalRanges(result);
        Assert.NotEmpty(refs);
        Assert.All(refs, range => Assert.Equal(expected, range));
    }

    /// <summary>別の反復・兄弟・シート直下の規則には、親系列のローカル名を公開しません。</summary>
    [Fact]
    public void OnlyRulesInsideLocalGroupSeeIt()
    {
        var result = Generate(BandRule + $"<repeat direction='down' from='@(root.Rows)' var='row'><grid><repeat c='1' direction='right' from='@(row.Values)' {Band}><cell value='1'/></repeat><grid>{BandRule}<cell c='3' value='2'/></grid></grid></repeat>");
        Assert.NotNull(result.Output);
        Assert.Empty(ConditionalRanges(result));
    }

    /// <summary>各反復の内側に同名の親グループがあっても、規則はその反復の座標だけに適用します。</summary>
    [Fact]
    public void NestedRulesStayInTheirOwnIteration()
    {
        var result = Generate($"<repeat direction='down' from='@(root.Rows)'><grid {Band}><grid>{BandRule}<cell value='1'/></grid></grid></repeat>");
        Assert.Empty(result.Issues);
        Assert.Equal(new[] { "$A$1:$A$1", "$A$2:$A$2" }, ConditionalRanges(result));
    }

    /// <summary>条件付き書式の明示 area は、同名のローカル系列より優先します。</summary>
    [Fact]
    public void ConditionalFormattingPrefersExplicitAreaToLocalGroup()
    {
        var result = Generate($"<grid area='Band' {Band}><grid>{BandRule}<cell value='1'/><cell c='3' value='3'/></grid></grid>");
        Assert.Empty(result.Issues);
        Assert.Equal(new[] { "$A$1:$C$1" }, ConditionalRanges(result));
    }

    private static string[] ConditionalRanges(ReportGeneratorResult result)
    {
        var ws = Worksheet(result);
        return ws.Descendants(ws.Root!.Name.Namespace + "conditionalFormatting")
            .Select(cf => cf.Attribute("sqref")!.Value).ToArray();
    }

    /// <summary>実際の図表パーツ経由で、チャート全体の除外と値系列だけの除外を区別します。</summary>
    /// <param name="complete">値系列 M が途中で途切れないか。</param>
    /// <param name="category">カテゴリとして使用する範囲名またはアドレス。</param>
    /// <param name="includeGoodSeries">常に有効な値系列を追加するか。</param>
    /// <param name="expectedSeries">唯一残る系列名。チャートがない場合は null。</param>
    [Theory]
    [InlineData(true, "M", false, "candidate")]
    [InlineData(false, "M", true, null)]
    [InlineData(false, "A1:A3", false, null)]
    [InlineData(false, "A1:A3", true, "ok")]
    public void ChartRelationshipsReflectUsableSeries(bool complete, string category, bool includeGoodSeries, string? expectedSeries)
    {
        var middle = complete ? "formulaRef='M'" : "";
        var values = includeGoodSeries ? "<series name='ok' value='A1:A3'/>" : "";
        var result = Generate($"<grid><cell formulaRef='M' value='1'/><cell r='2' {middle} value='999'/><cell r='3' formulaRef='M' value='3'/></grid>" +
            $"<chart type='barStacked' r='5' c='3' width='6' height='5' category='{category}'>{values}<series name='candidate' value='M'/></chart>");
        Assert.NotNull(result.Output);
        Assert.Equal(!complete, result.Issues.Any(i => i.Kind == DSL.IssueKind.FormulaRefSeriesNot1DContinuous));
        using var doc = SpreadsheetDocument.Open(new MemoryStream(result.Output.ToArray()), false);
        var book = doc.WorkbookPart!;
        var sheet = book.Workbook.Descendants<DocumentFormat.OpenXml.Spreadsheet.Sheet>().Single(s => s.Name == "S");
        var worksheet = (WorksheetPart)book.GetPartById(sheet.Id!.Value!);
        var parts = worksheet.DrawingsPart?.ChartParts.ToArray() ?? [];
        if (expectedSeries is null)
        {
            Assert.Empty(parts);
            return;
        }
        var chart = Assert.Single(parts);
        var series = Assert.Single(chart.ChartSpace.Descendants<C.BarChartSeries>());
        Assert.Equal(expectedSeries, series.GetFirstChild<C.SeriesText>()!.InnerText);
    }

    private static ReportGeneratorResult Generate(string layout) =>
        new ReportGenerator().Generate("<workbook xmlns='urn:excelreport:v2'><sheet name='S'>" + layout + "</sheet></workbook>", new TableData([new TableRow([1, 2]), new TableRow([3, 4])]));

    /// <summary>反復用の公開入力データ。</summary>
    /// <param name="Rows">表の行。</param>
    public sealed record TableData(TableRow[] Rows);
    /// <summary>各行のセル値。</summary>
    /// <param name="Values">横方向の値。</param>
    public sealed record TableRow(int[] Values);

    private static Dictionary<string, string> Formulas(ReportGeneratorResult result)
    {
        var doc = Worksheet(result);
        var ns = doc.Root!.Name.Namespace;
        return doc.Descendants(ns + "c").Where(c => c.Element(ns + "f") != null)
            .ToDictionary(c => c.Attribute("r")!.Value, c => c.Element(ns + "f")!.Value);
    }
    private static XDocument Worksheet(ReportGeneratorResult result)
    {
        Assert.NotNull(result.Output);
        using var zip = new ZipArchive(new MemoryStream(result.Output.ToArray()));
        using var xml = zip.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        return XDocument.Load(xml);
    }
}
