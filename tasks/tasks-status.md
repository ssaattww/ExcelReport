# Tasks Status

Last Updated: 2026-12-23
Scope: ExcelReport開発 - issue #36 formulaRef の矩形対応 / issue #16 シート間参照 / issue #43 非同期api対応 / issue #58 Excelテンプレート対応（実装完了） / issue #61 ExcelTemplateのsheet repeat定義対応（実装完了） / README刷新（Chart・Async） / issue #60 診断の英語出力

## Progress Summary
- 2026-12-23 issue #60: 診断の英語指定と既定互換の回帰試験を追加。[実装・試験記録](../reports/issue60-diagnostic-culture.md)。通常レビュー必須0。公式CIと正式独立レビュー待ち。 [通常レビュー](../reports/issue60-normal-review.md)。
- 2026-12-23 issue #36: `4763b80` の修正差分と `88978ef` の報告に対する通常判定GO、必須0件。試験名299件と成功名の完全一致を確認。公開版のCIと同一独立担当の解消確認が残っています。 [通常レビュー](../reports/issue36-normal-review.md)

- 2026-12-23 issue #36: I36-01〜03 の修正を `4763b80` に固定。元の独立実験を再実行し、系列終点の名前衝突・親系列への書式・図表系列の残存を確認。 [修正・検証内容](../reports/issue36-formula-ref-rectangle-implementation-2026-12-23.md)

- 2026-12-23 issue #36: 通常再レビューで N36-01 の解消、必須指摘0件を確認。製品とテスト用 XSD の同期漏れは3ケースの回帰テストで検出できるようにしたため、別の汎用スキル変更は追加しない。公式PR CI・正式独立レビューはこれから。 [通常レビュー](../reports/issue36-normal-review.md)

