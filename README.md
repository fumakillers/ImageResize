# ImageResize

JPEGまたはPNG画像を、アスペクト比を維持したまま長辺1920pxへ縮小するWindows向けCLIツールです。

画像ファイルを `ImageResize.exe` へドラッグ＆ドロップするだけで使用できます。

## 機能

- JPEG画像に対応
  - `.jpg`
  - `.jpeg`
- PNG画像に対応
  - `.png`
- 複数ファイルの同時ドラッグ＆ドロップに対応
- アスペクト比を維持してリサイズ
- 長辺を1920pxへ縮小
- 縦横の両方が1920px未満の場合は処理しない
- EXIFの回転情報を反映
- JPEGは品質95で保存
- PNGはPNG形式のまま保存
- 出力先は元画像と同じディレクトリ
- 元画像は変更しない
- 正常終了時はコンソールを自動的に閉じる
- エラー発生時のみメッセージを表示してキー入力を待つ

## 出力ファイル名

出力ファイル名には、元のファイル名と処理日時が使用されます。

日時部分の形式は以下です。

```text
yyyyMMddHHmmssfff
```

例:
```text
hogefuga.jpg
↓
hogefuga_20260718095230368.jpg

image.png
↓
image_20260718095230368.png
```

## リサイズ例:
横長画像:
```text
3840 × 1800
↓
1920 × 900
```

縦長画像:
```text
1960 × 3840
↓
980 × 1920
```

小さい画像:
```text
1280 × 720
↓
処理しない
```

## 必要環境
- Windows
- .NET 10 Runtime

framework-dependent形式で発行した場合、実行環境に.NET 10 Runtimeが必要です。

## 使用ライブラリ
- SixLabors.ImageSharp 3.1.12

ImageSharp 4.xではライセンス条件が変更されているため、このプロジェクトでは3.1.12を使用しています。

パッケージを追加する場合:

```shell
dotnet add package SixLabors.ImageSharp --version 3.1.12
```

## 単一exeでPublish

Windows 64bit向けに、framework-dependentの単一exeとして発行します。  
プロジェクトファイルがあるディレクトリで次のコマンドを実行してください。

```shell
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

発行されたファイルは通常、以下のディレクトリへ出力されます。

```shell
bin\Release\net10.0\win-x64\publish\
```

その中の `ImageResize.exe` を任意のフォルダへ配置してください。

## 使い方

- `ImageResize.exe` を画像フォルダなどへ配置します。
- JPEGまたはPNG画像を選択します。
- 選択した画像を `ImageResize.exe` へドラッグ＆ドロップします。
- 元画像と同じフォルダへ、日時付きのリサイズ画像が作成されます。

複数画像をまとめて選択し、同時にドラッグ＆ドロップすることもできます。

## 注意事項

- 元画像は上書きされません。
- JPEG入力はJPEGとして出力されます。
- PNG入力はPNGとして出力されます。
- 透明部分を含むPNG画像では、透明度が保持されます。
- 縦横の両方が1920px未満の画像は出力されません。
- 出力ファイル名の日時には、ファイル名を生成した時点のローカル時刻が使用されます。
- 出力先に同名ファイルが存在する場合、既存ファイルは上書きされません。
- 