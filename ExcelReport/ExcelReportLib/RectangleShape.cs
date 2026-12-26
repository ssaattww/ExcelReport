using System.Globalization;
using System.Xml.Linq;
using ExcelReportLib.DSL;
using ExcelReportLib.DSL.AST;

namespace ExcelReportLib;

/// <summary>シート上の静的な矩形。座標は一始まり、幅と高さはセル数。</summary>
/// <param name="Row">開始行（1始まり）。</param>
/// <param name="Column">開始列（1始まり）。</param>
/// <param name="Width">幅（列数）。</param>
/// <param name="Height">高さ（行数）。</param>
/// <param name="Name">任意の図形名。</param>
/// <param name="Text">図形内の固定文字列。</param>
internal sealed record RectangleShape(int Row, int Column, int Width, int Height, string? Name, string Text)
{
    /// <summary>図形の座標と大きさを検証し、有効な矩形だけをレイアウトに渡します。</summary>
    /// <param name="element">シート直下の shape 要素。</param>
    /// <param name="sheetRows">シートの行数。0 は自動。</param>
    /// <param name="sheetCols">シートの列数。0 は自動。</param>
    /// <param name="issues">図形を省略した理由を記録する診断一覧。</param>
    /// <returns>編集可能な矩形。入力が無効なら null。</returns>
    internal static RectangleShape? Parse(XElement element, int sheetRows, int sheetCols, List<Issue> issues)
    {
        if ((string?)element.Attribute("type") != "rect")
        {
            Invalid("type 属性には rect を指定してください。", "Expected rect for the type attribute.");
            return null;
        }

        var r = Positive("r");
        var c = Positive("c");
        var w = Positive("width", 8);
        var h = Positive("height", 15);
        if (r == 0 || c == 0 || w == 0 || h == 0) return null;
        var bottom = (long)r + h - 1;
        var right = (long)c + w - 1;
        if (bottom > DslParser.MaxExcelRows || right > DslParser.MaxExcelColumns ||
            (sheetRows > 0 && bottom > sheetRows) || (sheetCols > 0 && right > sheetCols))
        {
            issues.Add(new Issue
            {
                Severity = IssueSeverity.Error,
                Kind = IssueKind.CoordinateOutOfRange,
                InvalidElementSkipped = true,
                Message = $"図形の配置がシートまたは Excel の範囲外です: r={r}, c={c}, width={w}, height={h}",
                EnglishMessage = $"The shape extends beyond the sheet or Excel limits: r={r}, c={c}, width={w}, height={h}",
                Span = SourceSpan.CreateSpanAttributes(element),
            });
            return null;
        }
        return new(r, c, w, h, (string?)element.Attribute("name"), (string?)element.Attribute("text") ?? "");

        int Positive(string attribute, int defaultValue = 0)
        {
            var raw = (string?)element.Attribute(attribute);
            if (raw is null && defaultValue != 0) return defaultValue;
            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value > 0) return value;
            Invalid($"{attribute} 属性には1以上の整数を指定してください。", $"The {attribute} attribute must be a positive integer.");
            return 0;
        }

        void Invalid(string message, string englishMessage) => issues.Add(new Issue
        {
            Severity = IssueSeverity.Error,
            Kind = IssueKind.InvalidAttributeValue,
            InvalidElementSkipped = true,
            Message = "<shape> " + message,
            EnglishMessage = "<shape> " + englishMessage,
            Span = SourceSpan.CreateSpanAttributes(element),
        });
    }
}