- 2026-12-23 issue #36: grid／repeat の系列名、完全な矩形の解決、穴の診断、標準・fixture XSD の同期を確認。追加18件／全285件成功。PR・CI・マージは未実施。 [実装報告](../reports/issue36-formula-ref-rectangle-implementation-2026-12-23.md)
- 2026-04-16 issue#61 ExcelTemplateのsheet repeat定義対応（実装完了）: `__sheet_meta/__workbook_meta` shape 抽出、Workbook階層XMLパース/検証、`sheet@from/var` 契約拡張、serializer出力、converter/E2Eテストを実装。sub-agent review（`gpt-5.3-codex` / high）を2ラウンド実施し、round2で `No findings`（`reports/issue61-review-round1.md`, `reports/issue61-review-round2.md`）
- 2026-04-16 issue#61 ExcelTemplateのsheet repeat定義対応（計画更新）: 実装に必要な作業を再分解し、`__sheet_meta/__workbook_meta` の抽出・検証・契約拡張・シリアライズ・統合検証までを `R61-01..R61-08` として再定義
- 2026-04-16 issue#61 ExcelTemplateのsheet repeat定義対応（設計修正）: ユーザー指摘に合わせ、`__sheet_meta` で参照する shape 名を `__workbook_meta` に固定し、Workbook階層XMLをこの1 shapeへ集約する方針を設計へ反映
- 2026-04-16 issue#61 ExcelTemplateのsheet repeat定義対応（設計修正）: ユーザー指摘に合わせ、shape 記法を Workbook階層XML（`<workbook><sheets><sheet ... /></sheets></workbook>`）へ変更し、将来の外部コンポーネントロード/workbook repeat 拡張点を設計へ明記
- 2026-04-16 issue#61 ExcelTemplateのsheet repeat定義対応（設計）: 案1.1（セル）/案1.2（シェイプ）/案2（xmltemplate併用）を比較し、`__sheet_meta` + shape(Workbook階層XML) を採用案として設計書に反映。記録を `reports/issue61-exceltemplate-sheet-repeat-design-2026-04-16.md` に保存
- 2026-04-14 issue#58 最終review完了: `gpt-5.4` / `high` round 7 で findings なしを確認し、`reports/issue58-final-review-2026-04-14-round7.md` に記録
- 2026-04-14 issue#58 最終検証: `ExcelTemplateOutputContractBuilderTests|ExcelTemplateEndToEndTests|ExcelTemplateConverterTests|ExcelTemplateReportGeneratorTests` 17件通過、`ExcelReportLib.Tests` 全体259件通過
- 2026-04-14 issue#58 収束確認: shorthand/local scope 正規化、複数 `GroupBlock` happy-path E2E、tasks/phases の残件0整合を確認
- 2026-04-14 issue#58 review対応: `EnableSchemaValidation=false` でも `DslParser` の非schema検証を継続するよう `ExcelTemplateConverter` を修正し、review round 2 記録を `reports/issue58-converter-review-2026-04-14-round2.md` に保存
- 2026-04-14 issue#58 実装完了: `UseTriggerParser` に `styleOverflow` を追加し、Excel shorthand expression を emitted DSL の runtime 互換 `@(...)` 形へ正規化
- 2026-04-14 issue#58 E2E追加: nested `GroupBlock` / `ItemRow` / `styleOverflow=edge` / `cell@formula` の happy-path と、`MergedCellBoundaryViolation` / `UnsupportedExcelTemplateFeature` の negative-path を facade 経由で固定
- 2026-04-14 issue#58 review試行: `gpt-5.4` / `high` review を `timeout 15s codex exec review` で再試行したが、sandbox の network 制限により timeout したため `reports/issue58-dsl-compatibility-e2e-review-2026-04-14.md` に記録
- 2026-04-14 issue#58 設計同期: emitted DSL の expression 正規化と `styleOverflow` trigger を `Design/ExcelTemplate/ExcelTemplate_DetailDesign.md` に反映
- 2026-04-14 issue#58 検証: `ExcelTemplateEndToEndTests` 3件、関連86件、`ExcelReportLib.Tests` 全体256件通過
- 2026-04-14 issue#58 記録: DSL互換 hardening/E2E 実装記録と review 記録を `reports/issue58-dsl-compatibility-e2e-2026-04-14.md` / `reports/issue58-dsl-compatibility-e2e-review-2026-04-14.md` に保存
- 2026-04-14 issue#58 残件補正: Phase 14 着手前の棚卸しで、`styleOverflow` の trigger 未対応と Excel shorthand expression の DSL runtime 非互換を確認し、残taskへ追加
- 2026-04-14 issue#58 実装継続: `ExcelTemplateReportGenerator` / `ExcelTemplateGenerateOptions` を追加し、`xlsx -> dsl -> final xlsx` の facade API を既存 `ReportGenerator` 経路へ接続
- 2026-04-14 issue#58 実装補強: non-fatal conversion issue を最終 `ReportGeneratorResult.Issues` に保持しつつ生成を継続し、fatal conversion issue は facade で short-circuit する契約を固定
- 2026-04-14 issue#58 review試行: `gpt-5.4` / `high` review を `timeout 15s codex exec review` で再試行したが、sandbox の network 制限により timeout したため `reports/issue58-excel-template-facade-review-2026-04-14.md` に記録
- 2026-04-14 issue#58 検証: `ExcelTemplateReportGeneratorTests` 3件、関連81件、`ExcelReportLib.Tests` 全体251件通過
- 2026-04-14 issue#58 記録: facade 実装記録と review 記録を `reports/issue58-excel-template-facade-2026-04-14.md` / `reports/issue58-excel-template-facade-review-2026-04-14.md` に保存
- 2026-04-14 issue#58 残件再棚卸し: `Design/ExcelTemplate/ExcelTemplate_DetailDesign.md` と tasks/phases を突合し、残作業は `Phase 12-14 / R58-07..R58-12` で網羅されていることを確認（追加 task/phase なし）
- 2026-04-14 issue#58 実装継続: `ExcelTemplateConverter` / `ExcelTemplateConversionResult` / `ExcelTemplateConvertOptions` を追加し、conversion-only API を `Text + Issues` 返却へ統合
- 2026-04-14 issue#58 review対応: corrupt workbook 入力で漏れていた `FileFormatException` を fatal `IssueKind.LoadFile` へ集約し、schema validation opt-out を含む integration test を補強
- 2026-04-14 issue#58 review試行: `gpt-5.4` / `high` review を `codex exec review` で再試行したが、sandbox の network 制限（dns/websocket `Operation not permitted`）で完了できず、結果を `reports/issue58-conversion-api-review-2026-04-14.md` に記録
- 2026-04-14 issue#58 検証: `ExcelTemplateConverterTests` 4件、関連32件、`ExcelReportLib.Tests` 全体248件通過
- 2026-04-14 issue#58 記録: conversion API 実装記録と review 記録を `reports/issue58-conversion-api-2026-04-14.md` / `reports/issue58-conversion-api-review-2026-04-14.md` に保存
- 2026-04-13 issue#58 テスト追加: serializer/emitter の external snapshot として `Issue58_StandardTemplate_Debug.xml` / `Issue58_StandardTemplate_Dsl.xml` を追加
- 2026-04-13 issue#58 review完了: `gpt-5.4` / `high` sub-agent review で snapshot 差分の findings なしを確認
- 2026-04-13 issue#58 検証: `ExcelTemplateSnapshotTests` 2件、関連28件、`ExcelReportLib.Tests` 全体244件通過
- 2026-04-13 issue#58 記録: snapshot 実装記録と review 記録を `reports/issue58-snapshots-2026-04-13.md` / `reports/issue58-snapshots-review-2026-04-13.md` に保存
- 2026-04-13 issue#58 実装継続: `DslEmitter` を追加し、DSL 互換 `XDocument` を UTF-8 declaration 付き DSL text へ出力可能化
- 2026-04-13 issue#58 実装完了: `cell@formula` / explicit `styleOverflow` / `direction=\"down\"` を emitted DSL text に保持する経路を固定
- 2026-04-13 issue#58 review完了: `gpt-5.4` / `high` sub-agent review で `DslEmitter` 差分の findings なしを確認
- 2026-04-13 issue#58 検証: `DslEmitterTests` 2件、関連26件、`ExcelReportLib.Tests` 全体242件通過
- 2026-04-13 issue#58 記録: emitter 実装記録と review 記録を `reports/issue58-dsl-emitter-2026-04-13.md` / `reports/issue58-dsl-emitter-review-2026-04-13.md` に保存
- 2026-04-13 issue#58 実装継続: `XmlTemplateSerializer` を追加し、`workbook/component/grid/sheet/cell/use/repeat` の DSL 互換 XML 出力を実装
- 2026-04-13 issue#58 review対応: serializer の XSD validation 検証を追加し、未解決 component は DSL 本体から除外して comment に退避、style-only empty cell / explicit `styleOverflow` の分岐テストを補強
- 2026-04-13 issue#58 review完了: `gpt-5.4` / `high` sub-agent 再 review で findings なしを確認
- 2026-04-13 issue#58 検証: `XmlTemplateSerializerTests` 4件、関連24件、`ExcelReportLib.Tests` 全体240件通過
- 2026-04-13 issue#58 記録: serializer 実装記録と review 記録を `reports/issue58-xml-template-serializer-2026-04-13.md` / `reports/issue58-xml-template-serializer-review-2026-04-13.md` に保存
- 2026-04-13 issue#58 実装継続: `ExcelTemplateOutputContractBuilder` と output contract model を追加し、component/sheet 分類・cell/use/repeat-use 正規化・issue 集約を固定
- 2026-04-13 issue#58 review対応: `styleOverflow` を未指定と明示 `none` で区別できる contract に修正し、未解決 component 文脈保持と style-only/malformed trigger の契約テストを補強
- 2026-04-13 issue#58 review完了: `gpt-5.4` / `high` sub-agent 再 review で findings なしを確認
- 2026-04-13 issue#58 検証: output contract 3件、ExcelTemplate 系20件、`ExcelReportLib.Tests` 全体236件通過
- 2026-04-13 issue#58 記録: output contract 実装記録と review 記録を `reports/issue58-output-contract-2026-04-13.md` / `reports/issue58-output-contract-review-2026-04-13.md` に保存
- 2026-04-13 issue#58 実装継続: `ExcelTemplateValidator` を追加し、merged range 境界違反・malformed use trigger・unsupported conditional formatting を Error 化
- 2026-04-13 issue#58 実装修正: `UseTriggerParser` を top-level comma tokenizer へ補強し、`from:` 式内カンマを含む trigger を正しく解析可能化
- 2026-04-13 issue#58 検証: validator/extractor 6件、関連89件、`ExcelReportLib.Tests` 全体233件通過
- 2026-04-13 issue#58 記録: validator 実装記録と review 記録を `reports/issue58-validator-and-trigger-hardening-2026-04-13.md` / `reports/issue58-validator-review-2026-04-13.md` に保存
- 2026-04-13 issue#58 実装継続: `UseTriggerParser` を追加し、`{{use:...}}` / `repeat + use` の最小文法を構造化して `direction=\"down\"` を固定
- 2026-04-13 issue#58 検証: `ExcelTemplateUseTriggerParserTests` 5件通過、`ExcelReportLib.Tests` 全体228件通過
- 2026-04-13 issue#58 review試行: `gpt-5.4` / `high` review は network 制限で中断し、結果を `reports/issue58-use-trigger-parser-review-2026-04-13.md` に記録
- 2026-04-13 issue#58 記録: use trigger parser 実装内容を `reports/issue58-use-trigger-parser-2026-04-13.md` に記録
- 2026-04-13 issue#58 実装継続: `ExcelTemplateComponentRangeResolver` を追加し、`__component_<Name>` の defined name 優先解決と candidate bbox 自動判定を実装
- 2026-04-13 issue#58 検証: `ExcelTemplateComponentRangeResolverTests` 5件通過、`ExcelReportLib.Tests` 全体223件通過
- 2026-04-13 issue#58 review試行: `gpt-5.4` / `high` review は network 制限で中断し、結果を `reports/issue58-component-range-resolver-review-2026-04-13.md` に記録
- 2026-04-13 issue#58 記録: component range resolver 実装内容を `reports/issue58-component-range-resolver-2026-04-13.md` に記録
- 2026-04-13 issue#58 実装継続: `ExcelTemplateExtractor` と中間モデル（workbook/sheet/cell/style/component range）を追加し、xlsx から sheet/cell/formula/defined name/merged cell を読取可能化
- 2026-04-13 issue#58 検証: `ExcelTemplateExtractorTests` 2件通過、`ExcelReportLib.Tests` 全体218件通過
- 2026-04-13 issue#58 記録: extractor 実装と review 試行結果を `reports/issue58-excel-template-extractor-2026-04-13.md` に記録
- 2026-04-13 issue#58 テスト補強: `styleOverflow=edge` の down/corner runtime テストを追加し、`LayoutNodeTests|ValidateDslTests|DslParserTests|LayoutEngineTests` 72件通過、`ExcelReportLib.Tests` 全体216件通過
- 2026-04-13 issue#58 review記録: `gpt-5.4` / `high` review 試行結果と残留リスクを `reports/issue58-dsl-contract-extension-review-2026-04-13.md` に記録
- 2026-04-12 issue#58 実装開始: `cell@formula` / `use@styleOverflow` の DSL 契約拡張、`ValidateDsl` 補完検証、`LayoutEngine` の `styleOverflow=edge` post-expand 補完、`TemplateRangeOverflow` Warning を実装
- 2026-04-12 issue#58 検証: `LayoutNodeTests|ValidateDslTests|DslParserTests|LayoutEngineTests` 70件通過、`ExcelReportLib.Tests` 全体214件通過
- 2026-04-12 issue#58 設計修正: 挿入先書式は任意（mustではない）を明記し、3x3外枠+中央useの外枠追従拡張ルール（子範囲+余白）を追加
- 2026-04-12 issue#58 設計修正: サイズ不一致を行方向だけでなく列方向も対象化し、`TemplateRangeOverflow` に `deltaRows/deltaCols` 記録を追加
- 2026-04-12 issue#58 可視化再修正: 挿入元/挿入先SVGにもテンプレート定義罫線（実線/破線）を反映し、出力SVGとの見た目整合を改善
- 2026-04-12 issue#58 可視化方針修正: SVGを説明用着色から実運用見た目へ変更し、ExcelTemplate/出力Excelに寄せた表記へ統一
- 2026-04-12 issue#58 可視化修正: 展開後SVGの書式表現を再設計し、親外枠/子明細bottom/競合辺(子優先+Warning)を線種で明示
- 2026-04-12 issue#58 可視化追加: C#サンプルデータ展開後のセル値SVG（`expanded-cell-values-from-csharp.svg`）を設計書へ追加
- 2026-04-12 issue#58 可視化更新: セル表示値のSVGを挿入先/挿入元で分離（`insert-target-cell-values.svg` / `insert-source-cell-values.svg`）、書式説明はMarkdown表へ移管
- 2026-04-12 issue#58 設計補完: 挿入データ用C# class（`InvoiceData/GroupData/ItemData`）とサンプルデータを設計書へ追加
- 2026-04-12 issue#58 範囲定義設計: コンポーネント定義範囲を「DefinedName明示指定 + 自動判定フォールバック」で定義し、検証/エラー条件を追加
- 2026-04-12 issue#58 設計補強: 挿入元サイズ > 挿入先想定範囲（例: 3行を1行定義領域へ挿入）の書式保持ルール、`TemplateRangeOverflow` Warning、結合セル境界Errorを追記
- 2026-04-12 issue#58 命名改善: 設計書タイトルを「Excelテンプレート対応」へ変更し、ファイル名を `Design/ExcelTemplate/ExcelTemplate_DetailDesign.md` へ更新
- 2026-04-11 issue#58 可視化強化: Excelセル座標と一致するセルマトリクス表 + SVG図を設計書へ追加
- 2026-04-07 issue#58 懸念深掘り: 実装前チェックリスト（変換契約/展開境界/罫線/性能）を設計書へ追加
- 2026-04-07 issue#58 具体例拡張: セル値/挿入トリガ/罫線競合をMarkdownテーブルで設計書に追記
- 2026-04-07 issue#58 罫線方針追加: 入れ子component時のborder優先順位・辺単位合成・競合Warning・検証ケースを設計へ追記
- 2026-04-07 issue#58 設計具体化: 入れ子コンポーネント定義/シート表現/挿入表現をDSL例付きで追記（実装は未着手）
- 2026-04-07 issue#58 方針見直し: A/B案にC案を加えて比較し、初期採用はA案を維持。対象範囲外へグラフ作成機能を明記
- 2026-04-07 issue#58 要件取得: `gh` 非依存で GitHub issue URL から本文を取得し、設計ドラフトを承認依頼版へ更新
- 2026-04-07 issue#58 着手: 要件本文未取得のため調査レポート `reports/issue58-investigation-2026-04-07.md` を作成
- 2026-04-07 issue#58 設計: 承認前ドラフト `Design/ExcelTemplate/ExcelTemplate_DetailDesign.md` を作成（要件確定待ち）

