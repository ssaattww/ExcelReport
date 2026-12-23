using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ExcelReportLib.DSL.AST.LayoutNode
{
    /// <summary>
    /// Represents layout node ast.
    /// </summary>
    public abstract class LayoutNodeAst : ICellAst
    {
        /// <summary>
        /// attributes
        /// </summary>
        public Placement Placement { get; private set; }

        /// <summary>
        /// 定義位置
        /// </summary>
        public SourceSpan? Span { get; private set; }

        /// <summary>
        /// Gets or sets the style refs.
        /// </summary>
        public IReadOnlyList<StyleRefAst> StyleRefs { get; private set; }

        /// <summary>
        /// Gets or sets the style.
        /// </summary>
        public IReadOnlyList<StyleAst> Style { get; private set; }

        private static readonly IReadOnlyDictionary<string, Func<XElement, List<Issue>, LayoutNodeAst>>LayoutNodeFactories =
        new Dictionary<string, Func<XElement, List<Issue>, LayoutNodeAst>>(StringComparer.Ordinal)
        {
            [GridAst.TagName] = (elem, issues) => new GridAst(elem, issues),
            [UseAst.TagName] = (elem, issues) => new UseAst(elem, issues),
            [RepeatAst.TagName] = (elem, issues) => new RepeatAst(elem, issues),
            [CellAst.TagName] = (elem, issues) => new CellAst(elem, issues),
        };
        /// <summary>
        /// Represents allowed layout node names.
        /// </summary>
        public static readonly ISet<string> AllowedLayoutNodeNames = new HashSet<string>(LayoutNodeFactories.Keys, StringComparer.Ordinal);


        /// <summary>
        /// Creates a layout node AST instance from an XML element.
        /// </summary>
        /// <param name="elem">The source XML element.</param>
        /// <param name="issues">The collection used to collect discovered issues.</param>
        /// <returns>The resulting layout node ast.</returns>
        public static LayoutNodeAst LayoutNodeAstFactory(XElement elem, List<Issue> issues)
        {
            if (!LayoutNodeFactories.TryGetValue(elem.Name.LocalName, out var factory))
            {
                return ThrowUnknownLayoutNode(elem, issues);
            }

            var layoutNodeAst = factory(elem, issues);

            var styleRefElems = elem.Elements(elem.Name.Namespace + StyleRefAst.TagName);
            var stylerefs = styleRefElems.Select(e => new StyleRefAst(e, issues)).ToList();
            
            var styleElems = elem.Elements(elem.Name.Namespace + StyleAst.TagName);
            var styles = styleElems.Select(e => new StyleAst(e, issues)).ToList();

            layoutNodeAst.StyleRefs = stylerefs;
            layoutNodeAst.Style = styles;
            layoutNodeAst.Span = SourceSpan.CreateSpanAttributes(elem);
            layoutNodeAst.Placement = Placement.ParsePlacementAttributes(elem, issues);
            return layoutNodeAst;

        }

        internal static string? ReadFormulaRefScope(XElement owner, List<Issue> issues)
        {
            var rawScope = owner.Attribute("formulaRefScope")?.Value;
            if (string.IsNullOrWhiteSpace(rawScope))
            {
                return null;
            }

            if (string.Equals(rawScope, "local", StringComparison.OrdinalIgnoreCase))
            {
                return "local";
            }

            if (string.Equals(rawScope, "global", StringComparison.OrdinalIgnoreCase))
            {
                return "global";
            }

            issues.Add(new Issue
            {
                Severity = IssueSeverity.Warning,
                Kind = IssueKind.InvalidAttributeValue,
                Message = $"<{owner.Name.LocalName}> 要素の formulaRefScope には 'local' または 'global' を指定してください。'{rawScope}' は無効のため 'global' として扱います。",
                EnglishMessage = $"Invalid formulaRefScope on <{owner.Name.LocalName}>: '{rawScope}'. Expected 'local' or 'global'; using 'global'.",
                Span = SourceSpan.CreateSpanAttributes(owner),
            });

            return "global";
        }

        private static LayoutNodeAst ThrowUnknownLayoutNode(
            XElement elem,
            IList<Issue> issues)
        {
            issues.Add(new Issue
            {
                Message = $"Unknown layout node: {elem.Name.LocalName}",
                Span = SourceSpan.CreateSpanAttributes(elem),
            });

            throw new InvalidOperationException(
                $"Unknown layout node: {elem.Name.LocalName}");
        }
    }
}
