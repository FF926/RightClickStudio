using System;
using System.Collections.Generic;
using System.Globalization;

namespace RightClickStudio
{
    public static class I18n
    {
        public const string LangZhCN = "zh-CN";
        public const string LangEn = "en";
        public const string LangZhTW = "zh-TW";
        public const string LangJa = "ja";

        private static readonly Dictionary<string, string> _zhCN = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> _en = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> _zhTW = new Dictionary<string, string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, string> _ja = new Dictionary<string, string>(StringComparer.Ordinal);

        private static string _currentLang;

        static I18n()
        {
            InitStrings();
            _currentLang = DetectDefaultLang();
        }

        public static string CurrentLang
        {
            get { return _currentLang; }
        }

        public static string NormalizeLang(string lang)
        {
            if (string.IsNullOrWhiteSpace(lang)) return DetectDefaultLang();
            string s = lang.Trim();
            if (string.Equals(s, LangZhCN, StringComparison.OrdinalIgnoreCase)) return LangZhCN;
            if (string.Equals(s, LangEn, StringComparison.OrdinalIgnoreCase)) return LangEn;
            if (string.Equals(s, LangZhTW, StringComparison.OrdinalIgnoreCase)) return LangZhTW;
            if (string.Equals(s, LangJa, StringComparison.OrdinalIgnoreCase)) return LangJa;
            return DetectDefaultLang();
        }

        public static string DetectDefaultLang()
        {
            try
            {
                string name = CultureInfo.CurrentUICulture.Name;
                if (name.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase) ||
                    name.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase) ||
                    name.StartsWith("zh-MO", StringComparison.OrdinalIgnoreCase) ||
                    name.IndexOf("Hant", StringComparison.OrdinalIgnoreCase) >= 0)
                    return LangZhTW;
                if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
                    return LangZhCN;
                if (name.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
                    return LangJa;
            }
            catch { }
            return LangEn;
        }

        public static void SetLang(string lang)
        {
            _currentLang = NormalizeLang(lang);
        }

        public static string T(string key)
        {
            return T(key, key);
        }

        public static string T(string key, string fallback)
        {
            if (string.IsNullOrEmpty(key)) return fallback;
            Dictionary<string, string> dict = _en;
            if (_currentLang == LangZhCN) dict = _zhCN;
            else if (_currentLang == LangZhTW) dict = _zhTW;
            else if (_currentLang == LangJa) dict = _ja;

            string val;
            if (dict.TryGetValue(key, out val)) return val;
            if (_en.TryGetValue(key, out val)) return val;
            if (_zhCN.TryGetValue(key, out val)) return val;
            return fallback;
        }

        public static string F(string key, params object[] args)
        {
            string fmt = T(key);
            try { return string.Format(fmt, args); }
            catch { return fmt; }
        }

        private static void R(string key, string zhCN, string en, string zhTW, string ja)
        {
            _zhCN[key] = zhCN;
            _en[key] = en;
            _zhTW[key] = zhTW;
            _ja[key] = ja;
        }

