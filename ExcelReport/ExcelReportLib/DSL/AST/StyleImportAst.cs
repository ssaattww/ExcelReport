using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using ExcelReportLib.DSL;

namespace ExcelReportLib.DSL.AST
{
    /// <summary>
    /// Represents style import ast.
    /// </summary>
    public class StyleImportAst : IAst<StyleImportAst>
    {
        /// <summary>
        /// Gets the DSL element tag name.
        /// </summary>
        public static string TagName => "styleImport";
        /// <summary>
        /// Gets or sets the path str.
        /// </summary>
        public string PathStr { get; init; }

        /// <summary>
        /// Gets or sets the href raw.
        /// </summary>
        public string HrefRaw { get; init; }
        /// <summary>
        /// Gets or sets the span.
        /// </summary>
        public SourceSpan? Span { get; init; }

        /// <summary>
        /// Gets or sets the styles ast.
        /// </summary>
        public StylesAst StylesAst { get; init; }
        /// <summary>
        /// Initializes a new instance of the style import ast type.
        /// </summary>
        /// <param name="elem">The source XML element.</param>
        /// <param name="issues">The collection used to collect discovered issues.</param>
        /// <param name="dslDir">The base directory used to resolve relative imports.</param>
        public StyleImportAst(XElement elem, List<Issue> issues, string dslDir = "")
        {
            Span = SourceSpan.CreateSpanAttributes(elem);

            var hrefElem = elem.Attribute("href");
            if (hrefElem == null)
            {
                issues.Add(
                    new Issue
                    {
                        Kind = IssueKind.UndefinedRequiredAttribute,
                        Severity = IssueSeverity.Error,
                        Message = "StylesImport 要素に href 属性がありません。",
                        EnglishMessage = "The <styleImport> element requires an href attribute.",
                        Span = Span,
                    });
                HrefRaw = string.Empty;
                return;
            }
            HrefRaw = hrefElem.Value;

            bool isPathRooted = Path.IsPathRooted(HrefRaw);
            if (false == isPathRooted && dslDir == String.Empty)
            {
                dslDir = System.IO.Directory.GetCurrentDirectory();
                issues.Add(
                    new Issue
                    {
                        Kind = IssueKind.LoadFile,
                        Severity = IssueSeverity.Info,
                        Message = "DSL ファイルのディレクトリが指定されていないため、カレントディレクトリを使用します。",
                        EnglishMessage = "No DSL file directory was supplied; using the current directory.",
                        Span = Span,
                    });
            }

            PathStr = isPathRooted ? HrefRaw : Path.Combine(dslDir, HrefRaw);
            if (false == File.Exists(PathStr))
            {
                issues.Add(
                    new Issue
                    {
                        Kind = IssueKind.LoadFile,
                        Severity = IssueSeverity.Error,
                        Message = $"styleImport で指定されたファイルが見つかりません: {PathStr} filePathでDSL Parserを呼び出すことを検討してください",
                        EnglishMessage = $"The file specified by <styleImport> was not found: {PathStr}. Parse from a file to resolve relative paths against its directory.",
                        Span = Span,
                    });
                return;
            }

            using var stream = System.IO.File.OpenRead(PathStr);
            XDocument? doc;
            try
            {
                doc = XDocument.Load(stream, LoadOptions.SetLineInfo);
                var ns = doc.Root!.Name.Namespace;
                if (!string.Equals(ns.NamespaceName, DslContract.NamespaceUri, StringComparison.Ordinal))
                {
                    issues.Add(new Issue
                    {
                        Severity = IssueSeverity.Fatal,
                        Kind = IssueKind.SchemaViolation,
                        Message = $"styleImport の namespace は '{DslContract.NamespaceUri}' のみサポートします。入力: '{ns.NamespaceName}' ({PathStr})",
                        EnglishMessage = $"Unsupported namespace '{ns.NamespaceName}' in <styleImport>; expected '{DslContract.NamespaceUri}' ({PathStr}).",
                        Span = SourceSpan.CreateSpanAttributes(doc.Root!),
                    });
                    return;
                }

                if (!string.Equals(doc.Root!.Name.LocalName, StylesAst.TagName, StringComparison.Ordinal))
                {
                    issues.Add(new Issue
                    {
                        Severity = IssueSeverity.Fatal,
                        Kind = IssueKind.SchemaViolation,
                        Message = $"styleImport のルート要素は <{StylesAst.TagName}> である必要があります。入力: <{doc.Root!.Name.LocalName}> ({PathStr})",
                        EnglishMessage = $"The root of a <styleImport> file must be <{StylesAst.TagName}>; found <{doc.Root!.Name.LocalName}> ({PathStr}).",
                        Span = SourceSpan.CreateSpanAttributes(doc.Root!),
                    });
                    return;
                }

                var importDir = Path.GetDirectoryName(PathStr) ?? string.Empty;
                StylesAst = new StylesAst(doc.Root!, issues, importDir);
            }
            catch (XmlException ex)
            {
                issues.Add(new Issue
                {
                    Severity = IssueSeverity.Fatal,
                    Kind = IssueKind.XmlMalformed,
                    Message = ex.Message,
                });
                return;
            }
        }
    }
}
