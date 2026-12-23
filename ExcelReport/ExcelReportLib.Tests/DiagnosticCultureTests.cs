using System.Globalization;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ExcelReportLib.DSL;
using ExcelReportLib.ExpressionEngine;
using ExcelReportLib.ExcelTemplate;
using ExcelReportLib.Logger;
using ExcelReportLib.Renderer;

namespace ExcelReportLib.Tests;

/// <summary>Verifies diagnostic output and compatibility across the public generation APIs.</summary>
public sealed class DiagnosticCultureTests
{
    private const string DuplicateSheet =
        "<workbook xmlns='urn:excelreport:v2'><sheet name='S'/><sheet name='S'/></workbook>";

    /// <summary>Checks the forwarded message and original issue for each logger language.</summary>
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task LoggerCultureIsRespectedWithoutOverwritingIssues(bool asynchronous, bool english)
    {
        var sink = new ReportLogger { DiagnosticCulture = english ? CultureInfo.GetCultureInfo("en-CA") : null };
        var options = new ReportGeneratorOptions { Logger = sink };
        ReportGeneratorResult result;
        if (asynchronous)
        {
            var generator = new AsyncReportGenerator();
            var id = generator.StartGenerate(DuplicateSheet, null, options);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            while (!generator.TryGetResult(id, out result!))
                await Task.Delay(10, timeout.Token);
        }
        else
        {
            result = new ReportGenerator().Generate(DuplicateSheet, null, options);
        }

        using var output = result.Output;
        var entries = result.LogEntries.Where(e => e.Issue != null).ToArray();
        var forwarded = sink.GetEntries().Where(e => e.Issue != null).ToArray();
        Assert.Equal(2, entries.Length);
        Assert.Equal(entries.Length, forwarded.Length);
        for (int i = 0; i < entries.Length; i++)
        {
            var original = result.Issues[i];
            Assert.Equal(IssueKind.DuplicateSheetName, original.Kind);
            Assert.Equal("Sheet 名が重複しています: S", original.Message);
            Assert.Same(original, entries[i].Issue);
            Assert.Same(original, forwarded[i].Issue);
            Assert.Equal(english ? "Duplicate sheet name: S" : original.Message, entries[i].Message);
            Assert.Equal(entries[i].Message, forwarded[i].Message);
        }
    }

    /// <summary>Preserves the original issue callback for each generation API in either language.</summary>
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task GenerationPreservesCustomLoggerDelivery(bool asynchronous, bool english)
    {
        var observer = new IssueObserver();
        var culture = english ? CultureInfo.GetCultureInfo("en-GB") : null;
        var options = new ReportGeneratorOptions
        {
            Logger = observer,
            RenderOptions = new RenderOptions { DiagnosticCulture = culture },
        };
        ReportGeneratorResult result;
        if (asynchronous)
        {
            var generator = new AsyncReportGenerator();
            var id = generator.StartGenerate(DuplicateSheet, null, options);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            while (!generator.TryGetResult(id, out result!))
                await Task.Delay(10, timeout.Token);
        }
        else
        {
            result = new ReportGenerator().Generate(DuplicateSheet, null, options);
        }
        using var output = result.Output;
        Assert.Equal(2, result.Issues.Count);
        Assert.Empty(asynchronous ? observer.Notified : observer.ForwardedEntries);
        Assert.Equal(result.Issues.ToArray(), (asynchronous ? observer.ForwardedEntries : observer.Notified).ToArray());
        foreach (var entries in new[] { observer.GetEntries(), result.LogEntries })
        {
            var diagnostics = entries.Where(e => e.Issue != null).ToArray();
            Assert.Equal(2, diagnostics.Length);
            for (var i = 0; i < diagnostics.Length; i++)
            {
                var issue = result.Issues[i];
                Assert.Same(issue, diagnostics[i].Issue);
                Assert.Equal(english ? "Duplicate sheet name: S" : issue.Message, diagnostics[i].Message);
            }
        }
    }

    /// <summary>Checks that caching preserves Roslyn's error code and source location.</summary>
    [Fact]
    public void CachedCompilerErrorKeepsOriginalCodeAndLocation()
    {
        var engine = new ExpressionEngine.ExpressionEngine();
        var context = new ExpressionContext(null, null);
        var first = engine.Evaluate("@(unknown_60)", context);
        var second = engine.Evaluate("@(unknown_60)", context);
        Assert.False(first.UsedCache);
        Assert.True(second.UsedCache);
        var message = Assert.Single(first.Issues).Message;
        Assert.Contains("(4,18): error CS0103:", message);
        Assert.Equal(message, Assert.Single(second.Issues).Message);
    }

