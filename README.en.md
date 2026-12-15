# RightClick Studio

[简体中文](README.md) | **English** | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md)

[![Release](https://img.shields.io/github/v/release/FF926/RightClickStudio?label=Release&color=2D6CDF)](https://github.com/FF926/RightClickStudio/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6.svg)](https://github.com/FF926/RightClickStudio)
[![Stack](https://img.shields.io/badge/C%23-.NET%20Framework%204.8%20WPF-68217A.svg)](build.bat)
[![Zero Dependencies](https://img.shields.io/badge/Dependencies-Zero%20%2F%20Portable-2F6B4E.svg)](https://github.com/FF926/RightClickStudio/releases/latest)

> **Windows 10/11 Context Menu Cleaner & Trimmer · Hide Menu Items by Label Text · Visual GUI for Nilesoft Shell**

A portable, single-file native **C# (.NET Framework 4.8 WPF)** utility (~`256 KB`) built to tame bloated Windows right-click menus—combining lossless Windows Registry management with keyword-based menu trimming and visual Nilesoft Shell customization:
- **Core Focus: Context Menu Trimming & Hide-by-Text**: Losslessly disable 14 native Registry scopes **and** filter out stubborn dynamic plugin entries by label keyword (e.g., `WPS`, `Git GUI`, `Batch Compress`)—or tuck low-frequency items behind `Shift+Right-Click` without deleting anything.
- **Multi-language UI**: Supports **English, Simplified Chinese, Traditional Chinese, and Japanese**, automatically matching your Windows UI language on first launch with an instant top-bar switcher.
- **Zero dependencies & zero background footprint**: Runs out of the box on Windows 10/11 and exits cleanly with zero resident processes.
- **Dual-engine workflow**: Pairs native Windows Registry Shell Extension toggling with a visual Nilesoft Shell Theme Studio (**14 presets**) & Dynamic Rule builder.

---

## Screenshots

### 1. Hide & Trim by Menu Label Text (e.g. WPS, Git GUI, Batch Compress)
Placed right at the top of the cleaner sidebar alongside **System Menu Cleanup** and **Show on Shift+Right-Click**—add keywords (supports `|` batch input) to remove noisy plugin submenus cleanly without hunting through registry CLSIDs.

![RightClick Studio Hide by Menu Label Text and Context Menu Trimmer](assets/01b-hide-text.png)

### 2. Context Cleaner (18 Categories + Lossless Toggles)
Scan and cleanly toggle 14 native Windows Registry scopes (Files, Folders, Directory, Desktop, ShellNew, SendTo, OpenWith, Win+X) alongside Nilesoft cleanup rules and binary/registry locators.

![RightClick Studio Context Cleaner and Windows Right-Click Shell Extension Manager](assets/01-cleaner.png)

### 3. Quick Toolbox (Dev / File / System / "Go to" Folders)
Enable PowerShell 7 (optional Admin), Git Bash, VS Code, Copy Full Path, SHA256/MD5 hashing, Restart Explorer, Display Sleep, Dark/Light mode toggle, and custom "Go to" folder shortcuts with checkboxes.

![RightClick Studio Quick Toolbox and Go To Folder Shortcuts](assets/02-toolbox.png)

### 4. Conditional Dynamic Rules Wizard (Target / Extension / Key Modifier)
Visually build Nilesoft Shell rules triggered by click target (File, Folder, Background, Desktop, Taskbar), file extensions (Archives, Images, Scripts, Docs), modifier keys (`Shift`, `Ctrl`, `Alt`), and elevation (`admin=true`).

![RightClick Studio Conditional Dynamic Context Menu Rules Wizard](assets/03-dynamic.png)

### 5. Theme Studio & Live 2-Level Context Menu Preview (14 Theme Presets / Color Pickers)
Choose from **14 ready theme presets with 4-color swatch cards** (*Win11 Acrylic*, *Dark Rounded*, *Crystal Acrylic*, *Soft Light Mica*, **Catppuccin Mocha/Macchiato/Frappé/Latte**, **Tokyo Night**, **Nord**, **Dracula**, **Gruvbox Dark**, **Rosé Pine**, and **One Dark**) or fine-tune backdrop, opacity, radius, padding, typography, and 6 color pickers with a sticky **primary + 2nd-level submenu live preview**.

![RightClick Studio Theme Studio and Live Context Menu Preview](assets/04-theme-preview.png)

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

### 4. Theme & Live 2-Level Preview
- **14 Swatch Theme Presets**: `Win11 Acrylic`, `Dark Rounded`, `Crystal Acrylic`, `Soft Light Mica`, `Catppuccin (Mocha / Macchiato / Frappé / Latte)`, `Tokyo Night`, `Nord`, `Dracula`, `Gruvbox Dark`, `Rosé Pine`, and `One Dark`.
- **Fine Controls**: Backdrop effect (`Solid` / `Transparent` / `Acrylic` / `Mica`), opacity, frame & hover radius, frame/item padding, popup delay, shadow & icon toggles, font family/size, and 6 interactive color pickers.
- **Sticky 2-Level Submenu Preview**: Real-time simulated primary menu + floating submenu reflecting every parameter change.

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
    ├── ThemePresets.cs       # 14 community & system theme presets with swatches
    ├── RegistryScanner.cs    # Windows Registry & MUI string scanner
    ├── NilesoftEngine.cs     # JSON persistence, .nss compiler & elevated runner
    ├── Dialogs.cs            # Add-item, keyword & dynamic rule wizard dialogs
    ├── MainWindow.cs         # WPF UI, live theme preview & event wiring
    └── Program.cs            # Entry point & --apply / --restore / --self-test CLI
```

---

## FAQ

### Can I use RightClick Studio without installing Nilesoft Shell?
**Yes.** All 14 native Windows Registry categories (`Files`, `Folders`, `Directory`, `Desktop`, `ShellNew`, `SendTo`, `OpenWith`, `Win+X`, etc.) work completely standalone without Nilesoft Shell.

### How is this different from ContextMenuManager or ShellExView?
Tools like **ContextMenuManager** and **ShellExView** focus strictly on registry extension toggling. **RightClick Studio** provides lossless Windows Registry cleanup **plus** a full visual GUI for **Nilesoft Shell**—covering 14 community/system themes (including Catppuccin, Tokyo Night, Nord, Dracula) with 2-level live preview, label-based item hiding, and conditional dynamic rules—in one ~`256 KB` single-file executable.

### Is it safe, reversible, and easy to uninstall?
- **Lossless registry toggles**: Disabled items use standard Windows `Shell Extensions\Blocked` and `LegacyDisable` flags instead of deleting third-party registry keys.
- **Automatic `.nss` backups**: Before every save, `theme.nss`, `shell.nss`, and `custom.nss` are backed up to `backup\`, and **Restore Last Backup** reverts changes in one click.
- **Portable removal**: Zero installer, zero services—simply delete the folder to remove the app completely.

---

## License

[MIT License](LICENSE)