## Issue #61 ExcelTemplateのsheet repeat定義対応 Remaining Tasks

- 基準日: 2026-04-16
- 現在位置: 完了（実装・検証・review収束済み）
- 残見積り: 0 tasks / 0 実装サイクル
- 注記: 項目名は `#61` だけでなく内容（ExcelTemplate の sheet repeat 定義）を明記する

| Task ID | Title | Status | Phase | Dependencies | Exit Criteria | Estimate |
|---|---|---|---|---|---|---|
| R61-01 | 方式比較と採用設計（セル/シェイプ/xmltemplate）を確定する | Done | 15 | - | 比較結果と採用理由を report + 設計書へ反映済み | 0.5 cycle |
| R61-02 | `__sheet_meta` / `__workbook_meta` の shape 抽出モデルを追加する | Done | 16 | R61-01 | Extractor が固定shape名のXMLテキストを取得し、変換パイプラインへ渡せる | 0.5 cycle |
| R61-03 | Workbook階層XML（`workbook/sheets/sheet`）のパーサを実装する | Done | 16 | R61-02 | `templateSheet/name/from/var` を解釈し、複数sheetノードを構造化できる | 0.5 cycle |
| R61-04 | 固定shape名・XML構造・必須属性の検証を実装する | Done | 16 | R61-03 | `__workbook_meta` 不在/不正XML/不正構造/var-from不整合を issue 化できる | 0.5 cycle |
| R61-05 | output contract を拡張し `sheet@from/var` 情報を保持する | Done | 17 | R61-03, R61-04 | `ExcelTemplateOutputSheet` に from/var が乗り、既存 sheet 出力と共存できる | 0.5 cycle |
| R61-06 | serializer/emitter で `<sheet from=\"...\" var=\"...\">` を出力する | Done | 17 | R61-05 | 変換DSLが runtime の sheet repeat 契約と一致する | 0.5 cycle |
| R61-07 | unit/integration テスト（抽出・検証・DSL snapshot）を追加する | Done | 18 | R61-04, R61-06 | `__workbook_meta` happy/negative と xlsx->dsl 出力が固定される | 0.5 cycle |
| R61-08 | E2Eテスト（xlsx->dsl->final xlsx）で複数シート生成を確認する | Done | 18 | R61-06, R61-07 | `sheet@from/var` 経由で複数シート生成と主要エラー系が検証できる | 0.5 cycle |

## Issue #58 Remaining Tasks

- 基準日: 2026-04-14
- 現在位置: issue #58 完了
- 残見積り: 0 tasks / 0 実装サイクル
- 注記: 下部の既存 `Task List` は旧来の全体タスク集計であり、issue #58 の残タスクはこの節を正として扱う
- 棚卸し結果: `Design/ExcelTemplate/ExcelTemplate_DetailDesign.md` と突合し、Phase 14 へ追加した `styleOverflow` trigger 対応と expression DSL互換 hardening も同サイクルで完了済み

