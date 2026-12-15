# RightClick Studio

**简体中文** | [English](README.en.md) | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md)

[![Release](https://img.shields.io/github/v/release/FF926/RightClickStudio?label=Release&color=2D6CDF)](https://github.com/FF926/RightClickStudio/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6.svg)](https://github.com/FF926/RightClickStudio)
[![Stack](https://img.shields.io/badge/C%23-.NET%20Framework%204.8%20WPF-68217A.svg)](build.bat)
[![Zero Dependencies](https://img.shields.io/badge/Dependencies-Zero%20%2F%20Portable-2F6B4E.svg)](https://github.com/FF926/RightClickStudio/releases/latest)

> **Windows 10/11 右键菜单精简与清理工具 · 支持按文字关键词屏蔽插件菜单 · Nilesoft Shell 图形界面 (GUI)**

一个纯原生 **C# (.NET Framework 4.8 WPF)** 编写的轻量级绿色单文件工具（约 `256 KB`），无需安装任何运行库，专注解决 **Windows 右键菜单臃肿、第三方软件插件菜单难清理** 的痛点：
- **重点能力：深度精简右键菜单 & 按文字关键词屏蔽**：既支持从注册表底层无损关闭 14 类系统/软件扩展，也支持**按菜单文字精准屏蔽**第三方软件动态注入的菜单项（如 `WPS`、`金山文档`、`WPS 云文档`、`Git GUI`、`批量压缩` 等），以及一键隐藏/折叠「授予访问权限」「还原以前的版本」等系统冗余项；
- **4 种界面语言**：支持 **简体中文 / English / 繁體中文 / 日本語**，首次启动自动匹配系统语言，顶部可随时一键切换；
- **零运行环境依赖 & 零后台常驻**：Win10 / Win11 开箱即用，按需打开修改，关闭后不留任何后台进程；
- **双引擎协同**：把 **Windows 注册表无损禁用/管理** 与 **Nilesoft Shell 可视化主题（14 套预设）/ 动态规则编辑器** 合二为一。

---

## 界面预览

### 1. 按菜单文字精简与屏蔽（一键隐藏 WPS / 批量压缩 / Git GUI 等）
不用改注册表、不用手写 `.nss` 脚本——直接把「**按菜单文字隐藏**」和「**仅 Shift+右键显示**」置于左侧分类最前方，输入关键字（支持多个用 `|` 隔开，如 `WPS|金山文档|批量压缩|Git GUI`）即可精准屏蔽第三方软件生成的顽固菜单项，保留常用功能、彻底告别冗长右键菜单。

![RightClick Studio 按菜单文字隐藏与右键菜单精简界面](assets/01b-hide-text.png)

### 2. 右键瘦身（18 个分类 + 底层无损开关）
扫描并无损开关文件、文件夹、桌面、新建菜单、发送到、打开方式、Win+X 等 14 个原生注册表分类与 4 项 Nilesoft 规则，支持一键定位 DLL/EXE 与系统项折叠。

![RightClick Studio 右键瘦身与 Windows 右键菜单清理界面](assets/01-cleaner.png)

### 3. 快捷工具箱（开发 / 文件 / 系统 / 前往目录）
可视化一键开启 PowerShell 7（支持默认管理员）、Git Bash、VS Code、复制完整路径、计算 SHA256/MD5 哈希、重启资源管理器、一键熄屏及自定义常用跳转目录。

![RightClick Studio 快捷工具箱与常用目录前往配置界面](assets/02-toolbox.png)

### 4. 条件动态菜单（后缀 / 位置 / 按键向导）
通过向导直观配置 Nilesoft Shell 动态规则，支持按右键目标位置、文件扩展名（压缩包/图片/脚本/文档）与修饰键（Shift/Ctrl/Alt）及管理员权限按需弹出。

![RightClick Studio 条件动态菜单规则向导界面](assets/03-dynamic.png)

### 5. 外观与实时右键菜单预览（14 套主题预设 / 取色器）
内置 **14 套主题预设**（含 Win11 毛玻璃、暗黑圆角、亚克力、浅色云母，以及 **Catppuccin 4 风味、Tokyo Night、Nord、Dracula、Gruvbox Dark、Rosé Pine、One Dark** 4 色色板卡片），支持透明度、圆角、边距、行距与 6 组颜色拾取器，右侧常驻模拟**主菜单 + 二级浮动子菜单**的实时渲染效果。

![RightClick Studio 外观主题与实时右键菜单效果预览界面](assets/04-theme-preview.png)

---

## 与 Nilesoft Shell 的配合说明

[Nilesoft Shell](https://nilesoft.org/) 是一款极其强大的 Windows 右键菜单美化与定制框架，但官方没有图形化设置界面，所有外观、隐藏规则、动态菜单都需要手写 `.nss` 脚本。

**RightClick Studio 正好补齐了它的图形界面，并与 Windows 原生系统管理无缝配合：**

| 功能模块 | 是否依赖 Nilesoft Shell | 工作原理与说明 |
| :--- | :--- | :--- |
| **14 个 Windows 原生分类**<br>(`文件` / `文件夹` / `目录` / `桌面` / `新建菜单` / `发送到` / `打开方式` / `Win+X` 等) | ❌ **独立可用** | 直接使用 Windows 原生注册表机制（`Shell Extensions\Blocked`、`LegacyDisable`、`NoOpenWith`、`ShellNew` ↔ `ShellNew-` 及文件隐藏属性）从底层禁用或恢复，**即使不装 Nilesoft Shell 也能完整使用**。 |
| **系统项整理**<br>(`授予访问权限` / `还原以前的版本` / `投屏` / `打印` 等) | ✅ **配合 Nilesoft Shell** | 编译生成 `modify(where=this.id==... ...)` 写入 `imports\custom.nss`，支持「彻底隐藏 / 折进更多选项 / 按住 Shift 才显示」。 |
| **按文字隐藏 / Shift 才显示 / 内置模块** | ✅ **配合 Nilesoft Shell** | 自动维护 `imports\custom.nss` 中的 `remove(find="...")`、`vis=key.shift()` 以及 `shell.nss` 的内置模块导入开关。 |
| **快捷工具箱 & 条件动态菜单** | ✅ **配合 Nilesoft Shell** | 勾选即可在 `imports\custom.nss` 生成 PowerShell 7 / Git Bash / VS Code / 哈希计算 / 一键熄屏 / 常用目录「前往」与按后缀名、按键触发的动态菜单。 |
| **外观配色 & 实时预览** | ✅ **配合 Nilesoft Shell** | 可视化调节亚克力毛玻璃 / 云母材质、透明度、圆角、边距、行距、字体与 6 色取色器，直接编译写入 `imports\theme.nss`。 |

> **自动路径检测**：启动时会自动检测 `C:\Program Files\Nilesoft Shell`、`C:\Program Files (x86)\Nilesoft Shell` 及 `%LOCALAPPDATA%\Nilesoft Shell`；点击「保存并应用」后自动备份上一版 `.nss` 配置并调用 `shell.exe -restart` 刷新菜单。

---

## 快速上手

### 1. 安装 Nilesoft Shell（推荐搭配，解锁完整美化和动态菜单）
可通过官方安装包或 `winget` 安装：
```powershell
winget install --id Nilesoft.Shell --exact
```
*(若仅需清理/管理 Windows 原生右键菜单扩展，可跳过此步直接使用。)*

### 2. 下载并运行 RightClick Studio
1. 从 [Releases](../../releases) 下载 `RightClickStudio.exe`（单文件绿色版，可放在任意目录，建议放在 `C:\App\Tools\RightClickStudio\`）。
2. 双击运行即可读取当前系统右键与 Nilesoft Shell 配置。
3. 修改完成后，点击右下角 **「保存并应用」**（涉及系统注册表或 `Program Files` 写入时会自动请求一次管理员 UAC 确认）。

---

## 四大核心功能区

### 1. 右键瘦身（减法与底层控制）
- **系统项整理**：一键将常见系统冗余项设为 `默认显示`、`彻底隐藏`、`折进「更多选项」` 或 `按住 Shift 才显示`。
- **14 个系统原生分类**：快速扫描本机已注册的软件 DLL 扩展（如 WPS、Bandizip、Git 等）与静态命令，提供 **定位文件/复制路径** 与 **滑动开关**。
- **按文字隐藏 / Shift 才显示**：逐行增删关键字，轻松隐藏第三方软件插件动态生成的子菜单（如 WPS「批量压缩」等）。
- **内置模块**：一键开关 `modify`、`terminal`、`file-manage`、`develop`、`goto`、`taskbar` 六大内置模块。

### 2. 快捷工具箱（常用功能一键启用）
- **开发与终端**：在此处打开 PowerShell 7（可选默认管理员身份）、Git Bash、用 VS Code 打开、用记事本打开。
- **文件处理**：复制完整文件路径、仅复制文件名、计算 SHA256 / MD5 哈希。
- **系统一键操作**（仅在桌面/任务栏右键出现）：重启资源管理器、刷新图标缓存、立即关闭显示器（熄屏）、切换 Windows 深色/浅色模式。
- **常用目录「前往」**：快速勾选 `AppData`、`hosts 目录`、`开机启动项`、`Temp`、`下载目录`，并支持添加任意自定义工作目录。

### 3. 条件动态菜单（向导式配置）
通过向导直接构建 Nilesoft 条件规则，支持按以下维度组合触发：
- **出现位置**：文件 / 文件夹 / 空白背景 / 桌面 / 任务栏
- **文件后缀过滤**：内置 `压缩包`、`图片`、`脚本 (.py/.ps1)`、`文档` 一键预设标签
- **按键修饰**：`普通右键` / `按住 Shift` / `按住 Ctrl` / `按住 Alt`
- **提权运行**：勾选即附加 `admin=true`

### 4. 外观与预览（实时所见即所得）
- **14 套一键预设主题（含 4 色色板卡片）**：包含 `Win11 原生毛玻璃`、`极简暗黑圆角`、`高透亚克力`、`柔和浅色云母`，以及 `Catppuccin (Mocha / Macchiato / Frappé / Latte)`、`Tokyo Night`、`Nord`、`Dracula`、`Gruvbox Dark`、`Rosé Pine`、`One Dark`。
- **精细参数与取色器**：材质（Acrylic / Mica / 透明 / 纯色）、透明度滑块、外框与悬停圆角、外框边距、条目行距、弹出延迟、阴影与图标开关、字体名称/大小，以及 6 个点击取色器。
- **常驻一级 + 二级子菜单实时预览**：右侧固定模拟桌面渐变背景，同步呈现主菜单与展开的二级子菜单圆角、透明度、配色、分割线与投影效果。

---

## 安全与备份机制

- **无损禁用**：所有系统扩展禁用均使用 Windows 原生 `Shell Extensions\Blocked` 与 `LegacyDisable`，不删除软件自身注册表结构，随时可拨回恢复。
- **自动备份与一键还原**：每次点击「保存并应用」前，自动将当前的 `theme.nss`、`shell.nss`、`custom.nss` 备份至程序同级 `backup\` 目录；底栏点击 **「恢复上次备份」** 可一键回退。
- **安全卸载**：删除本工具所在文件夹即可，已生效的右键配置不受影响；若卸载 Nilesoft Shell，则自动恢复 Windows 原生右键菜单（通过系统原生分类禁用的底层项保持原状态，卸载前拨回即可恢复）。

---

## 从源码编译（零 SDK 依赖）

无需安装 Visual Studio 或 .NET SDK，任何 Windows 10/11 电脑均自带 `.NET Framework 4.x` 编译器 `csc.exe`，直接双击或运行根目录脚本即可编译：

```bat
build.bat
```

编译产物位于 `dist\RightClickStudio.exe`。

### 目录结构
```text
RightClickStudio/
├── build.bat                 # 一键编译脚本（调用系统自带 csc.exe）
├── LICENSE                   # MIT 开源协议
├── README.md
└── src/
    ├── Models.cs             # 配置与数据结构定义
    ├── Localization.cs       # 多语言本地化字典 (zh-CN / en / zh-TW / ja)
    ├── ThemePresets.cs       # 14 套社区与系统主题预设及 4 色色板定义
    ├── RegistryScanner.cs    # Windows 注册表与资源字符串扫描器
    ├── NilesoftEngine.cs     # JSON 持久化、.nss 编译器与提权执行引擎
    ├── Dialogs.cs            # 新建菜单、关键词与动态规则向导弹窗
    ├── MainWindow.cs         # WPF 主界面、实时预览与事件逻辑
    └── Program.cs            # 入口与 --apply / --restore / --self-test 路由
```

---

## 常见问题 (FAQ)

### 不安装 Nilesoft Shell 可以单独使用吗？
**可以。** 左侧「文件 / 文件夹 / 目录 / 桌面 / 新建菜单 / 发送到 / 打开方式 / Win+X」等 14 个 Windows 原生分类均直接基于 Windows 注册表与系统目录工作，不依赖 Nilesoft Shell 即可完整清理与管理右键扩展。

### 和 ContextMenuManager / ShellExView 有什么区别？
- **ContextMenuManager / ShellExView** 专注于系统底层注册表扩展开关；
- **RightClick Studio** 在保留底层无损注册表管理的基础上，额外集成了 **Nilesoft Shell 全功能图形界面**：支持 Win11 亚克力/云母及 Catppuccin 等 14 套社区主题实时预览、按文字屏蔽顽固菜单（如 WPS/云文档插件）、按文件后缀/Shift 键触发的条件动态菜单，且仅一个约 `256 KB` 的原生单文件 EXE。

### 修改安全吗？如何恢复默认或卸载？
- **无损机制**：禁用系统扩展仅写入 `Shell Extensions\Blocked` 或 `LegacyDisable`，不删除软件原有注册表结构；
- **自动备份**：每次点击「保存并应用」前会自动备份 `theme.nss`、`shell.nss`、`custom.nss` 至 `backup\`，随时可点击底栏「恢复上次备份」一键还原；
- **绿色卸载**：本软件零安装、零服务、零后台进程，直接删除工具文件夹即可彻底卸载。

---

## License

[MIT License](LICENSE)
