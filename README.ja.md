# RightClick Studio

[简体中文](README.md) | [English](README.en.md) | [繁體中文](README.zh-TW.md) | **日本語**

[![Release](https://img.shields.io/github/v/release/FF926/RightClickStudio?label=Release&color=2D6CDF)](https://github.com/FF926/RightClickStudio/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6.svg)](https://github.com/FF926/RightClickStudio)
[![Stack](https://img.shields.io/badge/C%23-.NET%20Framework%204.8%20WPF-68217A.svg)](build.bat)
[![Zero Dependencies](https://img.shields.io/badge/Dependencies-Zero%20%2F%20Portable-2F6B4E.svg)](https://github.com/FF926/RightClickStudio/releases/latest)

> **Windows 10/11 右クリックメニュー整理・簡素化ツール · 文字列指定で非表示 · Nilesoft Shell GUI 設定エディタ**

純粋なネイティブ **C# (.NET Framework 4.8 WPF)** で作られた軽量単一ファイルツール（約 `256 KB`）。肥大化した Windows 右クリックメニューの整理に特化しています：
- **主な強み：メニュー整理＆ラベル文字列による非表示**：14 種類の Windows 標準レジストリ項目の非破壊トグルに加え、アプリが動的生成する項目を**メニュー文字列キーワードで直接非表示**（例: `WPS` / `Git GUI` 等）にしたり、`Shift+右クリック` 時のみ表示できます；
- **4 言語に対応**：**日本語 / 简体中文 / 繁體中文 / English** を内蔵。初回起動時に OS 言語を自動検出し、いつでも切り替え可能；
- **追加ランタイム不要・常駐ゼロ**：Windows 10/11 上でそのまま動作し、終了すればバックグラウンドプロセスは一切残りません；
- **Nilesoft Shell とのシームレスな連携**：標準レジストリの整理を単体で行えるほか、**14 種類のテーマプリセット**・動的メニュー・2階層プレビューを GUI で設定できます。

---

## スクリーンショット

### 1. ラベル文字列でメニューを非表示・整理（キーワード一括登録）
「**ラベル名で非表示**」「**Shift+右クリック時のみ表示**」をサイドバー上部に配置。`|` 区切りで複数キーワードを追加するだけで不要な拡張項目をすっきり隠せます。

![RightClick Studio ラベル文字列による非表示・整理画面](assets/01b-hide-text.png)

### 2. メニュー整理（18 カテゴリ ＋ 非破壊トグルスイッチ）
ファイル、フォルダー、デスクトップ、新規作成、送る、プログラムから開く、Win+X など 14 種類の標準レジストリ項目と 4 種類の Nilesoft ルールを一覧・整理できます。

![RightClick Studio メニュー整理および Windows 右クリック拡張管理画面](assets/01-cleaner.png)

### 3. クイックツール（開発 / ファイル操作 / システム / 「移動」フォルダー）
PowerShell 7（管理者起動対応）、Git Bash、VS Code、フルパスコピー、SHA256/MD5 ハッシュ計算、エクスプローラー再起動、ディスプレイ電源オフ、カスタム「移動」フォルダーをチェックボックスで追加できます。

![RightClick Studio クイックツールおよび移動メニュー設定画面](assets/02-toolbox.png)

### 4. 条件付き動的メニュー（拡張子 / 対象 / 修飾キーウィザード）
クリック位置、拡張子（アーカイブ/画像/スクリプト/文書）、修飾キー（Shift/Ctrl/Alt）、管理者権限を組み合わせて動的な右クリック項目を作成できます。

![RightClick Studio 条件付き動的メニューウィザード画面](assets/03-dynamic.png)

### 5. 外観テーマ＆2階層リアルタイムプレビュー（14種プリセット / カラーピッカー）
Win11 アクリル、ダーク角丸、高透過アクリル、ライトマイカに加え、**Catppuccin (4フレーバー)・Tokyo Night・Nord・Dracula・Gruvbox Dark・Rosé Pine・One Dark** など **14 種類のテーマプリセット（4色スウォッチ付き）**を収録。右側には**親メニュー＋第2階層サブメニュー**を常時リアルタイム描画します。

![RightClick Studio 外観テーマおよびリアルタイムプレビュー画面](assets/04-theme-preview.png)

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

## よくある質問 (FAQ)

### Nilesoft Shell をインストールせずに単体で使えますか？
**はい。**「ファイル / フォルダー / デスクトップ / 新規作成 / 送る / プログラムから開く / Win+X」など 14 種類の Windows 標準カテゴリは、Nilesoft Shell なしでもレジストリ経由でそのまま整理できます。

### ContextMenuManager や ShellExView との違いは何ですか？
**ContextMenuManager / ShellExView** がレジストリ拡張の有効・無効に特化しているのに対し、**RightClick Studio** は非破壊の標準レジストリ整理に加えて **Nilesoft Shell の統合 GUI**（14種のコミュニティテーマと2階層リアルタイムプレビュー、文字指定での非表示、条件付き動的メニューウィザード）を約 `256 KB` の単一 EXE に統合しています。

### 安全性・元に戻す方法・アンインストール方法は？
- **非破壊設計**：既存のレジストリキーを削除せず `Shell Extensions\Blocked` や `LegacyDisable` を使用します；
- **自動バックアップ**：保存前に `theme.nss`、`shell.nss`、`custom.nss` を `backup\` に自動退避し、「前回のバックアップを復元」でいつでも戻せます；
- **クリーン削除**：常駐サービスやインストーラーはなく、フォルダーを削除するだけでアンインストール完了です。

---

## License

[MIT License](LICENSE)