| Task ID | Title | Status | Phase | Dependencies | Exit Criteria | Estimate |
|---|---|---|---|---|---|---|
| R58-01 | 変換出力の最小契約を固定する | Done | 11 | 66a09b1, 1103fbb, fb24ba2 | XML/DSL の出力対象、issue 集約方針、fixture 形式をコード上で固定 | 0.5 cycle |
| R58-02 | `XmlTemplateSerializer` の workbook/component/sheet 出力を実装する | Done | 11 | R58-01 | debug XML が component/sheet/cell/use/repeat を表現できる | 1 cycle |
| R58-03 | `DslEmitter` の基本出力を実装する | Done | 11 | R58-01 | workbook/components/sheets/cells が DSL text へ変換される | 1 cycle |
| R58-04 | `DslEmitter` で `cell@formula` / `styleOverflow` / `direction=\"down\"` を反映する | Done | 11 | R58-03 | 設計どおりの契約が emitted DSL に反映される | 0.5 cycle |
| R58-05 | xlsx -> xml snapshot テストを追加する | Done | 11 | R58-02 | debug XML の snapshot が固定される | 0.5 cycle |
| R58-06 | xlsx -> dsl snapshot テストを追加する | Done | 11 | R58-03, R58-04 | DSL text の snapshot が固定される | 0.5 cycle |
| R58-07 | `ExcelTemplateConverter` と result/options を実装する | Done | 12 | R58-02, R58-03, R58-04 | `ConvertToDsl` / `ConvertToXmlTemplate` が `Text + Issues` を返す | 0.5 cycle |
| R58-08 | conversion-only API の issue 集約と integration test を追加する | Done | 12 | R58-07 | validator/resolver/parser の issues が conversion result に保持される | 0.5 cycle |
| R58-09 | `ExcelTemplateReportGenerator` facade を実装する | Done | 13 | R58-07, R58-08 | `GenerateFromExcelTemplate` が既存 `ReportGenerator` 経路を呼べる | 1 cycle |
| R58-10 | facade の happy-path integration test を追加する | Done | 13 | R58-09 | 基本帳票生成ケースが API 経由で通る | 0.5 cycle |
| R58-11 | use trigger で `styleOverflow` を受け取り emitted DSL へ反映する | Done | 14 | R58-09, R58-10 | `{{use:..., styleOverflow:edge}}` が `use@styleOverflow="edge"` として最終 DSL に残る | 0.5 cycle |
| R58-12 | Excel expression を DSL runtime 互換形へ揃える | Done | 14 | R58-09, R58-10 | Excel cell / trigger の expression が E2E で実行可能な DSL 互換形になる | 0.5 cycle |
| R58-13 | xlsx -> dsl -> final xlsx E2E を追加する | Done | 14 | R58-11, R58-12 | `GroupBlock` / `ItemRow` / `styleOverflow=edge` / `cell@formula` を含む E2E が通る | 1 cycle |
| R58-14 | negative E2E と最終記録を追加する | Done | 14 | R58-11, R58-12, R58-13 | merged violation / unsupported conditional formatting の negative case、reports/tasks/phases の最終同期が完了 | 1 cycle |
- 2026-04-05 issue#16 設計: `Design/SheetReference/SheetReference_DetailDesign.md` を追加し、sheet repeat での動的シート間参照方式を定義
- 2026-04-05 issue#16 仕様化: `cell@value` の式評価結果が `=` 始まり文字列なら数式扱いとする仕様を DSL 設計書へ反映
- 2026-04-05 issue#16 実装: `LayoutEngine.EvaluateCellValue` を拡張し、式評価結果 `=...` を `Formula` として保持
- 2026-04-05 issue#16 テスト: `LayoutEngineTests` / `ReportGeneratorTests` に動的シート間参照の回帰テストを追加
- 2026-04-05 issue#16 検証: 追加2件 + `LayoutEngineTests|ReportGeneratorTests` 74件（計76件）通過
- 2026-04-05 issue#16 follow-up 実装: 式ヘルパー `xl`（`xl.Sheet`/`xl.Ref`/`xl.FormulaRef`）を追加し、シート名エスケープ記述を簡潔化
- 2026-04-05 issue#16 follow-up 検証: `ExpressionEngineTests|ReportGeneratorTests` 58件通過
- 2026-04-05 issue#16 follow-up 検証: C#補間記法 `$\"...\"` で `xl.Ref`/`xl.FormulaRef` を使うE2E/単体テストを追加し、回帰 60件通過
- 2026-04-05 issue#16 follow-up 文書化: 設計書に C#補間記法 `$\"...\"` + `xl.Ref` の記法例を追記
- 2026-04-05 PR#57レビュー対応: `dynamic xl = ...` のローカル宣言を撤去し、ラムダ変数 `xl` との衝突回帰を追加（回帰 61件通過）
- 2026-04-05 PR#57 SubAgentレビュー: 単一SubAgent（codex 5.3 high）で再レビューし、指摘2件（P2/P3）を `reports/subagent-review-pr57-2026-04-05.md` に出力
- 2026-04-05 PR#57 SubAgent指摘対応: `xl` ヘルパーの null/空白入力を Runtime Error 化し、設計書の実装方針を実装実態へ同期（回帰 63件通過）
- 2026-04-05 CI対応: Node.js 20 deprecation warning 対応として workflow 全体に `FORCE_JAVASCRIPT_ACTIONS_TO_NODE24=true` を追加
- 2026-04-05 整理: `ExcelReport/ExcelReportLibTest/TestDsl` を削除し、fixture を `ExcelReport/ExcelReportLib.Tests/TestDsl` へ移設
- 2026-04-05 参照更新: `DslTestFixtures` の fixture パスを `.Tests/TestDsl` 基準へ変更
- 2026-04-05 検証: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj --configuration Release --no-restore` 実行で `Passed 198, Failed 0`
- 2026-04-05 PR作成: README更新を含むPR #52 を作成し、本文に `Closes #48` を記載して issue連携
- 2026-04-05 README追記: QuickStart を component定義ベースへ更新（`component` + `grid` + `repeat` + `use` を含む構成）
- 2026-04-05 README刷新: `README.md` / `README.ja.md` を更新し、DSL `urn:excelreport:v2`・Chart機能・Async API・進捗ポーリング例を反映
- 2026-04-05 README方針反映: ユーザー指摘により README での ClosedXML 対比は記載しない方針へ調整
- 2026-04-05 PR#51 Codexレビュー対応: `TryGetResult` を終端状態ゲート化し、結果公開と終端状態遷移を原子的に統合
- 2026-04-05 PR#51 Codexレビュー対応: `Cancel` の `CancellationTokenSource` 破棄競合を防御し、`ObjectDisposedException` を `false` 返却へ変換
- 2026-04-05 PR#51 検証: `AsyncReportGeneratorTests` 7件 + Release全体198件通過を確認
- 2026-04-05 PR#51 記録: `reports/pr51-codex-review-fixes-2026-04-05.md` を追加
- 2026-04-05 issue#43 フォローアップ: 遅延箇所可視化のため `AsyncReportJobStatus` に総経過時間/フェーズ別経過時間を追加
- 2026-04-05 issue#43 フォローアップ: `RenderingCompletedUnits/RenderingTotalUnits` を追加し、Rendering中の細粒度進捗を取得可能化
- 2026-04-05 issue#43 フォローアップ: `AsyncReportGenerator` で `phase + timestamp` ベースの時間集計を実装し、`TryGetStatus` で実行中スナップショットを返却
- 2026-04-05 issue#43 フォローアップ: `RenderOptions.ProgressReporter` を追加し、レンダラーから進捗ユニット通知を受け取る方式へ拡張
- 2026-04-05 issue#43 フォローアップ: `Remove` を終端状態のみ許可に統一し、削除時に `CancellationTokenSource` を破棄
- 2026-04-05 issue#43 フォローアップ検証: `AsyncReportGeneratorTests` 7件 + 全体198件通過を確認
- 2026-04-05 issue#43 ドキュメント追記: 設計書へポーリングで実行時間/進捗を取得するC#例を追加
- 2026-04-05 issue#43 ドキュメント追記: 設計書へGUI（WinForms/WPF）でUIを固めない非同期ポーリング例を追加
- 2026-04-05 issue#43 記録: `reports/issue43-progress-timing-followup-2026-04-05.md` を追加
- 2026-04-05 issue#43 対応: 非同期API（job起動/進捗取得/結果取得/キャンセル）を設計書作成後に実装
- 2026-04-05 issue#43 設計: `Design/ReportGenerator/ReportGenerator_AsyncApi_DetailDesign.md` を追加
- 2026-04-05 issue#43 検証: `AsyncReportGeneratorTests` 4件 + 全体195件通過を確認
- 2026-04-05 issue#43 記録: `reports/issue43-async-api-design-and-implementation-2026-04-05.md` を追加
- 2026-04-05 issue#37 レビュー実施: SubAgentレビューを3チャンク（DSL/AST/XSD, Layout/WorksheetState, Renderer/Tests/Docs）に分割し、各結果を `reports/subagent-review-issue37-chunk{1..3}-2026-04-05.md` へ出力
- 2026-04-05 issue#37 レビュー統合: `reports/subagent-review-issue37-summary-2026-04-05.md` を作成し、指摘を重大度別に集約
- 2026-04-05 issue#37 指摘対応: chart series OpenXML子要素順（`dPt`/`spPr`）を修正し、`RendererTests`/`ReportGeneratorTests` に schema妥当性検証を追加
- 2026-04-05 issue#37 指摘対応: `formulaRef` 系列解決を named area から分離（専用 series map 化）し、`*End` 衝突時の誤解決を回避
- 2026-04-05 issue#37 指摘対応: `TestDsl/DslDefinition_v2.xsd` を Design版と同期（`sheet/repeat` の `from/var` 属性/要素両対応）
- 2026-04-05 issue#37 指摘対応: `DslParser` の静的座標検証を rows/cols省略時も Excel上限で有効化、ルート要素名検証を追加
- 2026-04-05 検証: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj --no-restore` 実行で `Passed 189, Failed 0`
- 2026-04-05 追跡更新: `Design/Chart/Chart_DetailDesign.md` を追跡対象に追加し、tasks/phases の進捗記録に明示
- 2026-04-05 issue#37 設計レビュー: `Design/Chart/Chart_DetailDesign.md` をレビューし、実装方針を策定
- 2026-04-05 issue#37 方針レビュー: SubAgent（Socrates）に実装方針レビューを依頼し、指摘を反映した方針v2で確定
- 2026-04-05 issue#37 実装: chart DSL/AST/XSD・LayoutEngine・WorksheetState・Renderer（barStacked/line）まで一気通貫で実装
- 2026-04-05 issue#37 テスト: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj --no-restore` 実行で `Passed 185, Failed 0`
- 2026-04-05 記録: `reports/issue37-chart-design-and-plan-review-2026-04-05.md` を作成
- 2026-03-26 CI失敗修正: `LayoutEngineTests.Expand_WhenLocalAndImportedComponentsShareName_LocalComponentWins` の import fixture を `<workbook>` から `<components>` へ修正し、`componentImport` ルート厳格化と整合
- 2026-03-26 再検証: `dotnet test --no-restore` 全件実行で `Passed 179, Failed 0` を確認
- 2026-03-26 PR#47追加レビュー対応(3-6): `FindNamedArea` の global/unique-descendant 衝突時に global優先+Warning化、sheet-scope `conditionalFormatting@formulaRef` は fallback経路のみ local非リーク化
- 2026-03-26 PR#47追加レビュー対応(3-6): `styleImport`/`componentImport` にルート要素名（`styles`/`components`）のFatal検証を追加
- 2026-03-26 テスト追加・更新: `WorksheetStateTests`/`ReportGeneratorTests`/`ValidateDslTests`/`ComponentImportTests`/`StyleImportTests` を更新し 76件通過
- 2026-03-26 PR#47レビュー対応: `sheet` 直下 sibling `cell` の local formulaRef 参照回帰を修正（`LayoutEngine.ExpandSheet` で `cell` は `/sheet` 共有、非`cell` は `/sheet/node-{index}` を維持）
- 2026-03-26 テスト追加: `Expand_SheetCellSiblings_ShareLocalScopePath` / `Generate_SheetCellSiblingFormula_ResolvesLocalFormulaRef` を追加し、関連83件回帰テスト通過
- 2026-03-26 仕様追加: local `formulaRef` の曖昧解決でフォールバック（またはタイブレーク選択）した場合は `IssueSeverity.Warning` を必須化
- 2026-03-26 実装更新: `WorksheetStateBuilder` でフォールバック警告（`IssueKind.FormulaRefResolutionFallback`）を発行し、`ReportGeneratorResult.Issues` / ログへ集約
- 2026-03-26 テスト追加: `WorksheetStateTests` 3件 + `ReportGeneratorTests` 1件で warning発行を検証（`dotnet test --filter \"WorksheetStateTests|ReportGeneratorTests\"`: Passed 57）
- 2026-03-26 環境確認: `dotnet restore` は sandbox では `C:\Users\taiga\AppData\Roaming\NuGet\NuGet.Config` ACL で失敗するが、権限昇格実行で復旧し、その後 `dotnet test --no-restore --no-build` は通常実行で `Passed 165` を確認
- 2026-03-26 仕様確定: local可視性は「同一親の sibling は可視（use/grid/repeat内含む）、別親スコープは不可視」に統一し、`FindNamedArea` に子孫ローカル一意解決を追加
- 2026-03-26 仕様調整: `local` 可視性を「同一スコープの sibling は可視、sibling の内側スコープは不可視」に合わせて調整（`ExpandGrid` の child scope 付与を `cell` とコンテナで分岐）
- 2026-03-26 テスト調整: `LayoutEngineTests.Expand_RepeatGridSiblings_ShareLocalScopePath` へ期待値更新、`Generate_GridSiblingFormula_DoesNotResolveNestedSiblingLocalFormulaRef` を追加
- 2026-03-26 運用改善: `publish-nuget.yml` の push 版数解決を `latest_stable_tag` 基準から `VersionPrefix` チャネル内タグ基準へ変更（`X.Y.Z-pre` の `Z` をタグで継続インクリメント）
- 2026-03-26 受領レビュー: sub-agent 指摘として local formulaRef の nested scope 混線リスク（P1/P2）を確認
- 2026-03-26 運用更新: 設計書ファイル名のバージョンサフィックス（`_v1`等）を廃止（XSDは例外）し、`Design/BasicDesign.md` / `Design/DslDefinition/DslDefinition_DetailDesign.md` / `Design/DslParser/DslParser_DetailDesign.md` へリネーム
- 2026-03-26 レビュー追記: `reports/issue45-area-breaking-change-review-2026-03-26.md` を追加し、top-level sibling 間で local formulaRef スコープが混在し得るリスク（P1）を記録
- 2026-03-26 issue#45 破壊的変更実装: Named target属性を `area` に統一（`repeat@area` / `use@area` / `grid@area`）。`repeat@name` / `use@instance` / `grid@name` はASTでError化し非対応化
- 2026-03-26 実装更新: `INamedAreaTarget.AreaName` で named target解決経路を共通化（Parser/LayoutEngine）
- 2026-03-26 仕様更新: XSDを更新（Design版/TestDsl版）し `UseType@area` / `RepeatType@area` / `GridType@area` を反映
- 2026-03-26 テスト更新: `ReportGeneratorTests`（repeat/use/grid/sheet/formulaRef/local non-leak）・`LayoutEngineTests`・`SheetAstTests`・`WorksheetStateTests`・`ValidateDslTests` を更新/追加
- 2026-03-26 検証: `dotnet test --filter \"FullyQualifiedName~ReportGeneratorTests.Generate_ConditionalFormatting_\"` (Passed 14, Failed 0)
- 2026-03-26 検証: `dotnet test --filter \"...Expand_UseAreaAndRepeatAreaAndGridArea...|...Parse_Sheet_LayoutNodesWithAreaAttributes...|...Build_ConditionalFormatting_Target_NamedArea_PrecedesFormulaRefSeries...|...ValidateDsl_LegacyNamedTargetAttributes...|...ValidateDsl_SheetOptions_TargetGridArea...\"` (Passed 5, Failed 0)
- 2026-03-26 検証: `dotnet test --filter \"FullyQualifiedName~LayoutNodeTests.Parse_Use_HasAreaAttribute|FullyQualifiedName~LayoutNodeTests.Parse_Grid_HasAreaAttribute\"` (Passed 2, Failed 0)
- 2026-03-26 検証: `dotnet test --filter \"FullyQualifiedName~FullTemplate\"` (Passed 8, Failed 0)
- 2026-03-26 回帰検証: `dotnet test --no-build --no-restore --filter \"DslParser/ValidateDsl/LayoutNode/SheetAst/LayoutEngine/WorksheetState/Renderer/ReportGenerator\"` (Passed 127, Failed 0)
- 2026-03-26 総合検証: `dotnet test --no-build --no-restore` (Passed 161, Failed 0)
- 2026-03-26 後処理: repo直下の一時実行痕跡 `.appdata/.nuget/.dotnet` を削除し、以降は `%TEMP%` 配下環境変数でテスト実行
- 2026-03-26 再検証: `%TEMP%/excelreport-codex-env` 環境で `dotnet restore` 成功後、`--no-restore` で再ビルド+回帰 (`Passed 127`, `Passed 161`)
- 2026-03-26 環境対処: sandbox権限制約により `APPDATA` / `DOTNET_CLI_HOME` / `NUGET_PACKAGES` をワークスペース配下へリダイレクトしてテスト実行
- 2026-03-26 運用更新: `Design/BreakingChanges.md` を英語化し、予定バージョン表記を `X.Y.Zより後`（`after X.Y.Z`）へ統一
- 2026-03-26 運用更新: `publish-nuget.yml` から BreakingChanges の自動強制チェックを削除（Actionで失敗させない方針へ変更）
- 2026-03-26 issue#45 着手: `gh issue view 45` で要件を取得し、`conditionalFormatting` の範囲指定を `at` 直接指定から formulaRef 系列解決まで拡張する方針で調査開始
- 2026-03-26 issue#45 実装: `conditionalFormatting@at` で `formulaRef` 系列名を範囲ターゲットとして解決できるよう `WorksheetStateBuilder` を拡張
- 2026-03-26 local対応: `formulaRefScope="local"` 系列名指定時はスコープごとに条件付き書式を展開するよう対応
- 2026-03-26 競合解決: 同名の local/global 系列が共存する場合、`at` 解決は local を優先する仕様に統一
- 2026-03-26 テスト追加: `WorksheetStateTests` 3件 + `ReportGeneratorTests` 2件（issue#45向け）
- 2026-03-26 検証: `dotnet test --filter \"ConditionalFormatting\"` 15件全通過（Failed 0）
- 2026-03-26 記録: `reports/issue45-conditional-formatting-formularef-target-2026-03-26.md` を作成
- 2026-03-25 PR#41 inline指摘対応: `conditionalFormatting@at="A1"` 単一セル指定をレンダラーで解決可能に修正
- 2026-03-25 テスト追加: `RendererTests.Render_ConditionalFormatting_SingleCellTarget_IsRendered`
- 2026-03-25 検証: `ExcelReportLib.Tests` 141件全通過（Failed 0）
- 2026-03-25 記録: `reports/pr41-inline-single-cell-target-fix-2026-03-25.md` を作成
- 2026-03-25 PR#41最新レビュー追従: 2色colorScaleの子要素順序（cfvo先行）を回帰テストで明示保証
- 2026-03-25 テスト追加: `RendererTests.Render_ConditionalFormatting_TwoColorScale_ChildOrder_IsCfvoThenColor`
- 2026-03-25 検証: `ExcelReportLib.Tests` 140件全通過（Failed 0）
- 2026-03-25 記録: `reports/pr41-latest-review-followup-2026-03-25.md` を作成
- 2026-03-25 環境対応: `dotnet-install.sh` で .NET SDK 8.0.419 を `/workspace/.dotnet` へ導入
- 2026-03-25 検証: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj` 実行（Passed 139, Failed 0）
- 2026-03-25 記録: `reports/test-run-dotnet-sdk-8.0.419-2026-03-25.md` を作成
- 2026-03-25 PR追従: conditionalFormatting の boolean(1/0)受理と local formulaRef 解決を修正
- 2026-03-25 テスト追加: `SheetAstTests.Parse_Sheet_ConditionalFormatting_BooleanLiterals_ParsesNumericBooleans` / `WorksheetStateTests.Build_ConditionalFormatting_FormulaRef_LocalScope_ResolvedFromTargetScope`
- 2026-03-25 記録: `reports/pr-followup-conditional-formatting-local-scope-and-bool-2026-03-25.md` を作成
- 2026-03-25 運用更新: ユーザー提示の最新版 `AGENTS.md`（Skills節含む）を同期
- 2026-03-25 記録: `reports/agents-instructions-sync-2026-03-25.md` を作成
- 2026-03-25 PR#41レビュー対応: colorScale の `cfvo`/`color` 子要素順序を `cfvo... -> color...` に修正
- 2026-03-25 テスト追加: `RendererTests` に colorScale 子要素順序アサーションを追加
- 2026-03-25 検証: `ExcelReportLib.Tests` 137件全通過（Failed 0）
- 2026-03-25 記録: `reports/pr41-review-cfvo-order-fix-2026-03-25.md` を作成
- 2026-03-25 レビュー追従: expression+formulaRef 条件付き書式の OpenXML スキーマ妥当性E2Eテストを追加
- 2026-03-25 テスト追加: `ReportGeneratorTests.Generate_ConditionalFormatting_ExpressionWithFormulaRef_OpenXmlSchemaValid`
- 2026-03-25 検証: `ExcelReportLib.Tests` 137件全通過（Failed 0）
- 2026-03-25 記録: `reports/issue34-review-followup-2026-03-25.md` を作成
- 2026-03-25 issue#34追加対応: expression条件付き書式に `formulaRef` 指定を追加（`formula` 未指定時は `NOT(ISBLANK(ref))` 自動生成）
- 2026-03-25 E2E追加: `ReportGeneratorTests` に 2カラー/3カラー/expression+formulaRef の3ケースを追加
- 2026-03-25 検証: `ExcelReportLib.Tests` 136件全通過（Failed 0）
- 2026-03-25 記録: `reports/issue34-conditional-formatting-formularef-e2e-2026-03-25.md` を作成
- 2026-03-25 issue#34追加対応: expression条件付き書式で `cell` 相当の書式属性（font/numberFormat/border/fill）を指定可能に拡張
- 2026-03-25 レンダラー拡張: `conditionalFormatting@formula` から DifferentialFormat(dxf) を生成し `FormatId` に紐付け
- 2026-03-25 記録: `reports/issue34-conditional-formatting-style-settings-2026-03-25.md` を作成
- 2026-03-25 issue#34追加対応: `conditionalFormatting` で 3色colorScale（midColor）と expression式一致時の書式変更（formula+fillColor）を実装
- 2026-03-25 テスト拡張: `SheetAstTests` / `WorksheetStateTests` / `RendererTests` を追加更新し 133件全通過を確認
- 2026-03-25 設計更新: `Design/DslDefinition/DslDefinition_DetailDesign_v1.md` に 3色・expression 対応範囲を反映
- 2026-03-25 記録: `reports/issue34-conditional-formatting-extensions-2026-03-25.md` を作成
- 2026-03-25 issue#34追記対応: 条件付き書式の対応範囲（2色colorScaleのみ）を設計書へ明記
- 2026-03-25 設計更新: `Design/DslDefinition/DslDefinition_DetailDesign_v1.md` に `7.5 conditionalFormatting` 節を追加
- 2026-03-25 設計更新: `Design/BasicDesign_v1.md` のDSL要素一覧へ `conditionalFormatting` を追加
- 2026-03-25 記録: `reports/issue34-design-doc-update-2026-03-25.md` を作成
- 2026-03-25 issue#34対応: `sheetOptions/conditionalFormatting`（2色colorScale）を実装し、レンダラー出力まで対応
- 2026-03-25 テスト追加: `SheetAstTests` / `WorksheetStateTests` / `RendererTests` に条件付き書式ケースを追加
- 2026-03-25 検証: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj` 132件全通過（Failed 0）
- 2026-03-25 記録: `reports/issue34-conditional-formatting-2026-03-25.md` を作成
- 2026-03-25 PR#40再対応: `LayoutEngine` の scopePath 採番を再修正し、grid兄弟セルが同一スコープを共有するよう反映
- 2026-03-25 テスト追加: `LayoutEngineTests.Expand_RepeatGridSiblings_ShareSameScopePath` を追加
- 2026-03-25 記録: `reports/pr40-scopepath-sibling-fix-2026-03-25.md` を更新
- 2026-03-25 環境対応: .NET SDK 8.0.419 を導入して `dotnet test` 実行環境を整備
- 2026-03-25 不具合修正: `RendererTests` の `LayoutCell` ヘルパーを新コンストラクタ引数（`formulaRefScope`/`scopePath`）に追随
- 2026-03-25 検証: `ExcelReportLib.Tests` 129件全通過（Failed 0）
- 2026-03-25 記録: `reports/pr39-dotnet-sdk-test-run-2026-03-25.md` を作成
- 2026-03-25 PR#39指摘対応: `formulaRefScope` を XSD で `local|global` の列挙型に制約
- 2026-03-25 防御実装: `CellAst` で不正 `formulaRefScope` を Warning 記録 + `global` 正規化
- 2026-03-25 テスト追加: `LayoutNodeTests.Parse_Cell_InvalidFormulaRefScope_FallsBackToGlobalWithWarning`
- 2026-03-25 記録: `reports/pr39-inline-comments-fix-2026-03-25.md` を作成
- 2026-03-24 CI修正: PR #38 の `xunit-tests` 失敗原因（`LastIndexOf('/', StringComparison.Ordinal)` の誤用）を修正
- 2026-03-24 記録: `reports/pr38-ci-fix-worksheetstate-lastindexof-2026-03-24.md` を作成
- 2026-03-24 issue#35対応: `cell@formulaRefScope`（local/global）を追加し、formulaRef の解決スコープを制御可能に拡張
- 2026-03-24 実装拡張: `LayoutEngine` がセルに `scopePath` を付与、`WorksheetStateBuilder` が最寄りスコープ優先で `#{...}` を解決
- 2026-03-24 テスト追加: `WorksheetStateTests` に local scope + global fallback の検証ケースを追加
- 2026-03-24 記録: `reports/issue35-formula-ref-scope-2026-03-24.md` を作成
- 2026-03-24 機能追加: `cell` の `value` を属性/子要素(`<value>`)の両記法に対応
- 2026-03-24 互換制御: `cell` の `value` が属性と子要素で競合した場合はWarningを記録し属性値を優先
- 2026-03-24 テスト追加: `LayoutNodeTests` 2件 + `DslParserTests` 1件で `cell/<value>` 対応を検証
- 2026-03-24 記録: `reports/cell-value-element-support-2026-03-24.md` を作成
- 2026-03-24 不具合修正: repeat内の括弧付き式（@((p...))）で var が未解決になる ExpressionSyntaxError を解消
- 2026-03-24 実装改善: var書き換えを先頭一致依存からRoslyn構文木ベースの実参照置換へ一般化
- 2026-03-24 テスト追加: LayoutEngineTests に括弧付き式ケースと識別子参照ケース（p == null）を追加
- 2026-03-24 記録: reports/rewrite-repeat-var-robust-2026-03-24.md を作成
- 2026-03-24 不具合修正: 入れ子repeatの条件式で var を複数参照した際の ExpressionSyntaxError (m 未解決) を解消
- 2026-03-24 テスト追加: LayoutEngineTests.Expand_NestedRepeat_ConditionalExpressionUsingVarMultipleTimes_DoesNotEmitExpressionSyntaxError を追加（修正前Fail/修正後Pass）
- 2026-03-24 記録: `reports/repeat-var-conditional-expression-fix-2026-03-24.md` を作成
- 2026-03-24 ドキュメント改善: ルートREADMEのbuildステータスバッジを実ワークフロー表示へ修正
- 2026-03-24 運用統一: NuGet同梱READMEをリポジトリREADMEへ一本化（専用README削除）
- 2026-03-24 記録: `reports/readme-badge-and-package-readme-sync-2026-03-24.md` を作成
- 2026-03-24 CI改善: master push時のNuGet prerelease suffixを `-pre` 固定へ変更（`-pre.<run_number>` 廃止）
- 2026-03-24 CI改善: master push時に GitHub pre-release も自動作成する処理を追加
- 2026-03-24 記録更新: `reports/master-push-prerelease-auto-version-2026-03-24.md` をNuGet/GitHub両対応内容へ更新
- 2026-03-24 機能追加: `sheet` / `repeat` の `from`・`var` で子要素指定をサポート（属性形式も継続サポート）
- 2026-03-24 互換制御: 属性と子要素が同時指定された場合はIssue(Warning)を記録し、属性値を優先
- 2026-03-24 設計更新: `Design/DslDefinition/DslDefinition_DetailDesign_v1.md` と `Design/DslParser/DslParser_DetailDesign_v1.md` に from/var の属性・子要素併用仕様を反映
- 2026-03-24 記録: `reports/from-var-element-support-2026-03-24.md` を作成
- 2026-03-24 記録: `reports/from-var-element-design-doc-sync-2026-03-24.md` を作成
- 2026-03-24 CI更新: master pushをトリガーにNuGet prereleaseを自動publishするworkflowへ拡張
- 2026-03-24 バージョン規約: 最新安定タグ基準でpatch(3桁目)を自動増分し、`-pre.<run_number>`を付与
- 2026-03-24 記録: `reports/master-push-prerelease-auto-version-2026-03-24.md` を作成
- 2026-03-24 CI対応: master向けPRでxUnitテストを実行するGitHub Actions (`.github/workflows/pr-xunit-tests.yml`) を追加
- 2026-03-24 記録: `reports/pr-xunit-workflow-2026-03-24.md` を作成
- 2026-03-24 調査対応: NuGetパッケージのREADME未同梱警告を調査し、`reports/nuget-package-readme-fix-2026-03-24.md` を作成
- 2026-03-24 実装対応: `ExcelReportLib.csproj` に `PackageReadmeFile` と README同梱設定を追加し、`ExcelReportLib/README.md` を新規作成
- 2026-03-24 不具合調査: csx上のpublic型（`Submission#...`）で `repeat from` 評価が失敗する問題を調査し、`reports/csx-expression-hash-type-investigation-2026-03-24.md` を作成
- 2026-03-24 修正対応: `ExpressionEngine` に不正型名検出 + dynamicフォールバックを追加、回帰テストを追加
- 2026-03-19 調査対応: `sheet repeat` 未対応範囲を調査し、`reports/sheet-repeat-investigation-2026-03-19.md` を作成
- 2026-03-19 設計対応: `Design/DslDefinition/DslDefinition_DetailDesign_v1.md` にsheet repeat仕様を統合更新
- 2026-03-19 テスト先行: `ValidateDsl` / `LayoutEngine` / `ReportGenerator` に sheet repeat の先行テストを追加（Red確認）
- 2026-03-19 実装対応: `SheetAst` / `DslParser` / `LayoutEngine` / `DslDefinition_v1.xsd` を更新し sheet repeat を実装
- 2026-03-19 検証: `ExcelReportLib.Tests` 105件全通過

