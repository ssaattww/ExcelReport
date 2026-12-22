namespace ExcelReportLib.WorksheetState;

internal sealed class NonRectangularFormulaRefException(string message) : InvalidOperationException(message);
