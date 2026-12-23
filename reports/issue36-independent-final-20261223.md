# Issue #36：formulaRef の矩形範囲に関する独立最終レビュー

**判定：PASS_WITH_HELD。** [PR #66](https://github.com/ssaattww/ExcelReport/pull/66) の初回独立レビューは必須指摘3件で **FAIL** だった。同じ独立担当が、修正後の固定候補に対してその3件とCIの差分だけを再確認した。3件すべて解決し、必須残件は0件。以下の技術判定は `e92bf57` に限る。Windows版Excelでの表示・再計算や他PRとの統合、マージの承認を含まない。

## 対象とレビューの履歴

| 区分 | 固定した対象 |
| --- | --- |
| 対象 | [Issue #36](https://github.com/ssaattww/ExcelReport/issues/36)、`task/issue36-rectangular-formularef` → `master` |
| 基点 | `317a7de5fe0de8e2421700cc1e72ca5151784749` |
| 初回独立レビュー（FAIL） | `d5cd747d8b6d817d5fcba67b3269fbc534477da1` |
| 指摘を修正した技術コミット | `4763b80d55094c1b16141ddab16fad923a548942` |
| 限定再確認の固定HEAD（reviewed_implementation_head / closure_reviewed_head） | `e92bf57be14909df8862b87f38363d078e6bd9f8` |
| 固定HEADのツリー | `60afbac62b67ac30548222613d691eb81bc0409f` |

実装担当は修正・回帰試験と[実装報告](issue36-formula-ref-rectangle-implementation-2026-12-23.md)を担当した。初回と同じ**通常レビュー担当**は[修正差分の確認](issue36-normal-review.md)で必須0件とした。これは独立判定ではない。初回と同じ**独立担当**（`excel36_formal_independent_0342`）が、初回の実入力・判定プログラムと修正後の結果、固定HEADの公式CIを照合して今回の判定を出した。技術コミット以降、固定HEADまでの変更は実装報告、通常レビュー報告、進捗台帳2件だけで、製品・試験コードの変更はない。

## 初回指摘と解消根拠

全行とも初回独立レビューが出所で、重要度の変更はない。

| 指摘・初回事象 | 必要だった修正と対象 | 実入力から確認できた結果 |
| --- | --- | --- |
| **I36-01（High）** 別系列を `MEnd` と名付けると、M の完全な範囲 B1:D1 が `SUM(B1:A1)` になった。疎な範囲でも対象外セル C1=999 を検出できなかった。 | `WorksheetStateBuilder.cs` の範囲解決で、`#{M:MEnd}` の終点を別名ではなく M 自身の物理範囲から決める。 | 完全な系列は `SUM(B1:D1)`。C1 が M に属さない cell／grid の両構成は `FormulaRefSeriesNotRectangular`（Fatal）でブックを出力しない。宣言順の差、単点参照、明示 area の扱いも確認した。 |
| **I36-02（High）** 親 grid や repeat 自身のローカル系列を指すと、条件付き書式だけが出力から消えた。 | `WorksheetStateBuilder.cs` で、明示 area を優先した後、規則の定義位置から近い祖先順に対象を探す。 | 親 grid の規則は XLSX の `sqref` が `$A$1:$A$1`、repeat は `$A$1:$A$2`。穴のある双方の入力は Fatal。明示 area の優先、兄弟への非漏出、反復ごとの分離も維持した。 |
| **I36-03（Medium）** テストが ZIP の `xl/charts/` を探していたため、正常なチャートを「なし」と誤判定できた。報告も値系列が一部だけ無効な場合を区別していなかった。 | `FormulaRefRectangleTests.cs` でシートの `DrawingsPart.ChartParts` をたどり、有効な系列名まで確認する。仕様と報告に部分有効時の挙動を明記する。チャートの製品処理自体は変更していない。 | 正常入力は1チャート。正常値と無効値の混合は1チャートで正常系列だけが残る。カテゴリ無効または全値系列無効なら0チャート。0件はブック全体の失敗を意味しない。 |

通常レビュー由来の **N36-01** も維持されている。固定HEADの製品XSDと試験用XSDは、どちらも同じ Git blob `634efcbf41afc5e438e4a50e0b732ff9d8a29f68`。これは上記の独立指摘3件とは別の確認である。

## 検証の範囲と証跡

- **実装担当の実行、独立担当の照合：** 初回と同じ C# プローブ2本を使用。2×3マスの非空配置63通りとチャート4入力（計67件）、名前衝突・祖先などの12入力について、診断、出力の有無、出力XLSXの式・書式・チャートを該当ケースごとに照合した。重点回帰は15/15。Linux x64、SDK 10.0.401／runtime 10.0.12 での一括試験は途中終了したため成功に含めない。同じ Release バイナリの分割試験では299件の発見名と成功名が一致し、失敗・スキップはなかった。
- **固定HEADの正式検証（remote_ci_only）：** [PR xUnit のジョブログ](https://github.com/ssaattww/ExcelReport/actions/runs/51146352737/job/157954984703)で、PR head `e92bf57` と base `317a7de` を含む検証用マージ `a1bd643` を照合した。SDK 8.0.428、net8.0、Release の `dotnet test ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj --configuration Release --no-restore --verbosity minimal` はフィルターなしで **299件成功、失敗0、スキップ0**。これは下記の管理コミットに対するCIではない。
- **保存証跡（SHA-256）：** 初回 `excel36-independent-0342-evidence.tar.gz` は `a6364fab999b57b8649244a8048d328d1f5c7d312626ec0dcb84d0f4e367c07c`。修正後 `excel36-i36-closure-evidence.tar.gz` は `cd90a3182654439a7961cc94a7e2677ff2893cadb73eddf4b6fb77f017998a50`。これらは検証作業場に保存された証跡であり、上記の公開CI成果物ではない。

**保留：** XLSX内部を確認したが、Windows版Excelでの表示・再計算は未確認。#55／#60を統合した状態の検証も実施していない。いずれも現候補の3件の解消を妨げない。今回の再確認は初回指摘とCI差分に限り、新たな全面レビューではない。

## 管理記録と完了条件

```yaml
review_mode: independent_final_closure
reviewer_continuity: same_initial_independent_reviewer
dispatch: reused_existing_agent_profile
initial_requested_profile: "Astra 6.2 high"
applied_effort_independently_observed_by_reviewer: false
closure_matrix: complete
severity_reclassifications: []
required_findings_remaining: 0
verdict: pass_with_held
attestation_allowed: true
reservation_owner: review-enforcer
reservation_identity: excelreport-36-pr66-independent-final-20261223-v1
reservation_state: metadata_only
review_persistence_mode: deferred_attestation
persistence_mode: report_attestation_commit
reserved_path: reports/issue36-independent-final-20261223.md
attestation_head: null
```

初回の実行設定は親が指定した値で、独立担当が実効の推論設定を観測した証拠ではない。予約は凍結前のメタデータのみで、同じ予約を引き継いだ。

本文は**管理上の証明1コミット**のための記録で、そのコミットを技術レビューしたものではない。本文作成時点では管理コミット・その公開・そのCI確認はいずれも未完了。親は `e92bf57` の直接の子が1コミットだけであること、差分が予約した本文1ファイルだけであること、後続コミットがないことを照合する。公開後はその正確なHEADに対する必須の `pull_request` CIを確認し、管理コミットのSHAは本文ではなくPR上などの外部記録に残す。この条件を満たさない変更や後続コミットがあれば完了は無効となり、通常の修正確認と、同じ独立担当による指摘・CI差分の限定再確認が必要になる。本判定はマージや配布を許可しない。