- Completed: 23 / 23
- In Progress: 0 / 23
- Not Started: 0 / 23
- Completion Rate: 100%

## Task List

| Task ID | Title | Status | Assignee | Dependencies | Phase |
|---|---|---|---|---|---|
| 1 | TestDsl側のXSD/サンプルXMLをDesign/側の新記法に統一 | Done | Codex + PM | None | 1 |
| 2 | DslParser実装の不備修正（属性未取得・バグ修正） | Done | Codex + PM | 1 | 1-2 |
| 3 | DslParser単体テストプロジェクト新設 | Done | Codex + PM | 2 | 2 |
| 4 | ValidateDsl実装とXSD検証有効化 | Done | Codex + PM | 3 | 2 |
| 5 | ExpressionEngine実装 | Done | Codex + PM | 4 | 3 |
| 6 | Styles resolver + StylePlan実装 | Done | Codex + PM | 5 | 3 |
| 7 | LayoutEngine実装 | Done | Codex + PM | 6 | 4 |
| 8 | WorksheetState実装 (TDD) | Done | Codex + PM | 7 | 5 |
| 9 | Renderer実装 (TDD) | Done | Codex + PM | 8 | 6 |
| 10 | Logger実装 (TDD) | Done | Codex + PM | 9 | 7 |
| 11 | ReportGenerator実装 (TDD) | Done | Codex + PM | 10 | 7 |
| 12 | Fix Border要素順序 (CT_Border schema準拠) | Done | Codex + PM | 9 | 8 |
| 13 | Fix 複数BorderInfo統合 (StyleKey.FromCell) | Done | Codex + PM | 12 | 8 |
| 14 | Grid border展開 (mode="outer"/"all") | Done | Codex + PM | 13 | 8 |
| 15 | FullTemplate E2Eテスト + borderテスト追加 | Done | Codex + PM | 12 | 8 |
| 16 | ReportGeneratorにファイルパスベース実行追加 | Done | Codex + PM | 15 | 9 |
| 17 | LayoutEngine外部component展開 + 重複style import対応 | Done | Codex + PM | 16 | 9 |
| 18 | sheetOptions at="名前"→実座標マッピング実装 | Done | Codex + PM | 17 | 9 |
| 19 | formulaRef / #{...}プレースホルダ置換実装 | Done | Codex + PM | 17 | 9 |
| 20 | FullTemplate E2Eテスト（実xlsx生成検証） | Done | Codex + PM | 18, 19, 21 | 9 |
| 21 | sheet/gridのrows/cols省略→自動計算 + Design XML修正 | Done | Codex + PM | 17 | 9 |
| 22 | sheet repeat 対応の調査レポート + 設計書 + 先行テスト作成 | Done | Codex + PM | 21 | 10 |
| 23 | sheet repeat 実装 (DSL/AST/ValidateDsl/LayoutEngine/Renderer互換確認) | Done | Codex + PM | 22 | 10 |


