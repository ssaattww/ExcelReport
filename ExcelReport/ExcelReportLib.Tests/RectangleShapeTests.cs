using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;
using ExcelReportLib.DSL;
using A = DocumentFormat.OpenXml.Drawing;
using Xdr = DocumentFormat.OpenXml.Drawing.Spreadsheet;

namespace ExcelReportLib.Tests;

/// <summary>DSLで宣言した矩形の配置と省略条件を、出力したXLSXから確認します。</summary>
public sealed class RectangleShapeTests
{
    /// <summary>文字と座標を指定した正常な矩形の例。</summary>
    private const string Shape = "<shape type='rect' name='検印' text='要確認 &amp; 再検査' r='2' c='2' width='2' height='1'/>";
    /// <summary>矩形との重ね合わせを検証する折れ線グラフの例。</summary>
    private const string Chart = "<chart type='line' name='Sales' r='4' c='2' width='3' height='3' category='A1:A1'><series name='Sales' value='B1:B1'/></chart>";

    /// <summary>出力した形・名前・文字とセル位置がDSLの宣言どおりかを検証します。</summary>
    [Fact]
    public void Shape_UsesCellCoordinatesAndLiteralText()
    {
        var result = Generate(Shape);
        Assert.True(result.Succeeded);
        using var doc = SpreadsheetDocument.Open(new MemoryStream(result.Output!.ToArray()), false);
        Assert.Empty(new OpenXmlValidator().Validate(doc));
        var drawing = Drawing(doc)!;
        var anchor = Assert.Single(drawing.Elements<Xdr.TwoCellAnchor>());
        var shape = Assert.Single(anchor.Elements<Xdr.Shape>());
        Assert.Equal("1:1", anchor.FromMarker!.ColumnId!.Text + ":" + anchor.FromMarker.RowId!.Text);
        Assert.Equal("3:2", anchor.ToMarker!.ColumnId!.Text + ":" + anchor.ToMarker.RowId!.Text);
        Assert.Equal(A.ShapeTypeValues.Rectangle, shape.ShapeProperties!.GetFirstChild<A.PresetGeometry>()!.Preset!.Value);
        Assert.Equal("検印", shape.NonVisualShapeProperties!.NonVisualDrawingProperties!.Name!.Value);
        Assert.Equal("要確認 & 再検査", shape.TextBody!.InnerText);
    }

    /// <summary>グラフと複数の矩形を一つの描画パートに保存することを検証します。</summary>
    /// <param name="chartFirst">XML内でグラフを先に置くかどうか。</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ChartsAndMultipleRectangles_ShareExactlyOneDrawing(bool chartFirst)
    {
        var shapes = Shape + "<shape type='rect' r='1' c='1'/>";
        var result = Generate(chartFirst ? Chart + shapes : shapes + Chart);
        Assert.True(result.Succeeded);
        using var doc = SpreadsheetDocument.Open(new MemoryStream(result.Output!.ToArray()), false);
        Assert.Empty(new OpenXmlValidator().Validate(doc));
        var drawing = Drawing(doc)!;
        Assert.Single(drawing.Descendants<Xdr.GraphicFrame>());
        Assert.Equal(2, drawing.Descendants<Xdr.Shape>().Count());
        Assert.Equal(3, drawing.Descendants<Xdr.NonVisualDrawingProperties>().Select(p => p.Id!.Value).Distinct().Count());
        var last = drawing.Elements<Xdr.TwoCellAnchor>().Last();
        Assert.Equal("8:15", last.ToMarker!.ColumnId!.Text + ":" + last.ToMarker.RowId!.Text);
        var report = Report(doc);
        Assert.Single(report.Worksheet.Elements<Drawing>());
        Assert.Single(report.DrawingsPart!.ChartParts);
    }

    /// <summary>未対応の図形や位置を指定したDSLがスキーマ検証で拒否されることを確認します。</summary>
    /// <param name="node">無効な要素。</param>
    [Theory]
    [InlineData("<shape type='ellipse' r='1' c='1'/>")]
    [InlineData("<shape type='rect' c='1'/>")]
    [InlineData("<shape type='rect' r='1' c='1' width='0'/>")]
    [InlineData("<grid><shape type='rect' r='1' c='1'/></grid>")]
    public void UnsupportedDsl_IsRejectedBySchema(string node)
    {
        var result = Generate(node);
        Assert.Null(result.Output);
        Assert.Contains(result.Issues, i => i.Kind == IssueKind.SchemaViolation);
    }

