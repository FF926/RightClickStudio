# RightClick Studio

[简体中文](README.md) | [English](README.en.md) | [繁體中文](README.zh-TW.md) | **日本語**

> **Windows 10/11 標準コンテキストメニュー管理 ＋ Nilesoft Shell 統合ビジュアル設定ツール**

純粋なネイティブ **C# (.NET Framework 4.8 WPF)** で作られた軽量単一ファイルツール（約 `190 KB`）：
- **4 言語に対応**：**日本語 / 简体中文 / 繁體中文 / English** を内蔵。初回起動時に OS の表示言語を自動検出し、画面右上の言語メニューからいつでも即座に切り替え可能；
- **追加ランタイム不要**：.NET SDK / Python / WebView2 不要で Windows 10/11 上でそのまま動作；
- **バックグラウンド常駐ゼロ**：設定時だけ起動し、閉じれば常駐プロセスやトレイプロセスは一切残りません；
- **Nilesoft Shell とのシームレスな連携**：Windows 標準のレジストリ項目の整理を単体で行えるほか、Nilesoft Shell のテーマ、非表示ルール、動的メニューを GUI から設定して `.nss` へ自動生成します。

---

## スクリーンショット

| メニュー整理＆システム項目 | クイックツール＆「移動」メニュー |
| :---: | :---: |
| ![メニュー整理](assets/01-cleaner.png) | ![クイックツール](assets/02-toolbox.png) |

| 条件付き動的メニュー | 外観テーマ＆リアルタイムプレビュー |
| :---: | :---: |
| ![動的メニュー](assets/03-dynamic.png) | ![外観プレビュー](assets/04-theme-preview.png) |

---

## Nilesoft Shell との連携仕組み

[Nilesoft Shell](https://nilesoft.org/) は非常に高機能な Windows 右クリックメニュー拡張エンジンですが、公式の GUI 設定画面がなく、外観や非表示・動的ルールの編集には `.nss` スクリプトの手書きが必要です。

**RightClick Studio は Nilesoft Shell の設定画面を補完しつつ、Windows 標準メニュー管理も単体で提供します：**

| 機能カテゴリ | Nilesoft Shell 必須？ | 仕組みと説明 |
| :--- | :--- | :--- |
| **14 種類の Windows 標準カテゴリ**<br>(`ファイル` / `フォルダー` / `デスクトップ` / `新規作成` / `送る` / `プログラムから開く` / `Win+X` 等) | ❌ **単体で動作** | Windows 標準レジストリ機構（`Shell Extensions\Blocked`、`LegacyDisable`、`NoOpenWith`、`ShellNew` ↔ `ShellNew-`、隠しファイル属性）を使用し、**Nilesoft Shell 未導入環境でもそのまま利用可能**です。 |
| **システム項目の整理**<br>(`アクセスを許可する` / `以前のバージョンの復元` / `キャスト` / `印刷` 等) | ✅ **Nilesoft Shell 連携** | `modify(where=this.id==...)` を生成して `imports\custom.nss` に書き込み、「非表示 / 「その他」へ格納 / Shift+右クリック時のみ表示」を切り替えられます。 |
| **文字で非表示 / Shift 時のみ表示 / 標準モジュール** | ✅ **Nilesoft Shell 連携** | `imports\custom.nss` の `remove(find="...")` や `vis=key.shift()`、および `shell.nss` の標準モジュール `import` を自動管理します。 |
| **クイックツール＆条件付き動的メニュー** | ✅ **Nilesoft Shell 連携** | PowerShell 7（管理者起動対応）、Git Bash、VS Code、SHA256/MD5 ハッシュ計算、ディスプレイ電源オフ、カスタム「移動」フォルダ、拡張子や修飾キー別の動的項目を生成します。 |
| **外観設定＆リアルタイムプレビュー** | ✅ **Nilesoft Shell 連携** | アクリルぼかし / マイカ / 透過、不透明度、角丸、パディング、フォント、6 か所のカラーピッカーを調整し、`imports\theme.nss` へ反映します。 |

> **インストール先の自動検出**：起動時に `C:\Program Files\Nilesoft Shell`、`C:\Program Files (x86)\Nilesoft Shell`、`%LOCALAPPDATA%\Nilesoft Shell` を自動検索し、「保存して適用」クリック時に既存 `.nss` を自動バックアップした上で `shell.exe -restart` を呼び出します。

---

## クイックスタート

### 1. Nilesoft Shell の導入（テーマ・動的メニューを使う場合）
公式インストーラーまたは `winget` でインストールできます：
```powershell
winget install --id Nilesoft.Shell --exact
```
*(Windows 標準のコンテキストメニュー整理のみ使う場合はスキップできます。)*

### 2. RightClick Studio の実行
1. [Releases](../../releases) から `RightClickStudio.exe`（単一実行ファイル）をダウンロードします。
2. ダブルクリックで起動すると、現在のレジストリ項目と Nilesoft Shell 設定を読み込みます。
3. 変更後に右下の **「保存して適用」** をクリックします（保護されたレジストリキーや `Program Files` への書き込み時のみ UAC 確認が表示されます）。

---

## 安全性とバックアップ

- **非破壊の有効化・無効化**：標準拡張の無効化には `Shell Extensions\Blocked` や `LegacyDisable` を使用し、元のレジストリ構造を削除しないためいつでも元に戻せます。
- **自動バックアップ＆ワンクリック復元**：保存ごとに `theme.nss`、`shell.nss`、`custom.nss` を `backup\` フォルダーへ自動保存し、下部の **「前回のバックアップを復元」** から元に戻せます。
- **クリーンなアンインストール**：フォルダーを削除するだけでアンインストール完了です。

---

## ソースからのビルド（SDK 不要）

Visual Studio や .NET SDK は不要です。Windows 10/11 標準搭載の `.NET Framework 4.x` コンパイラ（`csc.exe`）を使って `build.bat` を実行するだけでビルドできます：

```bat
build.bat
```

出力先：`dist\RightClickStudio.exe`

---

## License

[MIT License](LICENSE)