## Additional Work

- 2026-04-13 issue #58 実装: `ExcelTemplateValidator` を追加し、`MergedCellBoundaryViolation` / `UnsupportedExcelTemplateFeature` / malformed trigger の診断を集約
- 2026-04-13 issue #58 実装: `ExcelTemplateSheet.HasConditionalFormatting` と extractor の conditional formatting 検出を追加
- 2026-04-13 issue #58 実装修正: `UseTriggerParser` の comma tokenization を top-level split へ修正し、`from:` 式内カンマの回帰を防止
- 2026-04-13 issue #58 テスト: validator 4件 + trigger parser 1件 + extractor 1件を追加し、全体233件通過を確認
- 2026-04-13 issue #58 記録: `reports/issue58-validator-and-trigger-hardening-2026-04-13.md` と `reports/issue58-validator-review-2026-04-13.md` を追加
- 2026-04-13 issue #58 実装: `UseTriggerParser` / `ExcelTemplateUseTrigger` / `ExcelTemplateUseTriggerParseResult` を追加
- 2026-04-13 issue #58 実装: `{{use:Header}}` と `{{use:ItemRow, from:@items, var:item}}` の最小文法を解析し、repeat direction を `down` で正規化
- 2026-04-13 issue #58 テスト: `ExcelTemplateUseTriggerParserTests` を追加し、通常文字列 / simple use / repeat use / from-var 不整合を固定
- 2026-04-13 issue #58 review: `gpt-5.4` / `high` review を再試行したが、network 制限で `codex review` が中断したため結果を report に記録
- 2026-04-13 issue #58 記録: `reports/issue58-use-trigger-parser-2026-04-13.md` / `reports/issue58-use-trigger-parser-review-2026-04-13.md` を追加
- 2026-04-13 issue #58 実装: `ExcelTemplateComponentRangeResolver` を追加し、`__component_range_<Name>` の明示範囲と candidate bbox 自動判定を実装
- 2026-04-13 issue #58 実装: `IssueKind.InvalidComponentRange` / `IssueKind.EmptyComponentRange` を追加
- 2026-04-13 issue #58 テスト: `ExcelTemplateComponentRangeResolverTests` を追加し、defined name優先 / bbox自動判定 / 空範囲Error / 別シート参照Error を固定
- 2026-04-13 issue #58 review: `gpt-5.4` / `high` review を再試行したが、network 制限で `codex review` が中断したため結果を report に記録
- 2026-04-13 issue #58 記録: `reports/issue58-component-range-resolver-2026-04-13.md` / `reports/issue58-component-range-resolver-review-2026-04-13.md` を追加
- 2026-04-12 issue #58 実装: `cell@formula` / `use@styleOverflow` を XSD / AST / `ValidateDsl` / `LayoutEngine` へ追加
- 2026-04-12 issue #58 実装: `styleOverflow=edge` を `LayoutEngine` post-expand で実装し、anchor 矩形 seed 書式の right/down/corner trailing edge copy に対応
- 2026-04-12 issue #58 実装: `IssueKind.TemplateRangeOverflow` を追加し、ExcelTemplate 向け anchor overflow を Warning として記録
- 2026-04-12 issue #58 テスト: parser/validation/runtime テストを追加し、`ExcelReportLib.Tests` 全体214件通過を確認
- 2026-04-13 issue #58 テスト補強: `styleOverflow=edge` の down/corner ケースを `LayoutEngineTests` へ追加し、関連72件・全体216件通過を確認
- 2026-04-12 issue #58 記録: `reports/issue58-dsl-contract-extension-2026-04-12.md` を作成
- 2026-04-13 issue #58 review記録: `reports/issue58-dsl-contract-extension-review-2026-04-13.md` を作成
- 2026-04-13 issue #58 実装継続: `ExcelTemplateExtractor` と `ExcelTemplateWorkbook/Sheet/Cell/Style/ComponentRange` を追加し、xlsx から sheet/cell/formula/defined name/merged cell を抽出可能にした
- 2026-04-13 issue #58 テスト追加: `ExcelTemplateExtractorTests` を追加し、対象2件 + 全体218件通過を確認
- 2026-04-13 issue #58 記録: `reports/issue58-excel-template-extractor-2026-04-13.md` を作成
- 2026-04-05 issue #16: `sheet repeat` で増えるシート名を式で参照可能にするため、`cell@value` 式評価後の数式自動判定を実装
- 2026-04-05 issue #16: 設計書 `Design/SheetReference/SheetReference_DetailDesign.md` を追加
- 2026-04-05 issue #16 follow-up: `sheet repeat` の完全例（データモデル/DSL全文/展開結果）を設計書へ追記
- 2026-04-05 issue #16: 実施記録 `reports/issue16-cross-sheet-reference-design-and-implementation-2026-04-05.md` を追加
- 2026-04-05 issue #16 follow-up: 例示改善の記録 `reports/issue16-sheet-repeat-example-clarification-2026-04-05.md` を追加
- 2026-04-05 issue #16 follow-up: `xl` 式ヘルパー導入の記録 `reports/issue16-xl-formula-helper-2026-04-05.md` を追加
- 2026-04-05 CI warning対応: `.github/workflows/pr-xunit-tests.yml` / `publish-nuget.yml` に `FORCE_JAVASCRIPT_ACTIONS_TO_NODE24` を追加
- 2026-04-05 TestDsl整理: 旧 `ExcelReportLibTest/TestDsl` を削除し、fixture を `ExcelReportLib.Tests/TestDsl` へ移動
- 2026-04-05 回帰検証: `ExcelReportLib.Tests` 全体198件通過を確認
- 2026-04-05 PR #52: README刷新+QuickStart改善を `master` 向けに提出し、`Closes #48` で issue連携
- 2026-04-05 README QuickStart改善: 英日 README の QuickStart DSL を component定義型へ変更（`ItemHeader` / `ItemRow` + `repeat` + `use`）
- 2026-04-05 README刷新: `README.md` / `README.ja.md` を Chart・Async対応の内容に全面更新（DSL v2、chart DSL例、Async進捗ポーリング例）
- 2026-04-05 README方針: ユーザー指摘を反映し、ClosedXML との対比説明は記載しない方針で統一
- 2026-04-05 PR #51: Codexレビュー2件（`TryGetResult` 完了競合 / `Cancel` dispose競合）を実装修正
- 2026-04-05 PR #51: 実施記録 `reports/pr51-codex-review-fixes-2026-04-05.md` を追加
- 2026-04-05 issue #43 follow-up: `AsyncReportJobStatus` に `ElapsedMilliseconds` / `CurrentPhaseElapsedMilliseconds` / `PhaseElapsedMilliseconds` を追加し、遅延箇所可視化を可能化
- 2026-04-05 issue #43 follow-up: `RenderingCompletedUnits` / `RenderingTotalUnits` を追加し、描画予定数ベースの細粒度進捗を取得可能化
- 2026-04-05 issue #43 follow-up: `RenderOptions.ProgressReporter` を追加し、レンダラー進捗を `AsyncReportGenerator` へ連携
- 2026-04-05 issue #43 follow-up: `AsyncReportGeneratorTests` を拡張し、slow rendererのフェーズ時間と途中ユニット進捗を検証
- 2026-04-05 issue #43 follow-up: 実施記録 `reports/issue43-progress-timing-followup-2026-04-05.md` を追加
- 2026-04-05 issue #37: グラフ作成機能（chart）を実装完了（DSL/AST/XSD/Layout/State/Renderer）
- 2026-04-05 issue #37: 設計レビュー -> 実装方針策定 -> SubAgentレビュー -> 実装の順で実施し、レビュー指摘を反映
- 2026-04-05 issue #37: Chart設計書 `Design/Chart/Chart_DetailDesign.md` を追跡内容へ追加
- 2026-04-05 issue #37: `ExcelReportLib.Tests` 全体回帰を実施し `Passed 185, Failed 0` を確認
- 2026-04-05 issue #37: 実施記録 `reports/issue37-chart-design-and-plan-review-2026-04-05.md` を追加
- 2026-04-05 issue #37 PR#49 follow-up: Codexレビュー2件（fallback色のシート跨ぎ一貫性 / chart座標Excel上限）を修正し、回帰テスト2件を追加
- 2026-04-05 issue #37 PR#49 follow-up: 調査記録 `reports/pr49-codex-review-followup-2026-04-05.md` を追加
- 2026-04-05 設計改善: `DslDefinition_DetailDesign.md` に属性単位の逆引き章（`area`/`formulaRef`/`at` など）を追加

