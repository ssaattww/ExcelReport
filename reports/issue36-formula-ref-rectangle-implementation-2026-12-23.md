# #36 実装報告：展開したセル系列を矩形範囲として使う

[Issue #36](https://github.com/ssaattww/ExcelReport/issues/36) の対象は、展開結果のセルを一つの Excel 範囲として正しく参照することです。比較元は master `317a7de5fe0de8e2421700cc1e72ca5151784749`、検証対象は `task/issue36-rectangular-formularef` の `c3ef484ca6c8cb5194ce1f7df05a8b8955880188` です。

## 変更前後：同じ両端でも同じ範囲とは限らない

実際に `ReportGenerator.Generate` に DSL とデータを渡し、出力された .xlsx の `xl/worksheets/sheet1.xml` からセルの値と数式を読み戻しました。Excel アプリでの再計算結果ではありません。

| 入力 | 変更前 | 変更後 |
|---|---|---|
| A1=1、B1=2、A2=3、B2=4 の全セルを M に指定 | `SUM(A1:B2)` | 同じ式 |
| A1、A2、B2 のみを M に指定。B1 には対象外の値 999 | 同じ `SUM(A1:B2)` となり、999 まで集計対象 | M が A1:B2 の4セル中3セルしか含まないことを通知し、ブックを生成しない |
| 上記の疎な M を点として参照 | `#{M}` は A1、`#{MEnd}` は B2 | どちらも従来どおり |
| 2×2 の表を作る grid または repeat に直接 M を指定 | 標準 XSD で未宣言属性 | `SUM(A1:B2)` |

## 系列の解決と移行

grid／repeat の `formulaRef` は、そのグループが実際に生成したセルに名前を付けます。子が持つ別名も使え、親子が同じ名前なら同じセルを一度だけ数えます。`local` は別の反復と混ぜません。結合セルは占有する座標すべてを含めます。チャートの一系列は従来どおり、縦一列か横一行の連続範囲に限ります。

疎な系列を `#{M:MEnd}` または条件付き書式の `at="M"` として使っていたテンプレートが互換性の影響を受けます。数式・条件付き書式の診断は `FormulaRefSeriesNotRectangular`（Fatal）。チャートの途切れた系列は `FormulaRefSeriesNot1DContinuous` で該当チャートを出力しません。外接矩形にある対象外のセルまで意図的に含める場合は、`A1:B2` のように明記するか、囲む grid に `area="Block"` を付けて `#{Block:Block}` を使います。

- [DSL の仕様と記述例（§9）](../Design/DslDefinition/DslDefinition_DetailDesign.md)、[パーサー設計](../Design/DslParser/DslParser_DetailDesign.md)、[範囲解決の設計](../Design/WorkSheetState/WorksheetState_DetailDesign.md)
- [破壊的変更 BC-20261223-01 と移行方法](../Design/BreakingChanges.md)、[公開 API の回帰試験](../ExcelReport/ExcelReportLib.Tests/FormulaRefRectangleTests.cs)

## 検証結果

| 確認 | 結果 |
|---|---|
| 変更前と実装 `24218bf1` の実 .xlsx 比較 | 上記の差を確認。結合・一点・一列・local も読み戻して確認。最終候補までの追加差分は fixture XSD とテストのみ |
| 配布用／fixture 用 XSD（通常レビュー指摘 N36-01） | grid、repeat、local の3入力について、修正前のエラー数は標準 0/0/0、fixture 1/1/2。同期後は両方とも 0/0/0。両 XSD の内容はバイト単位で一致 |
| `FormulaRefRectangleTests` | 18件成功。行ごとに長さが違う反復、親子で重なる名前、結合、条件付き書式、一次元チャートも対象 |
| `ExcelReportLib.Tests` 全体 | 285件成功、失敗0・スキップ0 |

実行環境は Linux x64（Debian 13）、.NET SDK 10.0.401 / runtime 10.0.12。ライブラリとテストは net8.0 の Release ビルドで、テストの実行に `DOTNET_ROLL_FORWARD=Major` を使用しました。再実行には次のコマンドを使います。

```sh
project=ExcelReport/ExcelReportLib.Tests/ExcelReportLib.Tests.csproj
dotnet test "$project" -c Release --filter 'FullyQualifiedName~FormulaRefRectangleTests'
dotnet test "$project" -c Release -- xUnit.ParallelizeTestCollections=false
```

## 境界と残件

#23 に関係する repeat 直下の repeat は、比較元でも実 .xlsx に A1:B2 を生成できました。その機能に変更は加えていません。#55 は別件です。SDK 8／runtime 8 での実行、Windows Excel での表示・再計算は未確認です。これは実装とローカル検証の記録で、この時点では独立レビュー、PR 作成、CI、マージ、公開は行っていません。
