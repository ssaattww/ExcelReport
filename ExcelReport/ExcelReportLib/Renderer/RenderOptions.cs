namespace ExcelReportLib.Renderer;

/// <summary>
/// Represents render options.
/// </summary>
public sealed class RenderOptions
{
    /// <summary>Optional display language for workbook diagnostics. Unset preserves the original message.</summary>
    public System.Globalization.CultureInfo? DiagnosticCulture { get; init; }

    /// <summary>
    /// Gets or sets the template name.
    /// </summary>
    public string? TemplateName { get; init; }

    /// <summary>
    /// Gets or sets the data source.
    /// </summary>
    public string? DataSource { get; init; }

    /// <summary>
    /// Gets or sets the generated at.
    /// </summary>
    public DateTimeOffset? GeneratedAt { get; init; }

    /// <summary>
    /// Gets or sets progress callback invoked during rendering.
    /// </summary>
    public Action<RenderProgressInfo>? ProgressReporter { get; init; }
}
