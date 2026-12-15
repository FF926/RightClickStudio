# RightClick Studio

[简体中文](README.md) | **English** | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md)

> **Native Windows 10/11 Context Menu Manager + Full-Featured Visual GUI for Nilesoft Shell**

A lightweight, single-file native **C# (.NET Framework 4.8 WPF)** utility (~`190 KB`):
- **Multi-language UI**: Supports **English, Simplified Chinese, Traditional Chinese, and Japanese**, automatically matching your Windows UI language on first launch with an instant top-bar switcher.
- **Zero runtime / SDK prerequisites**: Runs directly on Windows 10/11; compiles from source using the built-in `csc.exe` without installing Visual Studio or .NET SDK.
- **Zero background footprint**: Opens on demand and exits cleanly with zero resident background services or tray processes.
- **Seamless Nilesoft Shell integration**: Manages low-level Windows Registry shell extensions independently while compiling visual themes, system cleanup rules, and conditional dynamic menus for Nilesoft Shell.

---

## Screenshots

| Context Cleaner & SysOrganize | Quick Toolbox & "Go to" Menu |
| :---: | :---: |
| ![Cleaner](assets/01-cleaner.png) | ![Toolbox](assets/02-toolbox.png) |

| Conditional Dynamic Rules | Theme Studio & Live Preview |
| :---: | :---: |
| ![Dynamic Rules](assets/03-dynamic.png) | ![Theme Preview](assets/04-theme-preview.png) |

---

## How It Works with Nilesoft Shell