    /// <summary>シート寸法を超える矩形を省略し、その理由を記録することを確認します。</summary>
    /// <param name="r">開始行。</param>
    /// <param name="c">開始列。</param>
    /// <param name="w">幅。</param>
    /// <param name="h">高さ。</param>
    /// <param name="limits">シートに宣言する寸法。</param>
    [Theory]
    [InlineData("3", "3", "1", "2", "rows='3' cols='3'")]
    [InlineData("1048576", "1", "1", "2", "")]
    [InlineData("1", "16384", "2", "1", "")]
    [InlineData("1", "2147483647", "2147483647", "1", "")]
    public void OutOfBounds_IsReportedAndSkipped(string r,string c,string w,string h,string limits)
    {
        var result = Generate($"<shape type='rect' r='{r}' c='{c}' width='{w}' height='{h}'/>", limits);
        Assert.Contains(result.Issues, i => i.Kind == IssueKind.CoordinateOutOfRange);
        using var doc = SpreadsheetDocument.Open(new MemoryStream(result.Output!.ToArray()), false);
        Assert.Null(Drawing(doc));
    }

    /// <summary>同じシートで範囲外の矩形を有効な矩形ではさむ例。</summary>
    private const string MixedShapes = """
        <workbook xmlns="urn:excelreport:v2">
          <sheet name="S" rows="3" cols="3">
            <shape type="rect" r="1" c="1" width="1" height="1" text="left"/>
            <shape type="rect" r="3" c="3" width="1" height="2" text="invalid"/>
            <shape type="rect" r="3" c="3" width="1" height="1" text="right"/>
          </sheet>
        </workbook>
        """;

    /// <summary>範囲外の矩形の位置を解析時に一度だけ報告することを確認します。</summary>
    [Fact]
    public void ParseFromText_RejectsOnlyInvalidRectangleAtItsOwnSourcePosition()
    {
        var result = DslParser.ParseFromText(MixedShapes);
        var issue = Assert.Single(result.Issues);
        Assert.Equal(IssueKind.CoordinateOutOfRange, issue.Kind);
        Assert.Equal(4, issue.Span!.Line);
        Assert.Equal(6, issue.Span.Column);
    }

    /// <summary>単一ブックで範囲外の矩形だけが削られることを実XLSXで確かめます。</summary>
    [Fact]
    public void MixedRectangles_GenerateKeepsValidSiblingsAndReportsInvalidPositionOnce()
    {
        var result = new ReportGenerator().Generate(MixedShapes, null);
        var issue = Assert.Single(result.Issues);
        Assert.Equal(IssueKind.CoordinateOutOfRange, issue.Kind);
        Assert.Equal(4, issue.Span!.Line);
        Assert.Equal(6, issue.Span.Column);
        using var doc = SpreadsheetDocument.Open(new MemoryStream(result.Output!.ToArray()), false);
        Assert.Empty(new OpenXmlValidator().Validate(doc));
        Assert.Equal(new[] { "left", "right" }, Drawing(doc)!.Descendants<Xdr.Shape>().Select(s => s.TextBody!.InnerText));
    }

    /// <summary>入力中の無効な図形を一度だけ報告し、どの冊にも正常な矩形が残ることを確認します。</summary>
    [Fact]
    public void RepeatingWorkbookSkipsOnlyTheInvalidRectangle()
    {
        var template = MixedShapes.Replace("<workbook ", "<workbook from='@(root.Items)' ");
        var result = new WorkbookBatchGenerator().Generate(template, new { Items = new[] { 1, 2 } });
        var issue = Assert.Single(result.Issues);
        Assert.Equal(IssueKind.CoordinateOutOfRange, issue.Kind);
        Assert.Equal(IssueSeverity.Error, issue.Severity);
        Assert.Equal(4, issue.Span!.Line);
        Assert.False(result.Succeeded);
        Assert.Equal(2, result.Books.Count);
        Assert.All(result.Books, book =>
        {
            Assert.True(book.Succeeded);
            Assert.Empty(book.Issues);
            using var output = book.Output!;
            using var doc = SpreadsheetDocument.Open(output, false);
            Assert.Empty(new OpenXmlValidator().Validate(doc));
            Assert.Equal(new[] { "left", "right" }, Drawing(doc)!.Descendants<Xdr.Shape>().Select(s => s.TextBody!.InnerText));
        });
    }

    /// <summary>テスト用のシートに要素を加え、実際の帳票を生成します。</summary>
    private static ReportGeneratorResult Generate(string nodes, string limits = "") =>
        new ReportGenerator().Generate($"<workbook xmlns='urn:excelreport:v2'><sheet name='S' {limits}><cell r='1' c='1' value='region'/><cell r='1' c='2' value='23'/>{nodes}</sheet></workbook>", null);
    /// <summary>検証対象のシートをブックから見つけます。</summary>
    private static WorksheetPart Report(SpreadsheetDocument doc) =>
        (WorksheetPart)doc.WorkbookPart!.GetPartById(doc.WorkbookPart.Workbook.Sheets!.Elements<Sheet>().Single(s => s.Name == "S").Id!);
    /// <summary>シートの描画パートを読み取ります。</summary>
    private static Xdr.WorksheetDrawing? Drawing(SpreadsheetDocument doc) => Report(doc).DrawingsPart?.WorksheetDrawing;
}
