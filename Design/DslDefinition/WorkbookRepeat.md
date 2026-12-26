# 1つのモデルから複数のブックを作る

帳票の定義には XML DSL[^dsl] を使います。1社につき1ファイルを作るときは、出力単位である `workbook` に反復元を書きます。同じファイルに複数のシートを作る場合は、従来どおり `sheet` に書きます。

```xml
<workbook xmlns="urn:excelreport:v2" from="@(root.Customers)" var="customer">
  <sheet name="Invoice">
    <cell r="1" c="1" value="@(root.Period)" />
    <cell r="2" c="1" value="@(customer.Name)" />
    <cell r="3" c="1" value="@(data.Amount)" formulaRef="amount" />
    <cell r="4" c="1" value="=SUM(#{amount})" />
  </sheet>
</workbook>
```

```csharp
var model = new {
    Period = "2026-12",
    Customers = new[] { new { Name = "North", Amount = 17 }, new { Name = "South", Amount = 29 } }
};
var batch = new WorkbookBatchGenerator().GenerateFromFile("invoice.xml", model);
foreach (var issue in batch.Issues) Console.Error.WriteLine(issue.Message);
for (int i = 0; i < batch.Books.Count; i++)
{
    var book = batch.Books[i];
    using var output = book.Output;
    if (output is null)
    {
        foreach (var issue in book.Issues) Console.Error.WriteLine(issue.Message);
        if (book.UnhandledException is { } error) Console.Error.WriteLine(error.Message);
        continue;
    }
    using var file = File.Create($"invoice-{i + 1}.xlsx");
    output.CopyTo(file);
}
```

- `Generate` はDSL文字列、`GenerateFromFile` はDSLファイルを一度解析します。`root` は全体モデル、`data` はその階層の現在の項目、`var` はブック項目に付ける名前です（既定値 `item`）。`from` と `var` は要素としても書けます。属性と要素を併記すると属性優先で警告します。
- 親のブックと子のシートの項目を同じ式で組み合わせる場合は、例えば `root.Title + vars["book"].Parent + data.Name` と書きます。ここで `book` はブックの `var` 名、`data` は今のシート項目です。
- `WorkbookBatchResult.Books` は入力順の個別結果です。0件の入力コレクションは成功・0冊、反復宣言なしはモデル全体の1冊です。DSL不正・式の失敗・コレクションでない値・途中で列挙不能な入力は、全体の `Issues` に記録して0冊を返します。列挙を終えてから描画を始めます。
- セル式の `#{name}` と `#{start:end}` は、その冊、そのシートの定義だけを参照します。片端でも見つからなければ、その冊は描画せず、冊の添字（0始まり）・シート名・セル・参照名を診断します。A成功・B失敗・C成功なら、`Books[0]` と `Books[2]` に成果が残り、`Books[1].Output` は null です。バッチ全体の `Succeeded` は false です。
- ExcelTemplate の `__workbook_meta` シェイプによるブック反復は対象外です。反復が指定されていれば変換を止め、単一ブックとして出力することはありません。シェイプに記述する従来のシート反復は使用できます。
- 既存の `ReportGenerator.Generate` / `GenerateFromFile` は単一ブックのAPIです。反復宣言を渡すと複数用APIをご案内します。シート内の従来の `formulaRef`・条件付き書式のセル番地指定はそのままです。この範囲は DSL で付けた名前の解決に適用します。Excel 式に直接書いた外部リンクは Excel が解釈します。
- シート範囲外の矩形だけを省略できた場合は、入力全体の `Issues` に一度記録し、各冊には残りの図形を描画します。`Succeeded` は false なので、生成物と診断を個別に確認できます。

[^dsl]: XML DSL は、このライブラリが帳票の構造と値を指定するために用意した、XML形式の記述言語。
