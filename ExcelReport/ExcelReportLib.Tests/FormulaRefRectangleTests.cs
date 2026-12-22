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

    /// <summary>縦一列でも途中に欠けた値があれば、チャートに無関係な値を取り込みません。</summary>
    [Fact]
    public void ChartRejectsGapWithinOneDimension()
    {
        const string layout = """
            <grid><cell formulaRef="M" value="1"/><cell r="2" value="999"/><cell r="3" formulaRef="M" value="3"/></grid>
            <chart type="barStacked" r="5" c="3" width="6" height="5" category="M"><series name="v" value="M"/></chart>
            """;
        var result = Generate(layout);
        Assert.NotNull(result.Output);
        Assert.Contains(result.Issues, i => i.Kind == DSL.IssueKind.FormulaRefSeriesNot1DContinuous);
        using var zip = new ZipArchive(new MemoryStream(result.Output.ToArray()));
        Assert.DoesNotContain(zip.Entries, e => e.FullName.StartsWith("xl/charts/", StringComparison.Ordinal));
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