    /// <summary>Reads the emitted diagnostic worksheet and compares it with the report log.</summary>
    [Fact]
    public void GeneratedDiagnosticWorksheetMatchesEnglishIssueAndLog()
    {
        const string xml = """
            <workbook xmlns="urn:excelreport:v2">
              <sheet name="S">
                <chart type="line" r="2" c="1" category="A1:A2"><series value="B1:B3"/></chart>
              </sheet>
            </workbook>
            """;
        var english = CultureInfo.GetCultureInfo("en-GB");
        var result = new ReportGenerator().Generate(xml, null, new ReportGeneratorOptions
        {
            RenderOptions = new RenderOptions { DiagnosticCulture = english },
        });
        using var output = result.Output!;
        Assert.NotNull(output);
        var expected = "Chart 'line' has inconsistent lengths: category=2, value=3";
        var issue = Assert.Single(result.Issues, i => i.GetMessage(english) == expected);
        Assert.Equal(expected, issue.GetMessage(english));
        Assert.Contains(result.LogEntries, entry => ReferenceEquals(entry.Issue, issue) && entry.Message == expected);

        output.Position = 0;
        using var workbook = SpreadsheetDocument.Open(output, false);
        var book = workbook.WorkbookPart!;
        var sheet = book.Workbook.Descendants<Sheet>().Single(s => s.Name == "_Issues");
        var part = (WorksheetPart)book.GetPartById(sheet.Id!);
        Assert.Contains(part.Worksheet.Descendants<Cell>(), cell => cell.InnerText == expected);
    }

    /// <summary>Checks errors when converting an actual Excel template through the public facade.</summary>
    [Fact]
    public void TemplateFacadeForwardsConversionDiagnosticsInRequestedLanguage()
    {
        var path = ExcelTemplateTestWorkbookFactory.CreateUndefinedComponentWorkbookFile();
        try
        {
            var english = CultureInfo.GetCultureInfo("en-GB");
            var result = new ExcelTemplateReportGenerator().GenerateFromExcelTemplate(path, null,
                new ExcelTemplateGenerateOptions
                {
                    ConvertOptions = new ExcelTemplateConvertOptions { DiagnosticCulture = english },
                    ReportGeneratorOptions = new ReportGeneratorOptions
                    {
                        RenderOptions = new RenderOptions { DiagnosticCulture = english },
                    },
                });
            using var output = result.Output;
            var entries = result.LogEntries.Where(e => e.Issue?.Kind == IssueKind.UndefinedComponent).ToArray();
            Assert.NotEmpty(entries);
            Assert.Contains(entries, e => e.Message == "Undefined component reference: Missing");
            Assert.All(entries, e => Assert.Equal(e.Issue!.GetMessage(english), e.Message));
        }
        finally
        {
            File.Delete(path);
        }
    }

    private sealed class IssueObserver : IReportLogger
    {
        private readonly ReportLogger sink = new();
        /// <summary>Issues received through the dedicated callback.</summary>
        public List<Issue> Notified { get; } = new();
        /// <inheritdoc/>
        public void LogIssue(Issue issue, ReportPhase? phase = null)
        {
            Notified.Add(issue);
            sink.LogIssue(issue, phase);
        }
        /// <summary>Issues received as normalized log entries.</summary>
        public List<Issue> ForwardedEntries { get; } = new();
        /// <inheritdoc/>
        public void Log(LogEntry entry)
        {
            if (entry.Issue is { } issue) ForwardedEntries.Add(issue);
            sink.Log(entry);
        }
        /// <inheritdoc/>
        public void Log(LogLevel l, string m, ReportPhase? p = null, Issue? i = null) => sink.Log(l, m, p, i);
        /// <inheritdoc/>
        public void Debug(string m, ReportPhase? p = null) => sink.Debug(m, p);
        /// <inheritdoc/>
        public void Info(string m, ReportPhase? p = null) => sink.Info(m, p);
        /// <inheritdoc/>
        public void Warning(string m, ReportPhase? p = null) => sink.Warning(m, p);
        /// <inheritdoc/>
        public void Error(string m, ReportPhase? p = null) => sink.Error(m, p);
        /// <inheritdoc/>
        public IReadOnlyList<LogEntry> GetEntries() => sink.GetEntries();
        /// <inheritdoc/>
        public IReadOnlyList<LogEntry> GetEntries(LogLevel l) => sink.GetEntries(l);
        /// <inheritdoc/>
        public IReadOnlyList<LogEntry> GetAuditTrail() => sink.GetAuditTrail();
        /// <inheritdoc/>
        public void Clear() => sink.Clear();
    }
}
