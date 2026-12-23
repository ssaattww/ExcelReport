# Phases Status

Last Updated: 2026-12-23

## Overall Progress
- 2026-12-23: issue #60 は実装・ローカル検証段階。通常レビュー必須0。公式CIと正式独立レビューは別工程。[実装・試験記録](../reports/issue60-diagnostic-culture.md)。 [通常レビュー](../reports/issue60-normal-review.md)。
- 2026-12-23 issue #36: 独立指摘3件の修正に対する通常差分確認GO（必須0件、N36-01解消維持）。全299件の分割結果を照合。公式CIと正式独立解消確認は未実施。 [通常レビュー](../reports/issue36-normal-review.md)

- 2026-12-23 issue #36: Draft #66 の独立レビューで指摘された系列終点・条件付き書式の親スコープ・チャート試験の3点を修正。修正後の独立再レビューは未実施。 [実装報告](../reports/issue36-formula-ref-rectangle-implementation-2026-12-23.md)

- 2026-12-23 issue #36: 通常再レビューで N36-01 の解消、必須指摘0件を確認。製品とテスト用 XSD の同期漏れは3ケースの回帰テストで検出できるようにしたため、別の汎用スキル変更は追加しない。公式PR CI・正式独立レビューはこれから。 [通常レビュー](../reports/issue36-normal-review.md)

