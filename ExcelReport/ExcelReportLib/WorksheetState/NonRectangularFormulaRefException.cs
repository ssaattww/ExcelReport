namespace ExcelReportLib.WorksheetState;

internal sealed class NonRectangularFormulaRefException(string message, string? englishMessage) : InvalidOperationException(message)
{
    internal string? EnglishMessage { get; } = englishMessage;
}