- 2026-03-26 issue #45: named target属性の完全破壊変更（`area` 統一）を実装完了（`repeat@area`/`use@area`/`grid@area`）
- 2026-03-26 issue #45: `INamedAreaTarget.AreaName` による共通解決へ統一し、legacy属性（`name`/`instance`）拒否をテストで担保
- 2026-03-26 検証: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj --no-restore` 実行結果 `Passed 161, Failed 0`
- 2026-03-26 issue #45: DSL namespace/schema を v2 へ完全移行（`urn:excelreport:v2` / `DslDefinition_v2.xsd` / `*_v2.xml`）
- 2026-03-26 issue #45: parser/import に v2 namespace 強制チェックを追加し、v1互換を明示的に拒否
- 2026-03-26 issue #45(P1): top-level sibling ごとに scopePath を分離し、local formulaRef の sibling 混在を防止
- 2026-03-26 検証: 追加テスト3件 + 影響範囲回帰 + 全体回帰を実行し `Passed 165, Failed 0` を確認

- 2026-03-25 #35 E2E追加: `ReportGeneratorTests` に repeat + `formulaRefScope="local"` の実xlsx生成テストを追加
- 2026-03-25 検証: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj` で追加E2E含む全件通過
- 2026-03-25 記録: `reports/issue35-e2e-repeat-local-scope-2026-03-25.md` を作成