- 2026-12-23: #36 は矩形の仕様・実装・ローカル検証を完了。疎な範囲の互換性と移行方法を記録し、通常レビュー指摘の XSD 同期も確認。独立レビュー前。 [実装報告](../reports/issue36-formula-ref-rectangle-implementation-2026-12-23.md)
- 2026-04-16: issue #61 ExcelTemplateのsheet repeat定義対応を完了。`__sheet_meta/__workbook_meta` shape 抽出、Workbook階層XMLパース/検証、`sheet@from/var` 出力、converter/E2E検証を実装し、sub-agent review（`gpt-5.3-codex` / high）round2で `No findings` を確認（`reports/issue61-review-round1.md`, `reports/issue61-review-round2.md`）
- 2026-04-16: issue #61 ExcelTemplateのsheet repeat定義対応の実装準備として、必要作業を 3 フェーズ（抽出/検証、契約/出力、統合検証）へ再分解し `tasks-status` と同期
- 2026-04-16: issue #61 ExcelTemplateのsheet repeat定義対応の設計をユーザー指摘に追従し、`__sheet_meta` で参照する shape 名を `__workbook_meta` に固定。Workbook階層XMLを1 shapeへ集約する運用に修正
- 2026-04-16: issue #61 ExcelTemplateのsheet repeat定義対応の設計をユーザー指摘に追従し、shape 記法を Workbook階層XML（`<workbook><sheets><sheet ... /></sheets></workbook>`）へ修正。将来の外部コンポーネントロード/workbook repeat 拡張点を追記
- 2026-04-16: issue #61 ExcelTemplateのsheet repeat定義対応の設計を実施し、セル/シェイプ/xmltemplate併用を比較した上で `__sheet_meta` + shape(Workbook階層XML) 採用案を `Design/ExcelTemplate/ExcelTemplate_DetailDesign.md` と `reports/issue61-exceltemplate-sheet-repeat-design-2026-04-16.md` に反映
- 2026-04-14: issue #58 の最終reviewとして `gpt-5.4` / `high` round 7 を実施し、findings なしを `reports/issue58-final-review-2026-04-14-round7.md` に記録
- 2026-04-14: issue #58 の最終検証として関連17件と全体259件の通過を確認
- 2026-04-14: issue #58 の収束確認として shorthand/local scope 正規化、複数 `GroupBlock` happy-path E2E、tasks/phases の残件0整合を確認
- 2026-04-14: issue #58 の converter review round 2 として、`EnableSchemaValidation=false` 時も `DslParser` の非schema検証を継続する修正を反映し、`reports/issue58-converter-review-2026-04-14-round2.md` に記録
- 2026-04-14: issue #58 の Phase 14 として `UseTriggerParser` の `styleOverflow` 対応、Excel shorthand expression の emitted DSL 正規化、nested/negative E2E を完了
- 2026-04-14: issue #58 の Phase 14 review を `gpt-5.4` / `high` で `timeout 15s codex exec review` により再試行したが、sandbox の network 制限で timeout したため `reports/issue58-dsl-compatibility-e2e-review-2026-04-14.md` に記録
- 2026-04-14: issue #58 の設計書を emitted DSL の expression 正規化と `styleOverflow` trigger 仕様へ同期
- 2026-04-14: issue #58 の Phase 14 検証として E2E 3件、関連86件、全体256件通過を確認
- 2026-04-14: issue #58 の Phase 14 着手前棚卸しで、`styleOverflow` trigger 未対応と Excel shorthand expression の DSL runtime 非互換を確認し、残taskへ追加
- 2026-04-14: issue #58 の Phase 13 として `ExcelTemplateReportGenerator` / `ExcelTemplateGenerateOptions` を追加し、ExcelTemplate facade から既存 `ReportGenerator` まで接続
- 2026-04-14: issue #58 の Phase 13 で non-fatal conversion issue の最終結果集約と fatal conversion issue の short-circuit を実装
- 2026-04-14: issue #58 の Phase 13 review を `gpt-5.4` / `high` で `timeout 15s codex exec review` により再試行したが、sandbox の network 制限で timeout したため `reports/issue58-excel-template-facade-review-2026-04-14.md` に記録
- 2026-04-14: issue #58 の Phase 13 検証として facade 3件、関連81件、全体251件通過を確認
- 2026-04-14: issue #58 の残phase/taskを `Design/ExcelTemplate/ExcelTemplate_DetailDesign.md` と再突合し、`Phase 12-14 / R58-07..R58-12` でゴールまでの手順が網羅されていることを確認
- 2026-04-14: issue #58 の Phase 12 として `ExcelTemplateConverter` / conversion result / options を追加し、conversion-only API を `Text + Issues` 契約へ統合
- 2026-04-14: issue #58 の Phase 12 review対応として、corrupt workbook の `FileFormatException` 漏れを fatal `LoadFile` issue 集約へ修正し、失敗系 integration test を追加
- 2026-04-14: issue #58 の Phase 12 review を `gpt-5.4` / `high` で `codex exec review` により再試行したが、sandbox の network 制限で中断したため `reports/issue58-conversion-api-review-2026-04-14.md` に記録
- 2026-04-14: issue #58 の Phase 12 検証として converter 4件、関連32件、全体248件通過を確認
- 2026-04-13: issue #58 の snapshot task として debug XML / DSL text の external fixture を追加し、serializer/emitter の canonical shape を固定
- 2026-04-13: issue #58 の snapshot を `gpt-5.4` / `high` sub-agent で review し、findings なしを確認
- 2026-04-13: issue #58 の snapshot 検証として snapshot 2件、関連28件、全体244件通過を確認
- 2026-04-13: issue #58 の `DslEmitter` を追加し、DSL 互換 XML を UTF-8 declaration 付き DSL text へ出力可能化
- 2026-04-13: issue #58 の emitted DSL text で `cell@formula` / explicit `styleOverflow` / `direction="down"` 保持を固定
- 2026-04-13: issue #58 の `DslEmitter` を `gpt-5.4` / `high` sub-agent で review し、findings なしを確認
- 2026-04-13: issue #58 の emitter 検証として emitter 2件、関連26件、全体242件通過を確認
- 2026-04-13: issue #58 の `XmlTemplateSerializer` を追加し、`workbook/component/grid/sheet/cell/use/repeat` の DSL 互換 XML 出力を実装
- 2026-04-13: issue #58 の serializer review で指摘された XSD validation 検証不足、未解決 component の DSL 化、serializer 分岐テスト不足を修正
- 2026-04-13: issue #58 の `XmlTemplateSerializer` を `gpt-5.4` / `high` sub-agent で再 review し、findings なしを確認
- 2026-04-13: issue #58 の serializer 検証として serializer 4件、関連24件、全体240件通過を確認
- 2026-04-13: issue #58 の出力契約第1段として `ExcelTemplateOutputContractBuilder` と normalized output model を追加し、component/sheet 分類・cell/use/repeat-use 正規化・issue 集約を固定
- 2026-04-13: issue #58 の output contract review で指摘された `styleOverflow` 未指定区別、未解決 component 文脈保持、style-only cell / malformed trigger テスト不足を修正
- 2026-04-13: issue #58 の output contract を `gpt-5.4` / `high` sub-agent で再 review し、findings なしを確認
- 2026-04-13: issue #58 の output contract 検証として output contract 3件、ExcelTemplate 系20件、全体236件通過を確認
- 2026-04-13: issue #58 の validator を追加し、merged range 境界違反・malformed use trigger・unsupported conditional formatting を Error として検出可能化
- 2026-04-13: issue #58 の `UseTriggerParser` を top-level comma tokenizer へ補強し、`from:` 式内カンマを含む repeat trigger の回帰を修正
- 2026-04-13: issue #58 の validator 実装記録と review 記録を `reports/issue58-validator-and-trigger-hardening-2026-04-13.md` / `reports/issue58-validator-review-2026-04-13.md` に保存
- 2026-04-13: issue #58 の validator/trigger/extractor 関連89件と全体233件通過を確認
- 2026-04-13: issue #58 の use trigger 解析第1段として `UseTriggerParser` を追加し、simple use / repeat use を構造化、repeat direction を `down` で固定
- 2026-04-13: issue #58 の use trigger parser を 5件の unit test と全体228件回帰で検証
- 2026-04-13: issue #58 の use trigger parser review は `gpt-5.4` / `high` で再試行したが、network 制限により中断したため report に記録
- 2026-04-13: issue #58 の component range 解決第1段として `ExcelTemplateComponentRangeResolver` を追加し、defined name 優先 + candidate bbox 自動判定を実装
- 2026-04-13: issue #58 の component range resolver を 5件の unit test と全体223件回帰で検証
- 2026-04-13: issue #58 の component range resolver review は `gpt-5.4` / `high` で再試行したが、network 制限により中断したため report に記録
- 2026-04-13: issue #58 の ExcelTemplate 中間モデル第1段として `ExcelTemplateExtractor` と workbook/sheet/cell/style/component range モデルを追加
- 2026-04-13: issue #58 の extractor を xlsx 読取テストで固定し、追加2件 + 全体218件通過を確認
- 2026-04-13: issue #58 の extractor 実装内容と review 試行結果を `reports/issue58-excel-template-extractor-2026-04-13.md` に記録
- 2026-04-13: issue #58 の `styleOverflow=edge` runtime 検証を down/corner ケースまで拡張し、関連72件・全体216件通過を確認
- 2026-04-13: issue #58 の review 試行結果と残留リスクを `reports/issue58-dsl-contract-extension-review-2026-04-13.md` に記録
- 2026-04-12: issue #58 実装開始として `cell@formula` / `use@styleOverflow` の DSL契約拡張、`ValidateDsl` 補完検証、`LayoutEngine` の `styleOverflow=edge` post-expand 補完、`TemplateRangeOverflow` Warning を実装
- 2026-04-12: issue #58 の実装第1段を全体回帰で検証し、`ExcelReportLib.Tests` 214件全通過を確認
- 2026-04-12: issue #58 設計へ「挿入先書式は任意」を明記し、3x3外枠+中央use の外枠追従拡張ルール（子範囲+余白）を追加
- 2026-04-12: issue #58 のサイズ不一致対応を列方向まで拡張し、`TemplateRangeOverflow` の `deltaRows/deltaCols` 記録を定義
- 2026-04-12: issue #58 挿入元/挿入先SVGへテンプレート定義罫線を反映し、出力結果SVGとの書式整合を改善
- 2026-04-12: issue #58 SVG表現を説明用強調から実運用見た目へ修正し、ExcelTemplate/出力Excelと同系統の見た目に統一
- 2026-04-12: issue #58 展開後SVGの書式スタイルを再検討し、罫線ルール準拠（親外枠/子明細bottom/競合辺）へ修正
- 2026-04-12: issue #58 設計へ C#サンプルデータ展開後セル値のSVG（`expanded-cell-values-from-csharp.svg`）を追加
- 2026-04-12: issue #58 設計でセル表示値SVGを挿入先/挿入元に分離し、書式説明はMarkdownテーブルへ移管
- 2026-04-12: issue #58 設計へ挿入データのC# class定義（`InvoiceData/GroupData/ItemData`）とサンプル入力を追加
- 2026-04-12: issue #58 設計へコンポーネント定義範囲（DefinedName明示指定 + 自動判定）と検証ルールを追加
- 2026-04-12: issue #58 設計にサイズ不一致（挿入元 > 挿入先想定範囲）時の展開/書式保持ルールを追加し、`TemplateRangeOverflow` Warning と結合セル境界Error条件を明記
- 2026-04-12: issue #58 の設計書名を「Excelテンプレート対応」に明確化し、ファイル名を `Design/ExcelTemplate/ExcelTemplate_DetailDesign.md` に更新
- 2026-04-11: issue #58 設計にセル座標一致の表現（A-D列マトリクス）とSVG可視化を追加
- 2026-04-07: issue #58 実装前リスクを詳細化し、高コストな後戻り項目の事前合意リストを追加
- 2026-04-07: issue #58 設計にセル値の具体例テーブルを追加し、変換イメージを明確化
- 2026-04-07: issue #58 設計へセル書式方針（border中心）を追加し、入れ子時の罫線競合解決ルールを明文化
- 2026-04-07: issue #58 設計へ入れ子component・sheet定義・use挿入の具体例を追加し、実装前レビュー精度を向上
- 2026-04-07: issue #58 設計を見直し、A/B/C比較の上でA案採用理由を明文化。対象範囲外にグラフ作成機能を追記
- 2026-04-07: issue #58 の本文を URL 直接参照で取得し、設計を要件反映版へ更新（承認待ち）
- 2026-04-07: issue #58 対応を開始し、要件未取得リスクを `reports/issue58-investigation-2026-04-07.md` に記録
- 2026-04-07: issue #58 の実装前ステップとして設計ドラフト `Design/ExcelTemplate/ExcelTemplate_DetailDesign.md` を作成し、ユーザー承認待ちへ遷移

