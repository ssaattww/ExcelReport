# Issue #60: 診断の英語出力

`DiagnosticCulture` に英語を指定すると、帳票生成時のログと生成した XLSX の診断が英語になる。指定しなければ既存の文言を使う。たとえば重複シート名の診断は、既定では「Sheet 名が重複しています: S」、英語指定では「Duplicate sheet name: S」と表示する。

```csharp
var options = new ReportGeneratorOptions
{
    RenderOptions = new RenderOptions { DiagnosticCulture = CultureInfo.GetCultureInfo("en-GB") }
};
var result = new ReportGenerator().Generate(xml, data, options);
```

## 出力と互換性

- 返却する `Issue.Message` は元のまま。表示だけ切り替えるときは `issue.GetMessage(culture)` を使う。種類・重要度・位置・生成の可否を言語で変えない。
- XLSX の診断と帳票生成ログには描画時の指定が反映される。標準 `ReportLogger` はロガー自身にも言語を指定できる。Excel テンプレートの変換だけを実行する場合は `ExcelTemplateConvertOptions.DiagnosticCulture` を指定する。外部例外や入力に由来する任意のテキストを機械翻訳するものではない。
- カスタムロガーの受け取り方は従来どおり。重複シートの同じ2診断は同期で `LogIssue(Issue)` に2回、非同期で `Log(LogEntry)` に2回届く。言語を切り替えても元の `Issue` の参照と通知件数は維持する。
- 公開APIは任意指定の追加で、既存の公開シグネチャとカスタムロガーのインターフェースは変更しない。今回の差分に破壊変更として記録する項目はない。

## 回帰試験

既存プロジェクトに追加した [DiagnosticCultureTests.cs](../ExcelReport/ExcelReportLib.Tests/DiagnosticCultureTests.cs) は同期・非同期それぞれの言語と通知先、元の診断、テンプレートからのログ転送、生成済みXLSXの診断セル、キャッシュ前後のコンパイラー診断を検証する。国際化データがない場合は `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` で式エラー試験を別に実行する。

Linux/.NET SDK 8.0.428 で Release の3プロジェクトをビルドした。xUnitが列挙した278件（既存267＋追加11）をクラス単位の28ホストで実行し、278成功・0失敗・0スキップ。各クラスの実行件数と列挙件数が一致した。invariant モードの初回・キャッシュ診断は別実行でも成功した。全テストを単一ホストで続ける実行は197件成功後にホストが異常終了し、完走していない。原因は未特定。Windows・ホスト型CIは今回のローカル検証対象外。