        private static void InitStrings()
        {
            // App & Top Nav
            R("app.title",
                "RightClick Studio · 右键菜单 & Nilesoft 全能可视化控制台",
                "RightClick Studio · Context Menu & Nilesoft Visual Studio",
                "RightClick Studio · 右鍵選單 & Nilesoft 全能視覺化控制台",
                "RightClick Studio · 右クリックメニュー & Nilesoft 統合設定ツール");
            R("nav.context", "右键瘦身", "Context Cleaner", "右鍵瘦身", "メニュー整理");
            R("nav.toolbox", "快捷工具箱", "Quick Toolbox", "快捷工具箱", "クイックツール");
            R("nav.dynamic", "条件动态菜单", "Dynamic Rules", "條件動態選單", "動的メニュー");
            R("nav.theme", "外观与预览", "Theme & Preview", "外觀與預覽", "外観とプレビュー");
            R("nav.refresh", "刷新", "Refresh", "重新整理", "更新");
            R("nav.subtitle",
                "纯原生 C# 单文件 · 按需打开，关闭后零后台进程",
                "Native C# single-file · On-demand, zero background processes",
                "純原生 C# 單檔 · 按需開啟，關閉後零背景程序",
                "ネイティブ C# 単一ファイル · 終了後バックグラウンド常駐ゼロ");

            // Categories
            R("cat.SysOrganize", "系统菜单精简与折叠", "System Menu Cleanup", "系統選單精簡與摺疊", "システム項目の整理");
            R("cat.File", "文件 (*)", "Files (*)", "檔案 (*)", "ファイル (*)");
            R("cat.Directory", "文件夹 (Directory)", "Folders (Directory)", "資料夾 (Directory)", "フォルダー (Directory)");
            R("cat.Background", "文件夹空白处", "Folder Background", "資料夾空白處", "フォルダー背景");
            R("cat.Desktop", "桌面空白处", "Desktop Background", "桌面空白處", "デスクトップ背景");
            R("cat.Drive", "磁盘分区 (Drive)", "Drives (Drive)", "磁碟分割區 (Drive)", "ドライブ (Drive)");
            R("cat.AllObjects", "所有文件系统对象", "All FS Objects", "所有檔案系統物件", "すべての対象");
            R("cat.ThisPC", "此电脑 (This PC)", "This PC", "本機 (This PC)", "PC (This PC)");
            R("cat.RecycleBin", "回收站", "Recycle Bin", "資源回收筒", "ごみ箱");
            R("cat.ShellNew", "新建菜单 (ShellNew)", "New Menu (ShellNew)", "新增選單 (ShellNew)", "新規作成 (ShellNew)");
            R("cat.SendTo", "发送到 (SendTo)", "Send To (SendTo)", "傳送到 (SendTo)", "送る (SendTo)");
            R("cat.OpenWith", "打开方式 (OpenWith)", "Open With (OpenWith)", "開啟方式 (OpenWith)", "プログラムから開く");
            R("cat.WinX", "Win+X 快捷菜单", "Win+X Menu", "Win+X 快捷選單", "Win+X メニュー");
            R("cat.HideText", "按菜单文字隐藏", "Hide by Label Text", "依選單文字隱藏", "ラベル名で非表示");
            R("cat.ShiftOnly", "仅 Shift+右键显示", "Show on Shift+Right-Click", "僅 Shift+右鍵顯示", "Shift+右クリック時のみ表示");
            R("cat.BuiltinMods", "Nilesoft 官方内置模块", "Nilesoft Built-in Modules", "Nilesoft 官方內建模組", "Nilesoft 標準モジュール");

            // Category Subtitles
            R("cat.sub.reg",
                "{0} — 从 Windows 注册表 / Shell 扩展实时读取，切换立即标红待保存",
                "{0} — Read live from Windows Registry / Shell extensions (pending changes are highlighted)",
                "{0} — 從 Windows 登錄檔 / Shell 擴充即時讀取，切換立即標記待儲存",
                "{0} — Windows レジストリ / Shell 拡張からリアルタイム読込（未保存の変更は強調表示）");
            R("cat.sub.sysorg",
                "控制 Windows 系统原生项的隐藏或归类折叠（由 Nilesoft modify.nss 接管，不破坏系统注册表）",
                "Hide or fold built-in Windows items via Nilesoft modify.nss without modifying the system registry",
                "控制 Windows 系統原生項的隱藏或歸類摺疊（由 Nilesoft modify.nss 接管，不破壞系統登錄檔）",
                "Windows 標準項目の非表示や折りたたみ（レジストリを壊さず modify.nss で制御）");
            R("cat.sub.hidetext",
                "通过 Nilesoft Shell 的 remove 规则按文字关键字屏蔽软件菜单（如：WPS、金山文档、Git GUI）",
                "Hide noisy software menu items by label keyword via Nilesoft remove rules (e.g. WPS, Git GUI)",
                "透過 Nilesoft Shell 的 remove 規則依文字關鍵字屏蔽軟體選單（如：WPS、Git GUI）",
                "Nilesoft の remove ルールでメニュー文字列をキーワード非表示（例: WPS, Git GUI）");
            R("cat.sub.shiftonly",
                "为低频项目自动加上 keys=\"shift\" 条件，平时保持极简，按住 Shift+右键才展开",
                "Add keys=\"shift\" condition to low-frequency items so they only appear when holding Shift",
                "為低頻項目自動加上 keys=\"shift\" 條件，平時保持極簡，按住 Shift+右鍵才展開",
                "低頻度項目に keys=\"shift\" を付与し、普段は隠し Shift+右クリック時のみ表示");
            R("cat.sub.builtin",
                "控制 Nilesoft Shell 官方内置功能模块的开启与关闭",
                "Enable or disable Nilesoft Shell built-in script modules",
                "控制 Nilesoft Shell 官方內建功能模組的開啟與關閉",
                "Nilesoft Shell 標準内蔵モジュールの有効 / 無効を切り替え");

            // Search & List Toolbar
            R("search.tooltip",
                "搜索名称 / 注册表路径 / CLSID",
                "Search name / registry path / CLSID",
                "搜尋名稱 / 登錄檔路徑 / CLSID",
                "名前 / レジストリパス / CLSID で検索");
            R("search.placeholder",
                "搜索名称、路径或 CLSID...",
                "Search name, path or CLSID...",
                "搜尋名稱、路徑或 CLSID...",
                "名前・パス・CLSID を検索...");
            R("btn.new_item", "+ 新建菜单项", "+ New Menu Item", "+ 新增選單項", "+ 新規項目追加");
            R("btn.add_rule", "+ 添加规则", "+ Add Rule", "+ 新增規則", "+ ルール追加");
            R("btn.add_keyword", "+ 添加关键词", "+ Add Keyword", "+ 新增關鍵詞", "+ キーワード追加");
            R("btn.add_shiftonly", "+ 添加 Shift 规则", "+ Add Shift Rule", "+ 新增 Shift 規則", "+ Shift ルール追加");
            R("btn.locate", "定位", "Locate", "定位", "場所を開く");
            R("btn.delete", "删除", "Delete", "刪除", "削除");
            R("status.sysorg",
                "一键整理系统默认冗余项（隐藏 / 折叠进更多选项 / 按住 Shift 才显示）",
                "Organize built-in Windows context items (Hide / Move to More / Show on Shift)",
                "一鍵整理系統預設冗餘項（隱藏 / 摺疊進更多選項 / 按住 Shift 才顯示）",
                "Windows 標準の冗長項目を整理（非表示 / その他へ格納 / Shift 時のみ表示）");
            R("status.builtin",
                "控制 Nilesoft Shell 官方内置功能模块的开启与关闭",
                "Enable or disable Nilesoft Shell built-in script modules",
                "控制 Nilesoft Shell 官方內建功能模組的開啟與關閉",
                "Nilesoft Shell 標準内蔵モジュールの有効 / 無効を切り替え");
            R("status.hidetext",
                "分类「按文字隐藏」共 {0} 条关键词",
                "Hide by Text: {0} keyword(s)",
                "分類「依文字隱藏」共 {0} 條關鍵詞",
                "「文字で非表示」: {0} 件のキーワード");
            R("status.shiftonly",
                "分类「Shift才显示」共 {0} 条规则（平时隐藏，按住 Shift 右键才显示）",
                "Shift Only: {0} rule(s) (hidden normally, shown when holding Shift)",
                "分類「按 Shift 才顯示」共 {0} 條規則（平時隱藏，按住 Shift 右鍵才顯示）",
                "「Shift 時のみ表示」: {0} 件のルール（通常は非表示、Shift+右クリック時のみ表示）");
            R("status.cat_count",
                "分类「{0}」共扫描到 {1} 项",
                "Category '{0}': {1} item(s) found",
                "分類「{0}」共掃描到 {1} 項",
                "カテゴリ「{0}」: {1} 件を検出");
            R("status.sysorg_id", "Nilesoft 系统项标识符: {0}", "Nilesoft System Item ID: {0}", "Nilesoft 系統項識別碼: {0}", "Nilesoft システム項目 ID: {0}");
            R("status.removed_pending", "已移除「{0}」(点击「保存并应用」生效)", "Removed '{0}' (click 'Save & Apply' to take effect)", "已移除「{0}」(點擊「儲存並套用」生效)", "「{0}」を削除しました（「保存して適用」で反映）");
            R("status.copied_path", "已复制路径: {0}", "Copied path: {0}", "已複製路徑: {0}", "パスをコピーしました: {0}");
            R("status.queued_new", "已加入待新建队列: {0} (点击「保存并应用」生效)", "Queued new item: {0} (click 'Save & Apply' to take effect)", "已加入待新增佇列: {0} (點擊「儲存並套用」生效)", "新規作成キューに追加: {0}（「保存して適用」で反映）");
            R("status.default_hint", "悬停或点击某一项可查看其对应的程序/注册表路径", "Hover or click an item to inspect its executable / registry path", "懸停或點擊項目可檢視對應的程式/登錄檔路徑", "項目にカーソルを合わせるとプログラム/レジストリパスを表示します");
            R("lbl.empty_list", "当前分类下没有匹配的项目", "No matching items in this category", "目前分類下沒有相符的項目", "このカテゴリに一致する項目はありません");
            R("lbl.empty_rules",
                "暂无规则，可点击右上方按钮添加（如：WPS、金山文档、批量压缩）",
                "No rules yet. Click the button above to add (e.g. WPS, Git GUI).",
                "暫無規則，可點擊右上方按鈕新增（如：WPS、Git GUI）",
                "ルールがありません。上のボタンから追加できます（例: WPS, Git GUI）");
            R("lbl.list_count", "共 {0} 项", "{0} item(s)", "共 {0} 項", "全 {0} 件");

            // Badges
            R("badge.pending", "待保存: {0} 项更改", "Unsaved: {0} change(s)", "待儲存: {0} 項變更", "未保存: {0} 件の変更");
            R("badge.saved", "所有更改已同步", "All changes saved", "所有變更已同步", "すべての変更を保存済み");
            R("badge.nilesoft_dir", "Nilesoft: {0}", "Nilesoft: {0}", "Nilesoft: {0}", "Nilesoft: {0}");
            R("badge.nilesoft_none", "未检测到 Nilesoft 目录（仅原生管理）", "Nilesoft not found (Native mode only)", "未偵測到 Nilesoft 目錄（僅原生管理）", "Nilesoft 未検出（ネイティブ管理のみ）");

            // Item Tags & States
            R("tag.static", "[静态菜单]", "[Static]", "[靜態選單]", "[静的メニュー]");
            R("tag.dll", "[DLL扩展]", "[Shell DLL]", "[DLL擴充]", "[Shell DLL]");
            R("tag.uwp", "[UWP应用]", "[UWP App]", "[UWP應用]", "[UWPアプリ]");
            R("tag.shellnew", "[新建]", "[New]", "[新增]", "[新規]");
            R("tag.sendto", "[发送到]", "[SendTo]", "[傳送到]", "[送る]");
            R("tag.openwith", "[打开方式]", "[OpenWith]", "[開啟方式]", "[関連付け]");
            R("tag.hidetext", "[按文字隐藏]", "[Hide by Text]", "[依文字隱藏]", "[文字で非表示]");
            R("tag.shiftonly", "[按住 Shift 才显示]", "[Shift Only]", "[按住 Shift 才顯示]", "[Shift 時のみ]");
            R("tag.winx", "[Win+X]", "[Win+X]", "[Win+X]", "[Win+X]");
            R("tag.sys", "[系统]", "[System]", "[系統]", "[システム]");
            R("tag.user", "[用户]", "[User]", "[使用者]", "[ユーザー]");
            R("tag.builtin", "[内置模块]", "[Built-in]", "[內建模組]", "[標準モジュール]");
            R("item.enabled", "已启用", "Enabled", "已啟用", "有効");
            R("item.disabled", "已禁用", "Disabled", "已停用", "無効");

            // SysOrganize options
            R("sysorg.opt.default", "默认显示", "Keep Default", "預設顯示", "既定のまま");
            R("sysorg.opt.remove", "彻底隐藏", "Hide Item", "徹底隱藏", "非表示にする");
            R("sysorg.opt.more", "折进「更多选项」", "Move to 'More'", "摺進「更多選項」", "「その他」へ格納");
            R("sysorg.opt.shift", "按住 Shift 才显示", "Show on Shift", "按住 Shift 才顯示", "Shift 時のみ表示");

            // SysOrganize Items
            R("sysorg.id.give_access_to.label", "授予访问权限", "Give access to", "授與存取權", "アクセスを許可する");
            R("sysorg.id.give_access_to.desc", "共享与网络权限菜单（大多数人极少使用）", "Network sharing menu (rarely used)", "共用與網路權限選單（大多數人極少使用）", "共有とアクセス権限メニュー（通常はほぼ未使用）");
            R("sysorg.id.restore_previous_versions.label", "还原以前的版本", "Restore previous versions", "還原舊版", "以前のバージョンの復元");
            R("sysorg.id.restore_previous_versions.desc", "卷影副本历史版本入口", "Shadow copy history entry", "磁碟區陰影複製歷史版本入口", "シャドウコピー履歴メニュー");
            R("sysorg.id.include_in_library.label", "包含到库中", "Include in library", "包含在媒體櫃中", "ライブラリに追加");
            R("sysorg.id.include_in_library.desc", "Windows 7 遗留“库”归类菜单", "Legacy Windows 'Library' menu", "Windows 遺留「媒體櫃」歸類選單", "Windows レガシー「ライブラリ」メニュー");
            R("sysorg.id.cast_to_device.label", "播放到设备", "Cast to Device", "投放至裝置", "デバイスにキャスト");
            R("sysorg.id.cast_to_device.desc", "DLNA 媒体投屏菜单", "DLNA media casting menu", "DLNA 媒體投放選單", "DLNA メディアキャストメニュー");
            R("sysorg.id.send_to.label", "发送到", "Send to", "傳送到", "送る");
            R("sysorg.id.send_to.desc", "传统“发送到”子菜单", "Classic 'Send to' submenu", "傳統「傳送到」子選單", "従来の「送る」サブメニュー");
            R("sysorg.id.share.label", "共享 (Share)", "Share", "共用 (Share)", "共有 (Share)");
            R("sysorg.id.share.desc", "Windows 10/11 现代共享弹窗", "Windows 10/11 modern share dialog", "Windows 10/11 現代共用彈窗", "Windows 10/11 モダン共有ダイアログ");
            R("sysorg.id.pin_to_start.label", "固定到“开始”屏幕", "Pin to Start", "釘選到「開始」畫面", "スタートにピン留め");
            R("sysorg.id.pin_to_start.desc", "开始菜单磁贴/固定项", "Start Menu pin option", "開始選單釘選項目", "スタートメニューへのピン留め");
            R("sysorg.id.pin_to_quick_access.label", "固定到快速访问", "Pin to Quick access", "釘選到快速存取", "クイックアクセスにピン留め");
            R("sysorg.id.pin_to_quick_access.desc", "资源管理器左侧快速访问收藏", "Explorer Quick Access favorite", "檔案總管左側快速存取釘選", "エクスプローラーのクイックアクセス登録");
            R("sysorg.id.open_in_terminal.label", "在终端中打开", "Open in Terminal", "在終端機中開啟", "ターミナルで開く");
            R("sysorg.id.open_in_terminal.desc", "Windows 11 原生 Terminal 入口", "Windows 11 built-in Terminal entry", "Windows 11 原生 Terminal 入口", "Windows 11 標準ターミナル項目");
            R("sysorg.id.copy_as_path.label", "复制为路径", "Copy as path", "複製為路徑", "パスのコピー");
            R("sysorg.id.copy_as_path.desc", "系统原生“复制文件地址”项", "Built-in Copy as path entry", "系統原生「複製為路徑」項目", "Windows 標準「パスのコピー」");

            // Built-in Modules
            R("mod.modify.desc", "折叠归类系统原生项（如把剪切/复制/删除合并、收纳“打开方式/发送到”）", "Fold & organize built-in system items (compact edit bar, group Open With / Send To)", "摺疊歸類系統原生項（精簡編輯列、收納「開啟方式/傳送到」）", "Windows 標準メニューの整理・折りたたみ（編集バー集約など）");
            R("mod.develop.desc", "内置开发者菜单（VS Code、Windows Terminal、Git Bash 等快捷入口）", "Developer tools submenu (VS Code, Windows Terminal, Git Bash, etc.)", "內建開發者選單（VS Code、Windows Terminal、Git Bash 等）", "開発者向けメニュー（VS Code、Terminal、Git Bash 等）");
            R("mod.goto.desc", "内置“前往”常用目录跳转（控制面板、启动项、AppData、系统文件夹）", "Built-in 'Go to' folder navigation (Control Panel, Startup, AppData, etc.)", "內建「前往」常用目錄跳轉（控制台、啟動、AppData、系統資料夾）", "「移動」サブメニュー（コントロールパネル、スタートアップ、AppData 等）");
            R("mod.file_manage.desc", "内置文件管理扩展（快速新建、复制路径、属性增强等）", "File management helpers (quick copy path, file utilities, etc.)", "內建檔案管理擴充（快速複製路徑、檔案公用工具等）", "ファイル管理拡張（パスコピー、ユーティリティ等）");
            R("mod.taskbar.desc", "任务栏右键增强（显示任务管理器、重启资源管理器、系统快捷入口）", "Taskbar context menu enhancements (Task Manager, Restart Explorer, etc.)", "工作列右鍵增強（工作管理員、重新啟動檔案總管等）", "タスクバー右クリック拡張（タスクマネージャー、エクスプローラー再起動等）");

            // Quick Toolbox Page
            R("tb.dev.title", "开发与终端 (右键文件夹/空白处)", "Dev & Terminals (Folder / Background)", "開發與終端機 (右鍵資料夾/空白處)", "開発・ターミナル（フォルダー / 背景）");
            R("tb.file.title", "文件处理 (右键文件/文件夹)", "File Utilities (Files / Folders)", "檔案處理 (右鍵檔案/資料夾)", "ファイル操作（ファイル / フォルダー）");
            R("tb.sys.title", "系统一键操作 (仅桌面/任务栏右键出现)", "System Quick Actions (Desktop / Taskbar)", "系統一鍵操作 (僅桌面/工作列右鍵出現)", "システム操作（デスクトップ / タスクバー）");
            R("tb.goto.title", "常用目录「前往」子菜单", "Quick 'Go to' Folders Submenu", "常用目錄「前往」子選單", "「移動 (Go to)」クイックフォルダー");
            R("qa.pwsh", "在此处打开 PowerShell 7", "Open PowerShell 7 Here", "在此處開啟 PowerShell 7", "ここで PowerShell 7 を開く");
            R("qa.pwsh_admin", "以管理员运行", "Run as Admin", "以系統管理員執行", "管理者として実行");
            R("qa.git_bash", "在此处打开 Git Bash", "Open Git Bash Here", "在此處開啟 Git Bash", "ここで Git Bash を開く");
            R("qa.vscode", "用 VS Code 打开选中的文件/文件夹", "Open with VS Code", "用 VS Code 開啟選取項目", "VS Code で開く");
            R("qa.notepad", "用记事本打开选中的文件", "Open with Notepad", "用記事本開啟選取的檔案", "メモ帳で開く");
            R("qa.copy_path", "复制完整文件路径", "Copy Full File Path", "複製完整檔案路徑", "フルパスをコピー");
            R("qa.copy_name", "仅复制文件名", "Copy File Name Only", "僅複製檔案名稱", "ファイル名のみコピー");
            R("qa.sha256", "计算文件 SHA256 哈希值", "Calculate SHA256 Hash", "計算檔案 SHA256 雜湊值", "SHA256 ハッシュを計算");
            R("qa.md5", "计算文件 MD5 哈希值", "Calculate MD5 Hash", "計算檔案 MD5 雜湊值", "MD5 ハッシュを計算");
            R("qa.restart", "重启资源管理器 (修复桌面/任务栏卡顿)", "Restart Explorer (Fix desktop/taskbar freeze)", "重新啟動檔案總管", "エクスプローラーを再起動");
            R("qa.refresh_icon", "刷新桌面与图标缓存", "Rebuild Desktop & Icon Cache", "重新整理桌面與圖示快取", "アイコンキャッシュを再構築");
            R("qa.sleep_monitor", "立即关闭显示器 (一键熄屏)", "Turn Off Display Immediately", "立即關閉顯示器 (一鍵熄屏)", "ディスプレイの電源を切る");
            R("qa.theme", "切换 Windows 深色 / 浅色模式", "Toggle Windows Dark / Light Mode", "切換 Windows 深色 / 淺色模式", "Windows ダーク / ライトモード切替");
            R("btn.add_goto", "+ 添加自定义目录", "+ Add Custom Folder", "+ 新增自訂目錄", "+ カスタム追加");
            R("goto.appdata", "AppData", "AppData", "AppData", "AppData");
            R("goto.hosts", "hosts 目录", "hosts Dir", "hosts 目錄", "hosts フォルダ");
            R("goto.startup", "开机启动项", "Startup", "開機啟動項", "スタートアップ");
            R("goto.temp", "Temp", "Temp", "Temp", "Temp");
            R("goto.downloads", "下载目录", "Downloads", "下載目錄", "ダウンロード");
            R("dlg.goto_pick_desc", "选择要加入右键「常用目录」菜单的文件夹", "Select a folder to add to the 'Go to' context menu", "選擇要加入右鍵「常用目錄」選單的資料夾", "「移動」メニューに追加するフォルダーを選択");

            // Dynamic Rules Page
            R("dyn.desc",
                "条件动态菜单（按位置、文件后缀名、Shift/Ctrl/Alt 按键、管理员身份触发）：",
                "Conditional dynamic items (trigger by target, file extension, Shift/Ctrl/Alt, or Admin):",
                "條件動態選單（依位置、副檔名、Shift/Ctrl/Alt 按鍵、系統管理員身分觸發）：",
                "条件付き動的メニュー（対象・拡張子・修飾キー・管理者権限で条件指定）：");
            R("dyn.btn_add", "+ 向导新增规则", "+ Add Dynamic Rule", "+ 精靈新增規則", "+ ルールを追加");
            R("dyn.where.all", "所有位置", "Everywhere", "所有位置", "すべての場所");
            R("dyn.where.file", "右键文件", "On File", "右鍵檔案", "ファイル上");
            R("dyn.where.dir", "右键文件夹", "On Folder", "右鍵資料夾", "フォルダー上");
            R("dyn.where.back", "右键空白处", "Background", "右鍵空白處", "背景上");
            R("dyn.where.dirback", "右键文件夹/空白处", "Folder / Background", "右鍵資料夾/空白處", "フォルダー / 背景");
            R("dyn.where.desktop", "右键桌面", "On Desktop", "右鍵桌面", "デスクトップ上");
            R("dyn.where.taskbar", "右键任务栏", "On Taskbar", "右鍵工作列", "タスクバー上");
            R("dyn.key.shift", " + 按住 Shift", " + Hold Shift", " + 按住 Shift", " + Shift 押下");
            R("dyn.key.ctrl", " + 按住 Ctrl", " + Hold Ctrl", " + 按住 Ctrl", " + Ctrl 押下");
            R("dyn.key.alt", " + 按住 Alt", " + Hold Alt", " + 按住 Alt", " + Alt 押下");
            R("dyn.admin_suffix", " (管理员)", " (Admin)", " (系統管理員)", " (管理者)");

            // Theme & Preview Page
            R("theme.presets", "社区与系统主题预设", "Ready Themes (Community & System)", "社群與系統主題預設", "テーマプリセット（コミュニティ・標準）");
            R("preset.win11", "Win11 原生毛玻璃", "Win11 Acrylic", "Win11 原生毛玻璃", "Win11 アクリル");
            R("preset.darkround", "极简暗黑圆角", "Dark Rounded", "極簡暗黑圓角", "ダーク角丸");
            R("preset.acrylic", "高透亚克力", "Crystal Acrylic", "高透亞克力", "高透過アクリル");
            R("preset.lightmica", "柔和浅色云母", "Soft Light Mica", "柔和淺色雲母", "ライトマイカ");

            R("theme.mat_title", "材质、圆角与间距", "Material, Corners & Spacing", "材質、圓角與間距", "材質・角丸・余白");
            R("theme.dark_mode", "深浅色模式", "Color Mode", "深淺色模式", "カラーモード");
            R("theme.dark_auto", "自动跟随系统 (auto)", "Follow System (auto)", "自動跟隨系統 (auto)", "システムに従う (auto)");
            R("theme.dark_dark", "强制深色 (true)", "Force Dark (true)", "強制深色 (true)", "常にダーク (true)");
            R("theme.dark_light", "强制浅色 (false)", "Force Light (false)", "強制淺色 (false)", "常にライト (false)");
            R("theme.effect", "背景材质效果", "Backdrop Effect", "背景材質效果", "背景エフェクト");
            R("theme.eff_0", "0 - 默认纯色", "0 - Solid / Default", "0 - 預設純色", "0 - 標準ソリッド");
            R("theme.eff_1", "1 - 透明", "1 - Transparent", "1 - 透明", "1 - 透過");
            R("theme.eff_2", "2 - 亚克力毛玻璃", "2 - Acrylic Blur", "2 - 亞克力毛玻璃", "2 - アクリルぼかし");
            R("theme.eff_3", "3 - 云母 (Mica)", "3 - Mica", "3 - 雲母 (Mica)", "3 - マイカ (Mica)");
            R("theme.opacity", "背景不透明度", "Opacity", "背景不透明度", "不透明度");
            R("theme.frame_radius", "外框圆角 (0-3)", "Menu Radius (0-3)", "外框圓角 (0-3)", "外枠角丸 (0-3)");
            R("theme.item_radius", "悬停条圆角 (0-3)", "Item Radius (0-3)", "懸停條圓角 (0-3)", "選択行角丸 (0-3)");
            R("theme.frame_pad", "外框边距 [左,上]", "Frame Padding [X,Y]", "外框邊距 [左,上]", "外枠パディング [左右,上下]");
            R("theme.item_pad", "条目行距 [左,上]", "Item Padding [X,Y]", "條目行距 [左,上]", "項目パディング [左右,上下]");
            R("theme.popup_delay", "弹出延迟 (ms)", "Popup Delay (ms)", "彈出延遲 (ms)", "表示遅延 (ms)");
            R("theme.popup_delay_hint", "(0=秒开)", "(0=instant)", "(0=秒開)", "(0=即時)");
            R("theme.shadow", "启用外框阴影 (shadow)", "Enable Drop Shadow (shadow)", "啟用外框陰影 (shadow)", "ドロップシャドウを有効化");
            R("theme.show_icon", "显示菜单图标 (image.enabled)", "Show Menu Icons (image.enabled)", "顯示選單圖示 (image.enabled)", "アイコンを表示 (image.enabled)");

            R("theme.color_title", "字体与配色 (点色块取色 / 默认=auto)", "Typography & Colors (Click swatch / auto)", "字型與配色 (點色塊取色 / 預設=auto)", "フォント・配色（色見本クリック / auto）");
            R("theme.font_name", "字体名称", "Font Family", "字型名稱", "フォント名");
            R("theme.font_size", "字体大小", "Font Size", "字型大小", "フォントサイズ");
            R("theme.bg_color", "背景颜色", "Background Color", "背景顏色", "背景色");
            R("theme.border_color", "边框颜色", "Border Color", "邊框顏色", "枠線色");
            R("theme.text_normal", "文字默认色", "Text Normal", "文字預設色", "通常文字色");
            R("theme.text_select", "文字悬停色", "Text Hover", "文字懸停色", "ホバー文字色");
            R("theme.bg_select", "悬停背景色", "Hover Background", "懸停背景色", "ホバー背景色");
            R("theme.sep_color", "分割线颜色", "Separator Color", "分隔線顏色", "区切り線色");
            R("btn.auto_default", "默认", "Auto", "預設", "自動");

            R("theme.preview_title", "实时右键菜单效果预览", "Live Context Menu Preview", "即時右鍵選單效果預覽", "リアルタイムプレビュー");
            R("prev.open", "打开 (O)", "Open (O)", "開啟 (O)", "開く (O)");
            R("prev.view", "查看 (V)", "View (V)", "檢視 (V)", "表示 (V)");
            R("prev.copy", "复制完整路径", "Copy Full Path", "複製完整路徑", "フルパスをコピー");
            R("prev.pwsh", "在 PowerShell 中打开", "Open in PowerShell", "在 PowerShell 中開啟", "PowerShell で開く");
            R("prev.props", "属性 (R)", "Properties (R)", "內容 (R)", "プロパティ (R)");
            R("prev.sub_large", "大图标", "Large icons", "大圖示", "大アイコン");
            R("prev.sub_medium", "中等图标", "Medium icons", "中圖示", "中アイコン");
            R("prev.sub_small", "小图标", "Small icons", "小圖示", "小アイコン");
            R("prev.sub_auto", "自动排列图标", "Auto arrange", "自動排列圖示", "アイコンの自動整列");
            R("theme.preview_note", "注: 实时模拟圆角/透明度/配色/边距/阴影效果", "Note: Live simulation of radius, opacity, colors, padding & shadow", "註: 即時模擬圓角/透明度/配色/邊距/陰影效果", "注: 角丸・透過度・配色・余白・影をリアルタイム表示");

            // Bottom Bar
            R("btn.open_dir", "打开配置目录", "Open Config Folder", "開啟設定目錄", "設定フォルダを開く");
            R("btn.restore", "恢复上次备份", "Restore Last Backup", "還原上次備份", "前回のバックアップを復元");
            R("chk.restart_explorer", "保存后刷新资源管理器", "Restart Explorer on save", "儲存後重新整理檔案總管", "保存後にエクスプローラーを再起動");
            R("btn.save_apply", "保存并应用", "Save & Apply", "儲存並套用", "保存して適用");
            R("btn.save_apply_count", "保存并应用 ({0})", "Save & Apply ({0})", "儲存並套用 ({0})", "保存して適用 ({0})");
            R("btn.close", "关闭", "Close", "關閉", "閉じる");

            // Dialogs - New Menu Item
            R("dlg.new_item.title", "新建右键菜单项", "New Context Menu Item", "新增右鍵選單項", "新規右クリック項目");
            R("dlg.new_item.name", "菜单显示名称:", "Display Name:", "選單顯示名稱:", "表示名:");
            R("dlg.new_item.cmd", "执行命令 / 程序路径 (支持 %1):", "Command / Executable Path (%1 supported):", "執行命令 / 程式路徑 (支援 %1):", "実行コマンド / パス (%1 対応):");
            R("dlg.new_item.cmd_hint", "例如：notepad.exe \"%1\" 或 powershell -NoExit -Command Set-Location '%V'", "e.g. notepad.exe \"%1\" or wt.exe -d \"%V\"", "例如：notepad.exe \"%1\" 或 wt.exe -d \"%V\"", "例: notepad.exe \"%1\" または wt.exe -d \"%V\"");
            R("dlg.new_item.browse", "浏览...", "Browse...", "瀏覽...", "参照...");
            R("dlg.new_item.icon", "图标路径 (可选，默认自动提取):", "Icon Path (optional):", "圖示路徑 (可選):", "アイコンパス (任意):");
            R("dlg.ok", "确定", "OK", "確定", "OK");
            R("dlg.cancel", "取消", "Cancel", "取消", "キャンセル");
            R("dlg.err.empty_fields", "请填写名称和执行命令！", "Please enter both display name and command!", "請填寫名稱與執行命令！", "表示名とコマンドを入力してください！");
            R("dlg.exe_filter", "可执行文件|*.exe;*.bat;*.cmd;*.ps1|所有文件|*.*", "Executables|*.exe;*.bat;*.cmd;*.ps1|All Files|*.*", "可執行檔|*.exe;*.bat;*.cmd;*.ps1|所有檔案|*.*", "実行ファイル|*.exe;*.bat;*.cmd;*.ps1|すべてのファイル|*.*");

            // Dialogs - Simple Input
            R("dlg.add_hidetext.title", "添加按文字隐藏关键字", "Add Hide-by-Text Keyword", "新增依文字隱藏關鍵字", "非表示キーワードを追加");
            R("dlg.add_hidetext.prompt", "输入要隐藏的右键菜单文字关键词 (支持多个用 | 隔开，如：WPS|金山文档|Git GUI)：", "Enter menu label keywords to hide (separate multiple with | e.g. WPS|Git GUI):", "輸入要隱藏的選單文字關鍵詞 (多個可用 | 分隔):", "非表示にするメニュー文字列を入力（複数ある場合は | 区切り）:");
            R("dlg.add_shiftonly.title", "添加仅 Shift+右键显示关键字", "Add Shift-Only Keyword", "新增僅 Shift+右鍵顯示關鍵字", "Shift 時のみ表示するキーワードを追加");
            R("dlg.add_shiftonly.prompt", "输入仅按住 Shift+右键时才显示的菜单文字关键词 (如：文件粉碎|批量压缩)：", "Enter menu label keywords shown only with Shift+Right-Click:", "輸入僅按住 Shift+右鍵才顯示的選單文字關鍵詞:", "Shift+右クリック時のみ表示するメニュー文字列を入力:");
            R("dlg.add_goto.title", "添加自定义快捷跳转目录", "Add Custom Quick Folder", "新增自訂快捷目錄", "カスタムフォルダを追加");
            R("dlg.add_goto.name", "菜单显示名称:", "Menu Label:", "選單顯示名稱:", "メニュー表示名:");
            R("dlg.add_goto.path", "目标目录路径 / 系统位置:", "Target Folder Path:", "目標目錄路徑:", "フォルダパス:");
            R("dlg.add_goto.browse_folder", "选择文件夹...", "Select Folder...", "選擇資料夾...", "フォルダ選択...");
            R("dlg.err.empty_input", "请输入有效内容！", "Please enter a valid value!", "請輸入有效內容！", "有効な値を入力してください！");

            // Dialogs - New Dynamic Item
            R("dlg.dyn.title", "新建条件动态菜单项 (Nilesoft 规则)", "New Conditional Dynamic Menu Item", "新增條件動態選單項", "新規条件付き動的メニュー");
            R("dlg.dyn.name", "菜单显示名称:", "Display Name:", "選單顯示名稱:", "表示名:");
            R("dlg.dyn.where", "触发位置 (type):", "Target Location (type):", "觸發位置 (type):", "対象位置 (type):");
            R("dlg.dyn.ext", "限制文件后缀 (可选，如 .zip .rar 或 .py .ps1，留空=不限):", "File Extensions (optional, e.g. .zip .py, blank = any):", "限制副檔名 (可選，如 .zip .py，留空=不限):", "拡張子フィルタ (任意・例: .zip .py、空欄=すべて):");
            R("dlg.dyn.keys", "按键触发条件 (可选):", "Modifier Key (optional):", "按鍵觸發條件 (可選):", "修飾キー条件 (任意):");
            R("dlg.dyn.cmd", "执行命令 (支持 @sel.path / @sel.dir):", "Command (supports @sel.path / @sel.dir):", "執行命令 (支援 @sel.path / @sel.dir):", "実行コマンド (@sel.path / @sel.dir 対応):");
            R("dlg.dyn.admin", "以管理员身份运行 (admin=true)", "Run as Administrator (admin=true)", "以系統管理員身分執行 (admin=true)", "管理者として実行 (admin=true)");
            R("dlg.dyn.where_all", "* (全部位置)", "* (All)", "* (全部位置)", "* (すべて)");
            R("dlg.dyn.where_file", "file (文件)", "file (Files)", "file (檔案)", "file (ファイル)");
            R("dlg.dyn.where_dir", "dir (文件夹)", "dir (Folders)", "dir (資料夾)", "dir (フォルダー)");
            R("dlg.dyn.where_back", "back (空白处)", "back (Background)", "back (空白處)", "back (背景)");
            R("dlg.dyn.where_desktop", "desktop (桌面)", "desktop (Desktop)", "desktop (桌面)", "desktop (デスクトップ)");
            R("dlg.dyn.where_drive", "drive (磁盘)", "drive (Drives)", "drive (磁碟)", "drive (ドライブ)");
            R("dlg.dyn.where_taskbar", "taskbar (任务栏)", "taskbar (Taskbar)", "taskbar (工作列)", "taskbar (タスクバー)");
            R("dlg.dyn.keys_none", "(无条件，始终显示)", "(Always show)", "(無條件，始終顯示)", "(条件なし・常時表示)");
            R("dlg.dyn.keys_shift", "shift (按住 Shift 右键时才显示)", "shift (Hold Shift)", "shift (按住 Shift 右鍵時才顯示)", "shift (Shift 押下時のみ)");
            R("dlg.dyn.keys_ctrl", "ctrl (按住 Ctrl 右键时才显示)", "ctrl (Hold Ctrl)", "ctrl (按住 Ctrl 右鍵時才顯示)", "ctrl (Ctrl 押下時のみ)");
            R("dlg.dyn.keys_alt", "alt (按住 Alt 右键时才显示)", "alt (Hold Alt)", "alt (按住 Alt 右鍵時才顯示)", "alt (Alt 押下時のみ)");

            // MessageBoxes & Results
            R("msg.info", "提示", "Info", "提示", "情報");
            R("msg.done", "完成", "Done", "完成", "完了");
            R("msg.success", "成功", "Success", "成功", "成功");
            R("msg.no_backup_yet", "还没有可恢复的备份文件（首次保存后会自动生成）。", "No backup files yet (created automatically on your first save).", "尚無可還原的備份檔案（首次儲存後會自動產生）。", "復元可能なバックアップがありません（初回保存時に自動作成されます）。");
            R("msg.restore_done", "已恢复到上一次保存前的备份配置！", "Restored configuration from the last backup!", "已還原至上次儲存前的備份設定！", "前回の保存前のバックアップ設定を復元しました！");
            R("msg.restore_fail", "恢复失败或已取消提权：{0}", "Restore failed or UAC cancelled: {0}", "還原失敗或已取消權限提升：{0}", "復元に失敗したか権限昇格がキャンセルされました：{0}");
            R("msg.apply_nonzero", "部分管理员写入操作返回非零退出码: {0}", "Elevated apply process returned exit code: {0}", "部分系統管理員寫入操作傳回非零結束碼: {0}", "管理者書き込み処理が終了コード {0} を返しました");
            R("msg.apply_fail", "管理员操作未完成：{0}", "Elevated operation did not complete: {0}", "系統管理員操作未完成：{0}", "管理者操作が完了しませんでした：{0}");
            R("msg.apply_done", "已全部保存并生效！", "All changes saved and applied!", "已全部儲存並生效！", "すべて保存して適用しました！");
        }
    }
}