[Nilesoft Shell](https://nilesoft.org/) is a powerful Windows context menu customization engine, but it has no official GUI—all themes, hide rules, and dynamic entries require editing `.nss` scripts manually.

**RightClick Studio provides the visual studio layer while keeping native Windows management standalone:**

| Feature Area | Requires Nilesoft Shell? | How It Works |
| :--- | :--- | :--- |
| **14 Native Windows Scopes**<br>(`Files`, `Folders`, `Directory`, `Desktop`, `ShellNew`, `SendTo`, `OpenWith`, `Win+X`, etc.) | ❌ **Works Standalone** | Uses native Windows Registry mechanisms (`Shell Extensions\Blocked`, `LegacyDisable`, `NoOpenWith`, `ShellNew` ↔ `ShellNew-`, and Hidden file attributes) for lossless enable/disable. **Fully functional even without Nilesoft Shell.** |
| **System Menu Cleanup**<br>(`Give access to`, `Restore previous versions`, `Cast to Device`, `Print`, etc.) | ✅ **Via Nilesoft Shell** | Compiles `modify(where=this.id==...)` rules into `imports\custom.nss` to hide, move into "More", or show only on `Shift+Right-Click`. |
| **Hide by Label / Shift-Only / Built-in Modules** | ✅ **Via Nilesoft Shell** | Maintains `remove(find="...")`, `vis=key.shift()` rules in `imports\custom.nss`, and `import` toggles in `shell.nss`. |
| **Quick Toolbox & Conditional Dynamic Rules** | ✅ **Via Nilesoft Shell** | Generates menus for PowerShell 7 (Admin), Git Bash, VS Code, SHA256/MD5 hashing, display sleep, "Go to" shortcuts, and rules filtered by target, file extension, and modifier keys. |
| **Theme Studio & Live Preview** | ✅ **Via Nilesoft Shell** | Visually adjust Acrylic / Mica / Transparent effects, opacity, corner radius, padding, row spacing, typography, and 6 color pickers, compiling directly to `imports\theme.nss`. |

> **Auto-Detection**: Automatically checks `C:\Program Files\Nilesoft Shell`, `C:\Program Files (x86)\Nilesoft Shell`, and `%LOCALAPPDATA%\Nilesoft Shell` on startup. Clicking **Save & Apply** backs up existing `.nss` files and runs `shell.exe -restart` to reload changes immediately.

---

## Quick Start

### 1. Install Nilesoft Shell (Recommended for Themes & Dynamic Rules)
Install via official installer or `winget`:
```powershell
winget install --id Nilesoft.Shell --exact
```
*(Skip this step if you only want native Windows Registry context menu cleanup.)*

### 2. Download & Run RightClick Studio
1. Download `RightClickStudio.exe` from [Releases](../../releases) (portable single executable).
2. Double-click to scan your current Windows context menu and Nilesoft Shell configuration.
3. Click **Save & Apply** in the bottom-right corner (prompts once for UAC elevation only when writing to protected Registry keys or `Program Files`).

---

## Four Core Modules

### 1. Context Cleaner
- **System Menu Cleanup**: Set noisy built-in entries to `Keep Default`, `Hide Item`, `Move to 'More'`, or `Show on Shift`.
- **14 Native Scopes**: Inspect installed third-party Shell DLL extensions and static commands, locate binaries or copy registry paths, and toggle items cleanly.
- **Hide by Label / Shift Only**: Filter out dynamic software entries (e.g., WPS, Git GUI) by label keyword.
- **Built-in Modules**: Toggle `modify`, `terminal`, `file-manage`, `develop`, `goto`, and `taskbar` scripts.

### 2. Quick Toolbox
- **Dev & Terminals**: Open PowerShell 7 Here (with optional Admin toggle), Git Bash, Open with VS Code, Open with Notepad.
- **File Utilities**: Copy Full Path (unquoted), Copy File Name, Calculate SHA256 / MD5 hash.
- **System Quick Actions** (Desktop / Taskbar): Restart Explorer, Rebuild Icon Cache, Turn Off Display, Toggle Dark/Light Mode.
- **Quick "Go to" Submenu**: Toggle `AppData`, `hosts Dir`, `Startup`, `Temp`, `Downloads`, plus custom project folders.

### 3. Dynamic Rules Wizard
Combine target conditions visually:
- **Location**: Files / Folders / Background / Desktop / Taskbar
- **Extensions**: Quick presets for Archives, Images, Scripts (`.py/.ps1`), Documents, or custom extensions
- **Modifier Key**: Normal / `Shift` / `Ctrl` / `Alt`
- **Elevation**: Optional `admin=true`

### 4. Theme & Live Preview
- **4 One-Click Presets**: `Win11 Acrylic`, `Dark Rounded`, `Crystal Acrylic`, `Soft Light Mica`.
- **Fine Controls**: Backdrop effect (`Solid` / `Transparent` / `Acrylic` / `Mica`), opacity, frame & hover radius, frame/item padding, popup delay, shadow & icon toggles, font family/size, and 6 interactive color pickers.
- **Live Preview**: Real-time simulated context menu reflecting every parameter change.

---

## Safety & Backup

- **Lossless Toggling**: Native extensions use `Shell Extensions\Blocked` and `LegacyDisable`, preserving original registry keys so everything can be restored anytime.
- **Automatic Backups**: Before each save, `theme.nss`, `shell.nss`, and `custom.nss` are backed up to `backup\`. Click **Restore Last Backup** to revert.
- **Clean Removal**: Delete the folder to remove the app completely.

---

## Build from Source (Zero SDK Dependencies)

No Visual Studio or .NET SDK required. Run `build.bat` on any Windows 10/11 PC using the built-in `.NET Framework 4.x` compiler (`csc.exe`):

```bat
build.bat
```

Output binary: `dist\RightClickStudio.exe`.

### Project Layout
```text
RightClickStudio/
├── build.bat                 # Zero-SDK build script (uses built-in csc.exe)
├── LICENSE                   # MIT License
├── README.md                 # Simplified Chinese README
├── README.en.md              # English README
├── README.zh-TW.md           # Traditional Chinese README
├── README.ja.md              # Japanese README
└── src/
    ├── Models.cs             # Config & data models
    ├── Localization.cs       # Multi-language dictionary (zh-CN / en / zh-TW / ja)
    ├── RegistryScanner.cs    # Windows Registry & MUI string scanner
    ├── NilesoftEngine.cs     # JSON persistence, .nss compiler & elevated runner
    ├── Dialogs.cs            # Add-item, keyword & dynamic rule wizard dialogs
    ├── MainWindow.cs         # WPF UI, live theme preview & event wiring
    └── Program.cs            # Entry point & --apply / --restore / --self-test CLI
```

---

## License

[MIT License](LICENSE)
