using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ExcelReportLib.DSL.AST
{
    /// <summary>
    /// Represents workbook ast.
    /// </summary>
    public sealed class WorkbookAst
    {
        /// <summary>ブック反復の入力式。単一ブックでは null。</summary>
        public string? FromExpression { get; }

        /// <summary>各ブックの入力項目を参照する変数名。</summary>
        public string VarName { get; }

        /// <summary>
        /// Gets or sets the styles.
        /// </summary>
        public StylesAst? Styles { get; init; }         // <styles>（任意）

        /// <summary>
        /// Gets or sets the chart palette.
        /// </summary>
        public ChartPaletteAst? ChartPalette { get; init; } // <chartPalette>（任意）
        
        /// <summary>
        /// Gets or sets the components.
        /// </summary>
        public IReadOnlyList<ComponentAst>? Components { get; init; } // <component>*
        /// <summary>
        /// Gets or sets the component inports.
        /// </summary>
        public IReadOnlyList<ComponentImportAst>? ComponentInports { get; init; } // <componentImport>*
        /// <summary>
        /// Gets or sets the sheets.
        /// </summary>
        public IReadOnlyList<SheetAst> Sheets { get; init; } =default!; // <sheet>+


        /// <summary>
        /// Gets or sets the span.
        /// </summary>
        public SourceSpan? Span { get; init; }

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        public string FilePath { get; init; } = string.Empty; // この AST が生成されたファイルのパス


        /// <summary>ブックの反復元・変数・シート定義をXMLから読み込みます。</summary>
        /// <param name="workbookElem">入力のworkbook要素。</param>
        /// <param name="issues">解析の診断。</param>
        /// <param name="filePath">相対パスの起点となるファイル。</param>
        public WorkbookAst(XElement workbookElem, List<Issue> issues, string? filePath = null)
        {
            var ns = workbookElem.Name.Namespace;
            var from = workbookElem.Attribute("from");
            var fromElement = workbookElem.Element(ns + "from");
            var variable = workbookElem.Attribute("var");
            var varElement = workbookElem.Element(ns + "var");
            FromExpression = from is null && fromElement is null ? null
                : SheetAst.ResolvePreferredText(workbookElem, from, fromElement, "from", issues);
            var varName = SheetAst.ResolvePreferredText(workbookElem, variable, varElement, "var", issues);
            VarName = string.IsNullOrWhiteSpace(varName) ? "item" : varName;
            if ((FromExpression is not null || variable is not null || varElement is not null)
                && string.IsNullOrWhiteSpace(FromExpression))
            {
                issues.Add(new Issue { Severity = IssueSeverity.Fatal, Kind = IssueKind.UndefinedRequiredAttribute,
                    Message = "ブックの反復には from 式が必要です。", EnglishMessage = "Workbook repetition requires a from expression.", Span = SourceSpan.CreateSpanAttributes(workbookElem) });
            }

            // ルート <workbook> 要素から各子要素を AST に変換する。
            // ルートのファイルパスが与えられた場合、それを基準に相対パスを解決する。失敗したら空文字列
            var dslDir = (filePath is null) ? "" : Path.GetDirectoryName(filePath) ?? "";
            
            var stylesElem = workbookElem.Element(workbookElem.Name.Namespace + StylesAst.TagName);
            StylesAst? stylesAst = stylesElem != null ? new StylesAst(stylesElem, issues, dslDir) : null;

            var chartPaletteElem = workbookElem.Element(workbookElem.Name.Namespace + ChartPaletteAst.TagName);
            ChartPaletteAst? chartPaletteAst = chartPaletteElem != null ? new ChartPaletteAst(chartPaletteElem, issues) : null;

            var componentElems = workbookElem.Elements(workbookElem.Name.Namespace + ComponentAst.TagName);
            var components = componentElems.Select(e => new ComponentAst(e, issues)).ToList();

            var sheetElems = workbookElem.Elements(workbookElem.Name.Namespace + SheetAst.TagName);
            var sheets = sheetElems.Select(e => new SheetAst(e, issues)).ToList();

            var componentImportsElems = workbookElem.Elements(workbookElem.Name.Namespace + ComponentImportAst.TagName);
            var componentImports = componentImportsElems.Select(e => new ComponentImportAst(e, issues, dslDir)).ToList();

            Styles = stylesAst;
            ChartPalette = chartPaletteAst;
            Components = components;
            ComponentInports = (componentImports.Count == 0) ? null : componentImports;
            Sheets = sheets;
            Span = SourceSpan.CreateSpanAttributes(workbookElem);
        }
    }
}