- 2026-03-24 CI追加: `pull_request -> master` トリガーで `ExcelReportLib.Tests` を実行するworkflowを新規追加
- 2026-03-24 記録: `reports/pr-xunit-workflow-2026-03-24.md` を作成

- 2026-03-24 NuGet README対応: package readme metadata/content を追加し、release起点publishで警告が出ない状態へ修正
- 2026-03-24 記録: `reports/nuget-package-readme-fix-2026-03-24.md` を作成

- 2026-03-24 不具合修正: csx public型名（`#` を含む）での式評価失敗を修正（型名構文検証 + dynamicフォールバック）
- 2026-03-24 検証: `ExpressionEngineTests`（12件）全通過
- 2026-03-24 記録: `reports/csx-expression-hash-type-investigation-2026-03-24.md` を作成

- 2026-03-19 設計更新: `Design/ExpressionEngine/ExpressionEngine.md` を Roslyn実装前提に改訂
- 2026-03-19 レビュー: `reports/roslyn-expression-design-review-2026-03-19.md` を作成
- 2026-03-19 実装: `ExpressionEngine` を Roslyn (`Microsoft.CodeAnalysis.CSharp.Scripting`) ベースへ移行
- 2026-03-19 レビュー: `reports/roslyn-expression-implementation-review-2026-03-19.md` を作成
- 2026-03-19 検証: `ExcelReportLib.Tests` 110件全通過
- 2026-03-19 運用: `.gitignore` に `/.nuget` を追加し NuGet フォルダを非追跡化
- 2026-03-19 追加要件対応: テンプレート内LINQ式のE2Eテストを追加（`repeat@from` + `cell@value`）
- 2026-03-19 実装改善: `ExpressionEngine` を `root/data` 強型付けコンパイル対応（公開型）へ拡張
- 2026-03-19 設計反映: `Design/ExpressionEngine/ExpressionEngine.md` を実装内容に同期更新
- 2026-03-19 検証: `ExcelReportLib.Tests` 111件全通過
- 2026-03-19 記録: `reports/linq-template-e2e-roslyn-note-2026-03-19.md` を作成
- 2026-03-19 レビュー: `reports/linq-template-e2e-implementation-review-2026-03-19.md` を作成
- 2026-03-19 CI/CD: GitHub Releaseのpre-release/release種別に連動してNuGet版種を同期するよう `publish-nuget.yml` を更新

- 2026-03-19 ドキュメント運用: READMEからNuGet公開手順を削除し、`reports/nuget-publish-process-2026-03-19.md` に移管

- 2026-04-12 issue #58 設計補足: `Invoice` の `use` セル書式は必須ではない旨を `ExcelTemplate_DetailDesign.md` 10.8.3 注記に明記
- 2026-04-12 記録: `reports/issue58-invoice-use-style-optional-note-2026-04-12.md` を作成
- 2026-04-12 issue #58 設計更新: SVG例を `3x3挿入先 + 中央use` / `3x4子component` に差し替え、書式overflow比較SVGを追加
- 2026-04-12 issue #58 設計更新: `styleOverflow`（`none`/`edge`、既定`none`）を追加し、`A1:C1` / `A1:B1` の拡張挙動を明確化
- 2026-04-12 記録: `reports/issue58-style-overflow-policy-2026-04-12.md` を作成
- 2026-04-12 issue #58 修正: 10.10.1 に挿入元（C#展開後 GroupBlock インスタンス）SVGを復元し、既存出力図を 10.10.2 へ再配置
- 2026-04-12 issue #58 修正: `ChildBlock/ヘッダー/なにかの値` の簡略例を廃止し、`GroupBlock/ItemRow` の正式フォーマットへ差し戻し
- 2026-04-12 記録: `reports/issue58-svg-format-restoration-2026-04-12.md` を作成
- 2026-04-12 issue #58 視認性改善: 展開後図を 10.8 節へ集約（10.8.8/10.8.9）し、10.10.1 は参照節へ整理
- 2026-04-12 issue #58 修正: 10.8.3 の破線境界を除去し、挿入先3x3図に `{{use:Header}}` を追加して出力イメージとの差異を縮小
- 2026-04-12 記録: `reports/issue58-section-layout-and-target-svg-fix-2026-04-12.md` を作成
- 2026-04-12 issue #58 方針調整: 10.8.10 は状態遷移図を持たず、状態整理テーブルのみで記載する方針へ変更
- 2026-04-12 記録: `reports/issue58-state-table-only-adjustment-2026-04-12.md` を作成
- 2026-04-12 issue #58 修正: 10.8.9 の出力SVGを更新し、`A1:F1` Header拡張 + `A3:E8` 子枠拡張が見える状態整理ケースへ差し替え
- 2026-04-12 issue #58 修正: 10.8.9/10.10補足を「先頭GroupBlock抜粋」注記へ更新し、図と説明の整合を修正
- 2026-04-12 記録: `reports/issue58-output-svg-refresh-2026-04-12.md` を作成
- 2026-04-12 issue #58 再修正: 10.8.9/10.8.10 の repeat 解釈を見直し、2件の `GroupBlock` を `B4:D7` と `B8:D9` へ連続配置、親フレームを `A3:E10` へ拡張する図と説明へ更新
- 2026-04-12 記録: `reports/issue58-repeat-frame-aggregation-2026-04-12.md` を作成
- 2026-04-12 issue #58 review: sub-agent（`gpt-5.3-codex` / `high`）で 10.8/10.9/10.10 を設計レビューし、`repeat` 時の `H` 定義、`GroupBlock` 有効幅、`styleOverflow=edge` の行方向、連続インスタンス境界罫線の未定義を指摘事項として整理
- 2026-04-12 記録: `reports/issue58-subagent-design-review-2026-04-12.md` を作成
- 2026-04-12 issue #58 設計修正: sub-agent 指摘を受け、`GroupBlock` 定義範囲を `A1:C3` に統一し、`repeat` 時の `H/W` 定義、`styleOverflow=edge` の上下左右、連続 instance 境界の trailing edge 優先ルールを設計へ追記
- 2026-04-12 記録: `reports/issue58-design-fixes-after-subagent-review-2026-04-12.md` を作成
- 2026-04-12 issue #58 re-review: sub-agent（`gpt-5.3-codex` / `high`）で更新後設計を再レビューし、High/Critical なし、残留は `styleOverflow=edge` の4方向検証不足と 10.9.4 テーブルの右方向偏りのみと確認
- 2026-04-12 記録: `reports/issue58-subagent-rereview-2026-04-12.md` を作成
- 2026-04-12 issue #58 follow-up: 再レビューの Low 指摘に対応し、10.9.4 を 右/左/下/上/角 の期待結果表へ拡張、11.5 に left/top/corner copy の検証ケースを追加
- 2026-04-12 記録: `reports/issue58-low-findings-followup-2026-04-12.md` を作成
- 2026-04-12 issue #58 review: sub-agent（`gpt-5.4` / `high`）で `f64deb4` をレビューし、`styleOverflow=edge` は現行モデル上 right/down trailing edge 限定に揃えるべきこと、overflow比較SVGの文脈分離が必要なことを指摘
- 2026-04-12 issue #58 修正: `styleOverflow=edge` を right/down/right-down corner へ限定し、10.9.4/11.5 と overflow比較SVGを整合させた
- 2026-04-12 記録: `reports/issue58-gpt54-review-followup-2026-04-12.md` を作成
- 2026-04-12 issue #58 方針確定: 数式セルは原則 `cell@formula` へ変換し、C# 側で Excel 関数計算をしない方針を設計へ反映
- 2026-04-12 記録: `reports/issue58-formula-normalization-decision-2026-04-12.md` を作成
- 2026-04-12 issue #58 合意反映: merged cell は矩形内完結のみ、条件付き書式は初版対象外、性能閾値は当面不問として 12章を更新
- 2026-04-12 記録: `reports/issue58-pre-implementation-answers-2026-04-12.md` を作成
- 2026-04-12 issue #58 合意反映: 大規模テンプレートの性能閾値は当面不問とし、12.6 の未解決質問をクローズ
- 2026-04-12 記録: `reports/issue58-performance-threshold-closed-2026-04-12.md` を作成
- 2026-04-12 issue #58 実装方針策定: 既存 `ReportGenerator` 後段を再利用し、前段に `ExcelTemplate` 変換層を追加する実装順序・API方針・テスト戦略を 13章と実装方針レポートへ反映
- 2026-04-12 記録: `reports/issue58-implementation-approach-2026-04-12.md` を作成
- 2026-04-12 issue #58 review: sub-agent（`gpt-5.4` / `high`）で実装方針レビューを実施し、runtime schema 対象不足、`repeat@direction` 契約不一致、`styleOverflow=edge` 実装位置未固定、conversion API の診断不足を指摘として整理
- 2026-04-12 issue #58 実装方針修正: runtime schema の更新対象、`direction=\"down\"` 明示、`LayoutEngine` post-expand での `styleOverflow=edge` 実装、conversion result + `Issues`、`ValidateDsl` 補完検証、legacy formula 回帰テストを方針へ反映
- 2026-04-12 記録: `reports/issue58-implementation-approach-review-2026-04-12.md` を作成
- 2026-04-12 引き継ぎ: 新しいチャットで issue #58 実装を再開できるよう、背景・決定事項・未解決事項・次アクションを整理した handover 文書を作成
- 2026-04-12 記録: `reports/chat-handover-for-new-thread-20260412_153728.md` を作成

## Status Definitions

- Done: 完了
- In Progress: 実施中
- Not Started: 未着手
