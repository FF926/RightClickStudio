# RightClick Studio

[简体中文](README.md) | [English](README.en.md) | **繁體中文** | [日本語](README.ja.md)

> **Windows 10/11 右鍵選單原生管理 + Nilesoft Shell 全功能視覺化設定中心**

一個純原生 **C# (.NET Framework 4.8 WPF)** 編寫的輕量級單檔工具（約 `190 KB`）：
- **支援四種介面語言**：內建 **简体中文 / English / 繁體中文 / 日本語**，首次啟動自動依 Windows 系統語系切換，亦可於頂欄即時切換；
- **零執行期依賴**：無需安裝 .NET SDK / Python / WebView2，Windows 10/11 開箱即用；
- **零背景常駐**：按需開啟、設定完成即可關閉，無任何背景常駐程序；
- **完美配合 Nilesoft Shell**：既可獨立執行 Windows 原生右鍵瘦身，也能將視覺化參數直接編譯寫入 Nilesoft Shell 設定檔並即時套用。

---

## 介面預覽

| 右鍵瘦身與系統項整理 | 快捷工具箱與常用目錄「前往」 |
| :---: | :---: |
| ![右鍵瘦身](assets/01-cleaner.png) | ![快捷工具箱](assets/02-toolbox.png) |

| 條件動態選單精靈 | 外觀設定與即時右鍵選單預覽 |
| :---: | :---: |
| ![條件動態選單](assets/03-dynamic.png) | ![外觀與預覽](assets/04-theme-preview.png) |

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

## License

[MIT License](LICENSE)