## Issue #61 ExcelTemplateのsheet repeat定義対応 Remaining Phases

- 基準日: 2026-04-16
- 現在位置: 完了（Phase 15-18完了）
- 残見積り: 0 phases / 0 実装サイクル
- 注記: `#61` 単独表記を避け、項目名で「ExcelTemplateのsheet repeat定義対応」を明示する

| Phase | Status | Scope | Exit Criteria | Estimate |
|---|---|---|---|---|
| Phase 15: Issue #61 ExcelTemplateのsheet repeat定義 設計 | Done | 方式比較（セル/シェイプ/xmltemplate）と採用案確定 | 設計書・report・tasks/phasesへ反映済み | 0.5 cycle |
| Phase 16: Issue #61 Workbookメタ抽出と検証 | Done | `__sheet_meta/__workbook_meta` 抽出、Workbook階層XMLパース、必須検証 | 固定shape名・構造・属性不整合を issue 化しつつ sheet 定義を構造化できる | 1 cycle |
| Phase 17: Issue #61 変換契約と出力反映 | Done | output contract 拡張 + serializer/emitter 更新 | DSL 出力で `sheet@from/var` を安定生成し、既存出力との互換を維持できる | 0.5-1 cycle |
| Phase 18: Issue #61 統合検証とE2E固定 | Done | unit/integration/e2e テスト + 最終同期 | xlsx->dsl->final xlsx で複数シート生成を確認し、異常系も固定される | 0.5-1 cycle |

## Issue #58 Remaining Phases

- 基準日: 2026-04-14
- 現在位置: issue #58 完了
- 残見積り: 0 phases / 0 tasks / 0 実装サイクル
- 注記: 下部の `Phase Summary` / `Completed Phases` は既存プロジェクト全体の旧集計であり、issue #58 の残作業はこの節を正として扱う
- 棚卸し結果: phase 追加は不要。Phase 14 で追加した DSL互換 hardening task も同サイクルで完了済み

