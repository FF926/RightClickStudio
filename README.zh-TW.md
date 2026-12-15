# RightClick Studio

[简体中文](README.md) | [English](README.en.md) | **繁體中文** | [日本語](README.ja.md)

[![Release](https://img.shields.io/github/v/release/FF926/RightClickStudio?label=Release&color=2D6CDF)](https://github.com/FF926/RightClickStudio/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6.svg)](https://github.com/FF926/RightClickStudio)
[![Stack](https://img.shields.io/badge/C%23-.NET%20Framework%204.8%20WPF-68217A.svg)](build.bat)
[![Zero Dependencies](https://img.shields.io/badge/Dependencies-Zero%20%2F%20Portable-2F6B4E.svg)](https://github.com/FF926/RightClickStudio/releases/latest)

> **Windows 10/11 右鍵選單精簡與清理工具 · 支援依文字關鍵字屏蔽外掛選單 · Nilesoft Shell 圖形介面 (GUI)**

一個純原生 **C# (.NET Framework 4.8 WPF)** 編寫的輕量級單檔綠色工具（約 `256 KB`），專注解決 Windows 右鍵選單臃腫與外掛子選單難清理的問題：
- **核心亮點：精簡右鍵選單 & 依文字精準屏蔽**：支援 14 個 Windows 原生登錄檔分類無損停用，並可**依選單文字關鍵字屏蔽**第三方軟體動態產生的選單項（如 `WPS`、`金山文档`、`WPS 云文档`、`Git GUI`、`批量压缩`），或設定僅按住 `Shift+右鍵` 才顯示；
- **支援四種介面語言**：內建 **简体中文 / English / 繁體中文 / 日本語**，首次啟動自動依系統語系切換，亦可於頂欄即時切換；
- **零執行期依賴 & 零背景常駐**：Windows 10/11 開箱即用，關閉即徹底退出；
- **雙引擎協同**：將 **Windows 登錄檔無損停用管理** 與 **Nilesoft Shell 視覺化主題（14 套預設）/ 動態規則編輯器** 合而為一。

---

## 介面預覽

### 1. 依選單文字精簡與屏蔽（一鍵隱藏 WPS / 批量壓縮 / Git GUI 等）
將「**依選單文字隱藏**」與「**僅 Shift+右鍵顯示**」置於左側最前方，輸入關鍵字（支援以 `|` 分隔批次新增）即可精準屏蔽軟體動態產生的冗餘項目。

![RightClick Studio 依選單文字隱藏與右鍵精簡介面](assets/01b-hide-text.png)

### 2. 右鍵瘦身（18 個分類 + 底層無損開關）
掃描並無損開關檔案、資料夾、桌面、新增選單、傳送到、開啟方式、Win+X 等 14 個原生登錄檔分類與 4 項 Nilesoft 規則，支援一鍵定位程式。

![RightClick Studio 右鍵瘦身與 Windows 右鍵選單清理介面](assets/01-cleaner.png)

### 3. 快捷工具箱（開發 / 檔案 / 系統 / 前往目錄）
視覺化勾選開啟 PowerShell 7（可選系統管理員）、Git Bash、VS Code、複製完整路徑、計算 SHA256/MD5 雜湊、重啟檔案總管、一鍵熄屏與自訂常用目錄「前往」選單。

![RightClick Studio 快捷工具箱與常用目錄前往設定介面](assets/02-toolbox.png)

### 4. 條件動態選單（副檔名 / 位置 / 按鍵精靈）
透過精靈直覺設定 Nilesoft Shell 動態規則，支援依點擊位置、副檔名（壓縮檔/圖片/腳本/文件）與修飾鍵（Shift/Ctrl/Alt）及系統管理員權限按需顯示。

![RightClick Studio 條件動態選單規則精靈介面](assets/03-dynamic.png)

### 5. 外觀與即時右鍵選單預覽（14 套主題預設 / 取色器）
內建 **14 套主題預設**（含 Win11 毛玻璃、暗黑圓角、亞克力、淺色雲母，以及 **Catppuccin 4 風味、Tokyo Night、Nord、Dracula、Gruvbox Dark、Rosé Pine、One Dark** 4 色色板卡片），支援透明度、圓角、邊距、行距與 6 組取色器，右側常駐模擬**主選單 + 二級浮動子選單**即時效果。

![RightClick Studio 外觀主題與即時右鍵選單效果預覽介面](assets/04-theme-preview.png)

---

## 與 Nilesoft Shell 的搭配方式

[Nilesoft Shell](https://nilesoft.org/) 是一款強大的 Windows 右鍵選單美化與客製化框架，但官方沒有圖形化設定介面，外觀、隱藏規則與動態選單都必須手寫 `.nss` 腳本。

**RightClick Studio 補齊了它的圖形化介面，並與 Windows 原生系統管理無縫配合：**

| 功能模組 | 是否依賴 Nilesoft Shell | 工作原理與說明 |
| :--- | :--- | :--- |
| **14 個 Windows 原生分類**<br>(`檔案` / `資料夾` / `目錄` / `桌面` / `新增選單` / `傳送到` / `開啟方式` / `Win+X` 等) | ❌ **獨立可用** | 直接使用 Windows 原生登錄檔機制（`Shell Extensions\Blocked`、`LegacyDisable`、`NoOpenWith`、`ShellNew` ↔ `ShellNew-` 與檔案隱藏屬性）進行無損啟用/停用，**未安裝 Nilesoft Shell 亦可完整使用**。 |
| **系統項整理**<br>(`授與存取權` / `還原舊版` / `投放至裝置` / `列印` 等) | ✅ **配合 Nilesoft Shell** | 編譯產生 `modify(where=this.id==...)` 寫入 `imports\custom.nss`，支援「徹底隱藏 / 摺進更多選項 / 按住 Shift 才顯示」。 |
| **依文字隱藏 / Shift 才顯示 / 內建模組** | ✅ **配合 Nilesoft Shell** | 自動維護 `imports\custom.nss` 中的 `remove(find="...")`、`vis=key.shift()` 與 `shell.nss` 的內建模組匯入開關。 |
| **快捷工具箱與條件動態選單** | ✅ **配合 Nilesoft Shell** | 勾選即可於 `imports\custom.nss` 產生 PowerShell 7 / Git Bash / VS Code / 雜湊計算 / 一鍵息屏 / 常用目錄「前往」與依副檔名、按鍵觸發的動態選單。 |
| **外觀配色與即時預覽** | ✅ **配合 Nilesoft Shell** | 視覺化調整亞克力毛玻璃 / 雲母材質、透明度、圓角、邊距、行距、字型與 6 組取色器，直接編譯寫入 `imports\theme.nss`。 |

> **自動路徑偵測**：啟動時自動偵測 `C:\Program Files\Nilesoft Shell`、`C:\Program Files (x86)\Nilesoft Shell` 及 `%LOCALAPPDATA%\Nilesoft Shell`；點擊「儲存並套用」後自動備份上一版 `.nss` 設定並呼叫 `shell.exe -restart` 重新整理選單。

---

## 快速上手

### 1. 安裝 Nilesoft Shell（建議搭配，解鎖完整美化與動態選單）
可透過官方安裝程式或 `winget` 安裝：
```powershell
winget install --id Nilesoft.Shell --exact
```
*(若僅需清理/管理 Windows 原生右鍵選單擴充，可略過此步直接使用。)*

### 2. 下載並執行 RightClick Studio
1. 從 [Releases](../../releases) 下載 `RightClickStudio.exe`（單檔綠色版）。
2. 雙擊執行即可掃描目前系統右鍵與 Nilesoft Shell 設定。
3. 修改完成後點擊右下角 **「儲存並套用」**（僅在寫入系統登錄檔或 `Program Files` 時自動觸發一次系統管理員 UAC 確認）。

---

## 安全與備份機制

- **無損停用**：所有系統擴充停用皆採用 Windows 原生 `Shell Extensions\Blocked` 與 `LegacyDisable`，不刪除軟體原有登錄檔結構，隨時可切換還原。
- **自動備份與一鍵還原**：每次點擊「儲存並套用」前，自動備份目前的 `theme.nss`、`shell.nss`、`custom.nss` 至 `backup\` 目錄；點擊底欄 **「還原上次備份」** 即可一鍵回退。
- **安全移除**：刪除工具資料夾即可完整移除。

---

## 從原始碼編譯（零 SDK 依賴）

無需安裝 Visual Studio 或 .NET SDK，任何 Windows 10/11 電腦皆內建 `.NET Framework 4.x` 編譯器 `csc.exe`，執行根目錄腳本即可編譯：

```bat
build.bat
```

編譯產物位於 `dist\RightClickStudio.exe`。

---

## 常見問題 (FAQ)

### 不安裝 Nilesoft Shell 可以單獨使用嗎？
**可以。** 左側「檔案 / 資料夾 / 目錄 / 桌面 / 新增選單 / 傳送到 / 開啟方式 / Win+X」等 14 個 Windows 原生分類皆直接基於 Windows 登錄檔與系統目錄運作，未安裝 Nilesoft Shell 也能完整管理右鍵擴充。

### 與 ContextMenuManager / ShellExView 有何不同？
**ContextMenuManager / ShellExView** 專注於系統底層登錄檔開關；**RightClick Studio** 在保留底層無損管理的同時，進一步提供 **Nilesoft Shell 全功能視覺化介面**（14 套社群與系統主題、二級子選單即時預覽、依文字隱藏選單、條件動態規則精靈），且僅需一個約 `256 KB` 的單檔執行檔。

### 修改安全嗎？如何還原或移除？
- **無損開關**：停用擴充僅寫入 `Shell Extensions\Blocked` 或 `LegacyDisable`，不刪除軟體原有登錄檔機碼；
- **自動備份**：每次「儲存並套用」前皆自動備份 `.nss` 設定至 `backup\`，可一鍵「還原上次備份」；
- **綠色移除**：無安裝程式、無背景服務，直接刪除資料夾即可徹底移除。

---

## License

[MIT License](LICENSE)