| Phase | Status | Scope | Exit Criteria | Estimate |
|---|---|---|---|---|
| Phase 11: Conversion Output Core | Done | `DslEmitter` / `XmlTemplateSerializer` / 変換用fixture整備 | ExcelTemplate から XML debug / DSL text を安定出力でき、snapshot unit が通る | 1-2 cycles |
| Phase 12: Conversion API Integration | Done | `ExcelTemplateConverter` / options / result object / issue集約 | `ConvertToDsl` / `ConvertToXmlTemplate` が `Text + Issues` を返し、conversion-only API を integration test で固定 | 1 cycle |
| Phase 13: Report Generation Facade | Done | `ExcelTemplateReportGenerator` / 既存 `ReportGenerator` 接続 / happy-path統合 | `GenerateFromExcelTemplate` で既存 DSL 経路まで接続し、基本生成ケースが通る | 1 cycle |
| Phase 14: DSL Compatibility Hardening And E2E Closeout | Done | trigger/styleOverflow hardening / expression DSL互換化 / xlsx->dsl->final xlsx E2E / negative E2E / docs同期 / 最終review | DSL互換 hardening 後に happy-path + negative-path を含む E2E と records/tasks/phases 更新が完了 | 1-2 cycles |
- 2026-04-05: issue #16 向けに `Design/SheetReference/SheetReference_DetailDesign.md` を追加し、sheet repeat 生成シート間参照の仕様を定義
- 2026-04-05: `cell@value` 式評価結果が `=` 始まり文字列の場合に数式として扱う仕様を `DslDefinition_DetailDesign.md` へ追記
- 2026-04-05: `LayoutEngine.EvaluateCellValue` を拡張し、式評価結果 `=...` を数式として保持する実装を追加
- 2026-04-05: 検証として追加2件 + `LayoutEngineTests|ReportGeneratorTests` 74件を実行し、合計76件全通過を確認
- 2026-04-05: issue #16 follow-up として式ヘルパー `xl`（`Sheet`/`Ref`/`FormulaRef`）を `ExpressionEngine` に追加
- 2026-04-05: `sheet repeat` の動的参照例を `xl.FormulaRef` 記法へ更新し、`Replace(\"'\", \"''\")` の直接記述を解消
- 2026-04-05: 検証として `Evaluate_XlFormulaHelper_BuildsEscapedFormulaReference` と `ExpressionEngineTests|ReportGeneratorTests` 58件を実行し全通過を確認
- 2026-04-05: 検証追加として C# 補間記法 `$\"...\"` を使う2テストを追加し、`ExpressionEngineTests|ReportGeneratorTests` 60件全通過を確認
- 2026-04-05: 設計書（`DslDefinition` / `SheetReference`）に C#補間記法 `$\"...\"` の利用例を追記
- 2026-04-05: PR #57 Codexレビュー指摘（`xl` ローカル宣言とラムダ変数衝突）を修正し、回帰テスト追加 + `ExpressionEngineTests|ReportGeneratorTests` 61件全通過を確認
- 2026-04-05: PR #57 を単一SubAgent（codex 5.3 high）でレビューし、結果を `reports/subagent-review-pr57-2026-04-05.md` へ記録
- 2026-04-05: PR #57 SubAgent指摘（`xl` ヘルパー null/空白入力、設計記述不整合）を修正し、追加2件 + `ExpressionEngineTests|ReportGeneratorTests` 63件全通過を確認
- 2026-04-05: Node.js 20 deprecation warning 対応として `pr-xunit-tests.yml` / `publish-nuget.yml` に `FORCE_JAVASCRIPT_ACTIONS_TO_NODE24=true` を追加
- 2026-04-05: `ExcelReport/ExcelReportLibTest/TestDsl` を削除し、fixture を `ExcelReport/ExcelReportLib.Tests/TestDsl` へ移設
- 2026-04-05: `DslTestFixtures` の参照パスを更新し、`ExcelReportLib.Tests` 198件全通過を確認
- 2026-04-05: README更新を含む PR #52 を作成し、`Closes #48` を本文に含めて issue連携
- 2026-04-05: README QuickStart を component定義ベース（`component` + `grid` + `repeat` + `use`）へ更新し、サンプルを実運用寄りに改善
- 2026-04-05: README刷新として `README.md` / `README.ja.md` を更新し、DSL `urn:excelreport:v2`・Chart機能・Async API・進捗ポーリング例を反映
- 2026-04-05: ユーザー指摘に基づき、README では ClosedXML との対比説明を記載しない方針へ調整
- 2026-04-05: PR #51 Codexレビュー対応として、`TryGetResult` を終端状態ゲート化し、結果公開と終端状態遷移を同一ロックで原子的に実施するよう修正
- 2026-04-05: PR #51 Codexレビュー対応として、`Cancel` の dispose競合で `ObjectDisposedException` が外部へ漏れないよう防御
- 2026-04-05: PR #51 対応検証として `AsyncReportGeneratorTests` 7件 + Release全体198件通過を確認
- 2026-04-05: PR #51 記録 `reports/pr51-codex-review-fixes-2026-04-05.md` を追加
- 2026-04-05: issue #43 follow-up として、`AsyncReportJobStatus` に総経過時間/フェーズ別経過時間/現在フェーズ経過時間を追加
- 2026-04-05: issue #43 follow-up として、`RenderingCompletedUnits` / `RenderingTotalUnits` を追加し、描画予定数ベースの細粒度進捗を追加
- 2026-04-05: issue #43 follow-up として、`AsyncReportGenerator` に `phase + timestamp` ベースの時間集計を実装し、実行中スナップショットを返却
- 2026-04-05: issue #43 follow-up として、`RenderOptions.ProgressReporter` を追加し、レンダラー進捗を非同期ステータスへ連携
- 2026-04-05: issue #43 follow-up として、`Remove` を終端状態のみ許可に統一し、削除時 `CancellationTokenSource` をDispose
- 2026-04-05: issue #43 follow-up 検証として `AsyncReportGeneratorTests` 7件 + 全体198件通過を確認
- 2026-04-05: issue #43 設計書へポーリング取得例（実行時間/フェーズ時間/Rendering細粒度進捗）を追記
- 2026-04-05: issue #43 設計書へGUI（WinForms/WPF）でUIを固めない利用例を追記
- 2026-04-05: issue #43 follow-up 記録 `reports/issue43-progress-timing-followup-2026-04-05.md` を追加
- 2026-04-05: issue #43 非同期API（non-blocking job + status/result/cancel）を設計→方針確定→実装の順で完了
- 2026-04-05: 設計書 `Design/ReportGenerator/ReportGenerator_AsyncApi_DetailDesign.md` を追加
- 2026-04-05: 調査記録 `reports/issue43-async-api-design-and-implementation-2026-04-05.md` を追加
- 2026-04-05: issue#37 のSubAgentレビューを3分割で実施し、各レビュー結果を `reports/subagent-review-issue37-chunk{1..3}-2026-04-05.md` に出力
- 2026-04-05: レビュー統合サマリー `reports/subagent-review-issue37-summary-2026-04-05.md` を追加
- 2026-04-05: レビューHigh指摘対応として chart series OpenXML子要素順を修正し、chart XMLスキーマ妥当性テストを追加
- 2026-04-05: `formulaRef` 系列解決を専用map化し、named area `<name>End` との衝突による誤解決を回避
- 2026-04-05: `TestDsl/DslDefinition_v2.xsd` を Design版へ同期し、`sheet/repeat` の `from/var` 属性・子要素両対応を反映
- 2026-04-05: `DslParser` の静的座標検証（rows/cols省略時）とルート要素名検証を強化
- 2026-04-05: 回帰として `dotnet test --no-restore` 全件実行し `Passed 189, Failed 0` を確認
- 2026-04-05: issue#37 Chart設計書 `Design/Chart/Chart_DetailDesign.md` を追跡対象へ追加し、tasks/phases の進捗管理に反映
- 2026-04-05: issue#37 設計レビューを実施し、実装方針を策定（chart DSL/AST/XSD -> Layout -> WorksheetState -> Renderer）
- 2026-04-05: SubAgent（Socrates）に実装方針レビューを依頼し、scopePath維持・責務分離・異常系方針の指摘を反映
- 2026-04-05: issue#37 の実装と回帰検証を完了し、`dotnet test --no-restore` で `Passed 185, Failed 0` を確認
- 2026-03-26: GitHub xunit-tests 失敗（`Expand_WhenLocalAndImportedComponentsShareName_LocalComponentWins`）を修正し、`componentImport` 厳格化後のfixture整合を反映
- 2026-03-26: 回帰として `dotnet test --no-restore` を全件実行し `Passed 179, Failed 0` を確認
- 2026-03-26: ユーザー指定レビュー指摘3-6に対応し、global/local衝突解決・sheet-scope fallback非リーク化・importルート厳格検証を実装
- 2026-03-26: 追加テスト（WorksheetState/ReportGenerator/ValidateDsl/ComponentImport/StyleImport）を反映し、関連76件テスト全通過を確認
- 2026-03-26: PR#47レビュー指摘に対応し、`sheet` 直下 sibling `cell` の local formulaRef 共有スコープ回帰を修正
- 2026-03-26: `LayoutEngineTests` / `ReportGeneratorTests` に回帰テストを追加し、`WorksheetState/ReportGenerator/LayoutEngine` 関連83件テスト全通過を確認
- 2026-03-26: local `formulaRef` 曖昧解決時のフォールバック/タイブレークで Warning 必須化（`IssueKind.FormulaRefResolutionFallback`）を実装
- 2026-03-26: `WorksheetStateBuilder` -> `ReportGenerator` へ worksheet-state warning の集約経路を追加し、`ReportGeneratorResult.Issues` / logger に反映
- 2026-03-26: 検証として `dotnet test --filter "WorksheetStateTests|ReportGeneratorTests"` を実行し 57件全通過を確認
- 2026-03-26: `dotnet restore` の権限問題（AppData/NuGet.Config ACL）を昇格実行で回避し、その後通常権限で `dotnet test --no-restore --no-build` 全165件通過を確認
- 2026-03-26: local可視性方針を最終確定し、同一親siblingでの参照を許可するため `WorksheetStateBuilder.FindNamedArea` に子孫ローカル一意解決を追加
- 2026-03-26: `local` 可視性仕様を再調整（同一sibling可視・sibling内側不可視）し、`ExpandGrid` の child scope を `cell` とコンテナで分岐
- 2026-03-26: publish workflowの push版数基準を `VersionPrefix` チャネルタグへ変更し、`X.Y.Z-pre` の patch増分運用を維持
- 2026-03-26: sub-agentレビューで local formulaRef の nested scope 混線リスク（P1/P2）を受領
- 2026-03-26: 設計書ファイル名のバージョンサフィックス（`_v1`等）を廃止（XSDは例外）し、Design配下の対象Markdownをリネーム
- 2026-03-26: 実装後レビューを実施し、`reports/issue45-area-breaking-change-review-2026-03-26.md` に top-level sibling 間の local formulaRef スコープ混在リスク（P1）を記録
- 2026-03-26: issue#45の破壊的変更として named target 属性を `area` に統一（`repeat@area` / `use@area` / `grid@area`）
- 2026-03-26: 旧 `repeat@name` / `use@instance` / `grid@name` を非対応化（ASTでError化）
- 2026-03-26: `INamedAreaTarget.AreaName` による共通解決経路へ統合（DslParser/LayoutEngine）
- 2026-03-26: `ReportGeneratorTests` を中心に repeat/use/grid/sheet/formulaRef/local non-leak の条件付き書式E2Eを検証（14件通過）
- 2026-03-26: 追加検証として area移行テスト（LayoutEngine/SheetAst/WorksheetState/ValidateDsl/LayoutNode/FullTemplate）を実施し全件通過
- 2026-03-26: 広域回帰として Parser/Layout/Renderer/ReportGenerator を横断する 127テストを `--no-build --no-restore` で実行し全通過
- 2026-03-26: 全体回帰 `dotnet test --no-build --no-restore` を実行し 161件全通過
- 2026-03-26: repo直下の一時実行痕跡 `.appdata/.nuget/.dotnet` を削除し、以降の test 環境は `%TEMP%` 配下へ分離
- 2026-03-26: `%TEMP%/excelreport-codex-env` で `dotnet restore` を成功させた上で、`--no-restore` の再ビルド回帰（127件）と全件回帰（161件）を再確認
- 2026-03-26: sandbox環境制約対応として `APPDATA` / `DOTNET_CLI_HOME` / `NUGET_PACKAGES` をワークスペース配下へ切替えて `dotnet test` を実行
- 2026-03-26: `Design/BreakingChanges.md` を英語化し、予定バージョン表記を `X.Y.Zより後`（`after X.Y.Z`）へ統一
- 2026-03-26: `publish-nuget.yml` から BreakingChanges の自動検証ステップを削除（Actionによる強制チェックを廃止）
- 2026-03-26: issue#45 着手。`gh issue view 45` で要件を取得し、`conditionalFormatting` の範囲ターゲットに formulaRef 系列（global/local）を使えるよう調査を開始
- 2026-03-26: issue#45 実装として `conditionalFormatting@at` に formulaRef 系列名（global/local）を指定した範囲解決を追加
- 2026-03-26: local series の複数スコープ展開を追加し、同名の local/global 競合時は local 優先へ統一
- 2026-03-26: `WorksheetStateTests` 3件 + `ReportGeneratorTests` 2件を追加し、`ConditionalFormatting` フィルタ 15件全通過を確認
- 2026-03-26: 調査記録 `reports/issue45-conditional-formatting-formularef-target-2026-03-26.md` を追加
- 2026-03-25: PR#41 inline指摘対応として `conditionalFormatting@at` の単一セル指定（例: `A1`）をレンダラー解決対象に追加
- 2026-03-25: 回帰テスト `Render_ConditionalFormatting_SingleCellTarget_IsRendered` を追加
- 2026-03-25: 全体テスト `ExcelReportLib.Tests` 141件全通過を確認、記録 `reports/pr41-inline-single-cell-target-fix-2026-03-25.md` を追加
- 2026-03-25: PR#41最新レビュー指摘のフォローアップとして2色colorScaleの子要素順序を回帰テスト化
- 2026-03-25: 追加テスト+全体テストを実行し `ExcelReportLib.Tests` 140件全通過を確認
- 2026-03-25: 調査記録 `reports/pr41-latest-review-followup-2026-03-25.md` を追加
- 2026-03-25: ユーザー依頼に基づき .NET SDK 8.0.419 を `/workspace/.dotnet` へ導入
- 2026-03-25: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj` を再実行し 139件全通過を確認
- 2026-03-25: 実行記録 `reports/test-run-dotnet-sdk-8.0.419-2026-03-25.md` を追加
- 2026-03-25: PRフォローアップとして conditionalFormatting の `fontBold/fontItalic/fontUnderline` で XML boolean literal（`1/0`）を受理
- 2026-03-25: `sheetOptions/conditionalFormatting@formulaRef` の local scope 解決を `at` 対象レンジ交差ベースで補完
- 2026-03-25: 回帰テスト2件を追加し、調査記録 `reports/pr-followup-conditional-formatting-local-scope-and-bool-2026-03-25.md` を作成
- 2026-03-25: ユーザー提示の最新運用ルールに合わせて `AGENTS.md` を更新（Skills運用セクションを追加）
- 2026-03-25: 調査記録 `reports/agents-instructions-sync-2026-03-25.md` を追加
- 2026-03-25: PR#41レビュー指摘（CT_ColorScale順序）に対応し、cfvo先行・color後続の出力順へ修正
- 2026-03-25: `RendererTests` に colorScale 子要素順序の回帰アサーションを追加
- 2026-03-25: `ExcelReportLib.Tests` 137件全通過を確認
- 2026-03-25: 調査記録 `reports/pr41-review-cfvo-order-fix-2026-03-25.md` を追加
- 2026-03-25: レビュー結果対応として expression+formulaRef 条件付き書式の OpenXML 妥当性E2Eテストを追加
- 2026-03-25: `ReportGeneratorTests` に schema validation ケースを追加
- 2026-03-25: `ExcelReportLib.Tests` 137件全通過を確認
- 2026-03-25: 調査記録 `reports/issue34-review-followup-2026-03-25.md` を追加
- 2026-03-25: issue#34追加要望対応として expression条件付き書式の `formulaRef` 指定をサポート
- 2026-03-25: `ReportGeneratorTests` に conditional formatting E2E（2色/3色/expression+formulaRef）を追加
- 2026-03-25: `ExcelReportLib.Tests` 136件全通過を確認
- 2026-03-25: 調査記録 `reports/issue34-conditional-formatting-formularef-e2e-2026-03-25.md` を追加
- 2026-03-25: issue#34追加要望対応として、expression条件一致時に cell相当書式（font/numberFormat/border/fill）を適用可能に拡張
- 2026-03-25: `conditionalFormatting` のXSD/AST/State/Rendererを拡張し、dxf生成を属性駆動で実装
- 2026-03-25: 調査記録 `reports/issue34-conditional-formatting-style-settings-2026-03-25.md` を追加
- 2026-03-25: issue#34 追加要望対応として 3色colorScale（midColor）と expression条件式（formula）を実装
- 2026-03-25: expression条件一致時の塗り変更（fillColor -> dxf/FormatId）を Renderer へ追加
- 2026-03-25: `ExcelReportLib.Tests` 133件全通過を確認
- 2026-03-25: 調査記録 `reports/issue34-conditional-formatting-extensions-2026-03-25.md` を追加
- 2026-03-25: issue#34のレビュー指摘に対応し、設計書へ条件付き書式の対応範囲（2色colorScale限定）を追記
- 2026-03-25: `Design/DslDefinition/DslDefinition_DetailDesign_v1.md` に `conditionalFormatting` 仕様節を追加
- 2026-03-25: `Design/BasicDesign_v1.md` のDSL要素一覧を `conditionalFormatting` 追加内容へ同期
- 2026-03-25: 調査記録 `reports/issue34-design-doc-update-2026-03-25.md` を追加
- 2026-03-25: issue#34対応として `sheetOptions/conditionalFormatting` を追加し、OpenXML colorScale 形式で出力可能に拡張
- 2026-03-25: `SheetAstTests` / `WorksheetStateTests` / `RendererTests` へ条件付き書式テストを追加
- 2026-03-25: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj` 132件全通過を確認
- 2026-03-25: 調査記録 `reports/issue34-conditional-formatting-2026-03-25.md` を追加
- 2026-03-25: PR #40 再対応として、`LayoutEngine` の scopePath 連結ロジック（sheet/gridのchildIndex付与）を再修正
- 2026-03-25: 回帰テスト `Expand_RepeatGridSiblings_ShareSameScopePath` を追加
- 2026-03-25: .NET SDK 8.0.419 を導入し、`dotnet test` による実行検証を実施
- 2026-03-25: #35 の再発防止として `ReportGeneratorTests` に repeat + `formulaRefScope="local"` のE2Eテストを追加
- 2026-03-25: `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj` で追加E2E含む全件通過を確認
- 2026-03-25: 調査記録 `reports/issue35-e2e-repeat-local-scope-2026-03-25.md` を追加
- 2026-03-25: `RendererTests` の `LayoutCell` ヘルパー引数を現行コンストラクタへ追随修正
- 2026-03-25: `ExcelReportLib.Tests` 129件全通過を確認
- 2026-03-25: 実行記録 `reports/pr39-dotnet-sdk-test-run-2026-03-25.md` を追加
- 2026-03-25: PR #39 指摘対応として `formulaRefScope` を XSD列挙（`local|global`）へ制約し typo 混入を防止
- 2026-03-25: `CellAst` に不正 `formulaRefScope` の Warning 記録 + `global` 正規化を追加
- 2026-03-25: `LayoutNodeTests` に不正 `formulaRefScope` の回帰テストを追加
- 2026-03-25: 調査記録 `reports/pr39-inline-comments-fix-2026-03-25.md` を追加
- 2026-03-24: PR #38 CI失敗（`WorksheetStateBuilder` の `LastIndexOf` 呼び出し不整合）を修正し、コンパイルエラーを解消
- 2026-03-24: 調査記録 `reports/pr38-ci-fix-worksheetstate-lastindexof-2026-03-24.md` を追加
- 2026-03-24: issue#35対応として `cell@formulaRefScope`（local/global）を追加し、formulaRef の参照範囲を指定可能に拡張
- 2026-03-24: `LayoutEngine` でセルごとに `scopePath` を保持し、`WorksheetStateBuilder` で最寄りスコープ優先の placeholder 解決を実装
- 2026-03-24: 検証として `WorksheetStateTests` に local scope + global fallback の回帰テストを追加
- 2026-03-24: 調査記録 `reports/issue35-formula-ref-scope-2026-03-24.md` を追加
- 2026-03-24: `cell` の `value` を属性と子要素(`<value>`)の両方で指定可能に拡張
- 2026-03-24: `cell` の `value` 競合時（属性+子要素）に Warning を記録し、属性値を優先する互換ルールを追加
- 2026-03-24: `DslDefinition_v1.xsd` の `CellType` に `<value>` 要素を追加し、schema有効時の記法を拡張
- 2026-03-24: 調査記録 `reports/cell-value-element-support-2026-03-24.md` を追加
- 2026-03-24: repeat内の括弧付き式（@((p...))）で var 未解決となる不具合を修正
- 2026-03-24: var書き換えを先頭一致判定から式全体のRoslyn構文木置換へ一般化
- 2026-03-24: 調査記録 reports/rewrite-repeat-var-robust-2026-03-24.md を追加
- 2026-03-24: 入れ子repeat条件式 (`m.Name != "Machine1" ? m.Name : ""`) で `m` が未解決になる不具合を修正
- 2026-03-24: `LayoutEngine` の var スコープ式書き換えをRoslyn構文木ベースへ拡張し、式中の複数参照を一括置換
- 2026-03-24: 調査記録 `reports/repeat-var-conditional-expression-fix-2026-03-24.md` を追加
- 2026-03-24: ルートREADMEのbuildステータスバッジを実ワークフロー表示へ修正
- 2026-03-24: NuGet同梱READMEをリポジトリREADMEへ一本化し、専用READMEを削除
- 2026-03-24: 調査記録 `reports/readme-badge-and-package-readme-sync-2026-03-24.md` を追加
- 2026-03-24: master push時のprerelease suffixを `-pre` 固定へ変更（`-pre.<run_number>` を廃止）
- 2026-03-24: master push時に GitHub pre-release を自動作成する処理を publish workflow に追加
- 2026-03-24: 調査記録 `reports/master-push-prerelease-auto-version-2026-03-24.md` を NuGet/GitHub 両対応内容へ更新
- 2026-03-24: `sheet` / `repeat` の from/var の子要素指定を追加し、属性形式との後方互換を維持
- 2026-03-24: 属性と子要素の同時指定時に Warning を記録し、属性値を優先する排他ルールを実装
- 2026-03-24: 設計書 `Design/DslDefinition/DslDefinition_DetailDesign_v1.md` / `Design/DslParser/DslParser_DetailDesign_v1.md` を実装仕様に同期
- 2026-03-24: 調査記録 `reports/from-var-element-support-2026-03-24.md` を追加
- 2026-03-24: 調査記録 `reports/from-var-element-design-doc-sync-2026-03-24.md` を追加
- 2026-03-24: `publish-nuget.yml` を拡張し、master push時にNuGet prereleaseを自動publishする運用へ更新
- 2026-03-24: 最新安定タグ基準でpatch(3桁目)を自動増分するバージョン決定ロジックを追加
- 2026-03-24: 調査記録 `reports/master-push-prerelease-auto-version-2026-03-24.md` を追加
- 2026-03-24: master向けPRでxUnitテストを実行するCI workflow（`pr-xunit-tests.yml`）を追加
- 2026-03-24: 調査記録 `reports/pr-xunit-workflow-2026-03-24.md` を追加
- 2026-03-24: NuGetパッケージにREADMEを同梱する修正を追加（`PackageReadmeFile` + package content）
- 2026-03-24: `ExcelReportLib/README.md` を追加し、releaseトリガーpublishでのREADME警告解消に対応
- 2026-03-24: 調査記録 `reports/nuget-package-readme-fix-2026-03-24.md` を追加
- 2026-03-24: csx public型（`Submission#...`）で式評価が失敗する不具合を修正（型名構文検証 + dynamicフォールバック）
- 2026-03-24: 回帰テスト `Evaluate_TypeNameContainingHash_UsesDynamicFallback` を追加し、ExpressionEngineテスト12件の通過を確認
- 2026-03-24: 調査記録 `reports/csx-expression-hash-type-investigation-2026-03-24.md` を追加
- 2026-03-19: `sheet repeat` 対応の調査レポートを作成
- 2026-03-19: `sheet repeat` 詳細設計を Design/DslDefinition/DslDefinition_DetailDesign_v1.md に統合更新
- 2026-03-19: 実装前の先行テスト (Red) を追加して未対応ギャップを可視化
- 2026-03-19: `sheet repeat` 実装を反映し、関連テストをGreen化
- 2026-03-19: `ExcelReportLib.Tests` 105件全通過を確認
- 2026-03-19: RoslynベースのC#式評価へ移行し、ExpressionEngineテスト拡張 + 全110件テスト通過を確認
- 2026-03-19: テンプレート内LINQ式（repeat@from + cell@value）のE2Eテスト追加と、ExpressionEngineの強型付けコンパイル対応を反映
- 2026-03-19: DynamicLinqRewriteMap フォールバックを導入し、匿名型入力の template LINQ E2E をGreen化
- 2026-03-19: GitHub Release の pre-release/release と NuGet publish 版種の同期ロジックを publish-nuget.yml に追加
- 2026-03-19: READMEからNuGet公開手順を削除し、運用情報をreportsへ移管
- 2026-03-26: issue #45 の破壊的変更（named target属性の `area` 完全統一）を完了
- 2026-03-26: 回帰検証として `ExcelReportLib.Tests` 全体を実行し `Passed 161, Failed 0` を確認
- 2026-03-26: issue #45 の follow-up として DSL namespace/schema を v2（`urn:excelreport:v2`/`DslDefinition_v2.xsd`）へ完全移行
- 2026-03-26: top-level sibling scope を分離し、local formulaRef の sibling 混在不具合（P1）を修正
- 2026-03-26: 追加テスト3件 + 主要回帰 + 全体回帰を実施し `Passed 165, Failed 0` を確認
- 2026-04-05: PR #49 Codexレビュー指摘2件（chart fallback色のワークブックスコープ化 / chart座標Excel上限チェック）を反映
- 2026-04-05: 調査記録 `reports/pr49-codex-review-followup-2026-04-05.md` を追加
- 2026-04-05: 設計書 `DslDefinition_DetailDesign.md` に属性逆引き章を追加（`area` に限定しない属性単位整理）
- 2026-04-05: issue #16 follow-up として `sheet repeat` の完全例（データモデル/DSL全文/展開結果）を `Design/SheetReference/SheetReference_DetailDesign.md` に追記
- 2026-04-12: issue #58 設計補足として `Invoice` の `use` 書式は任意（mustではない）を 10.8.3 注記へ追記
- 2026-04-12: issue #58 で SVG 例を `3x3挿入先 + 中央use` / `3x4子` へ更新し、書式overflow比較図を追加
- 2026-04-12: issue #58 で `styleOverflow`（`none`/`edge`）ポリシーと `A1:C1` / `A1:B1` ケースの決定ルールを設計へ反映
- 2026-04-12: issue #58 で 10.10.1 の挿入元SVGを復元し、簡略例から `GroupBlock/ItemRow` 正式フォーマットへ差し戻し
- 2026-04-12: issue #58 で図の参照を 10.8 節へ集約（10.8.8/10.8.9）し、10.8.3 の破線除去 + `use:Header` 追加を反映
- 2026-04-12: issue #58 で 10.8.10 は状態遷移図を省略し、状態整理テーブル中心の記載へ調整
- 2026-04-12: issue #58 で 10.8.9 出力SVGを `A1:F1` / `A3:E8` 状態整理ケースへ更新し、説明文も先頭GroupBlock抜粋へ整合
- 2026-04-12: issue #58 で repeat 解釈を修正し、`GroupBlock` 2件は `B4:D7` / `B8:D9` に連続展開、親フレームは `A3:E10` として 10.8.9/10.8.10 を更新
- 2026-04-12: issue #58 で sub-agent（`gpt-5.3-codex` / `high`）レビューを実施し、`repeat` 高さ定義・`GroupBlock` 幅定義・`styleOverflow=edge` 行方向・連続境界罫線の未定義を残課題として記録
- 2026-04-12: issue #58 で sub-agent 指摘へ対応し、`GroupBlock` を `A1:C3` に統一、`repeat` 時の aggregate `H/W`、`styleOverflow=edge` の上下左右、連続 instance 境界の trailing edge 優先を設計へ反映
- 2026-04-12: issue #58 で更新後設計を sub-agent（`gpt-5.3-codex` / `high`）で再レビューし、重大指摘なし、残留は `styleOverflow=edge` の4方向検証と 10.9.4 表の表現改善のみと確認
- 2026-04-12: issue #58 で再レビューの Low 指摘へ対応し、10.9.4 の期待結果表を4方向+角領域へ拡張、11.5 に left/top/corner copy 検証を追加
- 2026-04-12: issue #58 で `gpt-5.4` / `high` レビューを実施し、現行モデルでは `styleOverflow=edge` を right/down/right-down corner に限定すべきと確認、10.9.4/11.5/SVG を整合
- 2026-04-12: issue #58 で数式セルの正規化方針を確定し、`cell@formula` 原則・C# 側で Excel 関数計算を行わない前提を設計へ反映
- 2026-04-12: issue #58 の実装前レビュー回答を反映し、merged cell 制約・条件付き書式対象外を固定、性能閾値は当面未固定で進める方針に更新
- 2026-04-12: issue #58 の実装方針として、既存 `ReportGenerator` 後段を再利用しつつ、`ExcelTemplate` 前段変換層・DSL契約拡張・テスト順序を 13章と実装方針レポートへ整理
- 2026-04-12: issue #58 の実装方針を sub-agent（`gpt-5.4` / `high`）でレビューし、runtime schema 更新対象、`repeat@direction=\"down\"` 明示、`styleOverflow=edge` の `LayoutEngine` post-expand 実装、conversion result + `Issues`、`ValidateDsl` 補完検証を反映
- 2026-04-12: 新しいチャット向け handover 文書を作成し、issue #58 実装再開に必要な背景・決定事項・未解決事項・次アクションを固定
- Completed Phases: 10 / 10
- In Progress Phases: 0 / 10
- Overall Progress: 100%

## Phase Summary

| Phase | Status | Progress | Purpose | Major Deliverables |
|---|---|---:|---|---|
| Phase 1: DSL契約の一本化 | Completed | 100% | Design/とTestDsl/のDSL記法統一、サンプルXML/XSD/実装の三者整合 | 統一済みXSD、統一済みサンプルXML、記法整合性レポート |
| Phase 2: DslParser完成 | Completed | 100% | XSD検証有効化、ValidateDsl実装、未実装属性取り込み、テスト追加 | 完成DslParser、単体テストプロジェクト |
| Phase 3: Styles + ExpressionEngine | Completed | 100% | スタイル解決・式評価の実装 | Styles resolver、ExpressionEngine |
| Phase 4: LayoutEngine | Completed | 100% | repeat/use/grid/cell展開、最終スタイル決定 | LayoutEngine、LayoutPlan |
| Phase 5: WorksheetState | Completed | 100% | LayoutPlanから最終状態への固定化 | WorksheetState |
| Phase 6: Renderer | Completed | 100% | .xlsx物理出力、Issuesシート、Auditシート | Renderer |
| Phase 7: Logger + ReportGenerator | Completed | 100% | 横断ログ導入、全体統合ファサード、E2Eテスト | Logger、ReportGenerator |
| Phase 8: Border修正+テスト拡充 | Completed | 100% | CT_Border順序修正、Grid border展開、FullTemplate E2E | Border順序修正、Grid border展開 |
| Phase 9: FullTemplate実行対応 | Completed | 100% | FullTemplate XMLが実行できるようにする | ファイルパスベース実行、外部component展開、sheetOptions名前解決、formulaRef実装、E2Eテスト |
| Phase 10: sheet repeat 対応 | Completed | 100% | sheetレベル反復のDSL拡張と実装 | 調査レポート、設計書、先行テスト、実装 |

## Status Definitions

- Not Started: 未着手
- In Progress: 実施中
- Completed: 完了
