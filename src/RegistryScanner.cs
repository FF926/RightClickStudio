using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace RightClickStudio
{
    public static class RegistryScanner
    {
        private const string BlockedSubKey = @"Software\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked";

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SHLoadIndirectString(string pszSource, StringBuilder pszOutBuf, uint cchOutBuf, IntPtr ppvReserved);

        public static string ResolveIndirectString(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";
            if (!input.StartsWith("@")) return input;
            try
            {
                StringBuilder sb = new StringBuilder(512);
                int hr = SHLoadIndirectString(input, sb, (uint)sb.Capacity, IntPtr.Zero);
                if (hr == 0 && sb.Length > 0) return sb.ToString();
            }
            catch { }
            return input;
        }

        public static List<CategoryDef> GetCategories()
        {
            return new List<CategoryDef>
            {
                new CategoryDef("SysOrganize", "系统项整理",  "SysOrganize", "SysOrganize"),
                new CategoryDef("HideText",    "按文字隐藏",  "HideText",    "HideText"),
                new CategoryDef("ShiftOnly",   "Shift才显示", "ShiftOnly",   "ShiftOnly"),
                new CategoryDef("BuiltinMods", "内置模块",    "BuiltinMods", "BuiltinMods"),
                new CategoryDef("File",        "文件",        "HKCR",        "*"),
                new CategoryDef("Folder",      "文件夹",      "HKCR",        "Folder"),
                new CategoryDef("Directory",   "目录",        "HKCR",        "Directory"),
                new CategoryDef("DirBg",       "目录背景",    "HKCR",        @"Directory\Background"),
                new CategoryDef("DesktopBg",   "桌面背景",    "HKCR",        "DesktopBackground"),
                new CategoryDef("Drive",       "磁盘分区",    "HKCR",        "Drive"),
                new CategoryDef("AllObj",      "所有对象",    "HKCR",        "AllFilesystemObjects"),
                new CategoryDef("ThisPC",      "此电脑",      "HKCR",        @"CLSID\{20D04FE0-3AEA-1069-A2D8-08002B30309D}"),
                new CategoryDef("RecycleBin",  "回收站",      "HKCR",        @"CLSID\{645FF040-5081-101B-9F08-00AA002F954E}"),
                new CategoryDef("Library",     "库",          "HKCR",        "LibraryFolder"),
                new CategoryDef("ShellNew",    "新建菜单",    "ShellNew",    "ShellNew"),
                new CategoryDef("SendTo",      "发送到",      "SendTo",      "SendTo"),
                new CategoryDef("OpenWith",    "打开方式",    "OpenWith",    "Applications"),
                new CategoryDef("WinX",        "Win+X",       "WinX",        "WinX")
            };
        }

        private static readonly Dictionary<string, string> KnownNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "git_shell",                              "Git Bash Here" },
            { "git_gui",                                "Git GUI Here" },
            { "AABdzCtx",                               "Bandizip" },
            { "Open With kwpsshellext",                 "WPS Office (文档/批量压缩等)" },
            { "Open With qingshellext",                 "WPS / 金山文档" },
            { "QingNseContextMenu",                     "WPS 云文档" },
            { "qkdesktopshellext",                      "WPS 桌面扩展" },
            { "IntelliJ IDEA",                          "IntelliJ IDEA" },
            { "ZCode.OpenInZCode",                      "ZCode" },
            { "WeTypeFileTransfer",                     "微信输入法 (文件传输)" },
            { "NvCplDesktopContext",                    "NVIDIA 控制面板" },
            { "EPP",                                    "Microsoft Defender 扫描" },
            { "Sharing",                                "授予访问权限" },
            { "{596AB062-B4D2-4215-9F74-E9109B0A8153}", "还原以前的版本" },
            { "WorkFolders",                            "工作文件夹" },
            { "Offline Files",                          "脱机文件" },
            { "CopyAsPathMenu",                         "复制文件地址" },
            { "ModernSharing",                          "共享" },
            { "SendTo",                                 "发送到" },
            { "PintoStartScreen",                       "固定到「开始」屏幕" },
            { "Library Location",                       "库位置" },
            { "CloudStation.SyncFolderContextMenu",     "Synology Drive 同步" },
            { "RUShellExt",                             "Revo Uninstaller" },
            { "EncryptionMenu",                         "BitLocker / 加密" },
            { "{a2a9545d-a0c2-42b4-9708-a0b2badd77c8}", "固定到「开始」菜单" },
            { "{474C98EE-CF3D-41f5-80E3-4AAB0AB04301}", "取消固定 / 系统扩展" }
        };

        private static readonly Regex GuidRegex = new Regex(@"^\{[0-9A-Fa-f-]+\}$", RegexOptions.Compiled);

        private static string ResolveExePathFromCommand(string cmdLine)
        {
            if (string.IsNullOrWhiteSpace(cmdLine)) return "";
            string c = cmdLine.Trim();
            Match m1 = Regex.Match(c, "^\"([^\"]+)\"");
            if (m1.Success) return Environment.ExpandEnvironmentVariables(m1.Groups[1].Value);
            Match m2 = Regex.Match(c, @"^([^\s]+\.(?:exe|dll|bat|cmd|msc|cpl))", RegexOptions.IgnoreCase);
            if (m2.Success) return Environment.ExpandEnvironmentVariables(m2.Groups[1].Value);
            return Environment.ExpandEnvironmentVariables(c);
        }

        private static string ResolveClsidBinaryPath(string clsid)
        {
            if (string.IsNullOrWhiteSpace(clsid)) return "";
            RegistryKey hkcr = Registry.ClassesRoot;
            string[] subs = new string[]
            {
                @"CLSID\" + clsid + @"\InprocServer32",
                @"CLSID\" + clsid + @"\LocalServer32",
                @"WOW6432Node\CLSID\" + clsid + @"\InprocServer32"
            };
            foreach (string sub in subs)
            {
                using (RegistryKey k = hkcr.OpenSubKey(sub))
                {
                    if (k != null)
                    {
                        string val = k.GetValue("") as string;
                        if (!string.IsNullOrWhiteSpace(val))
                        {
                            return Environment.ExpandEnvironmentVariables(val.Trim('"'));
                        }
                    }
                }
            }
            return "";
        }

        public static HashSet<string> GetBlockedClsidSet()
        {
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            RegistryKey[] roots = new RegistryKey[] { Registry.CurrentUser, Registry.LocalMachine };
            foreach (RegistryKey root in roots)
            {
                using (RegistryKey k = root.OpenSubKey(BlockedSubKey))
                {
                    if (k != null)
                    {
                        foreach (string v in k.GetValueNames())
                        {
                            if (GuidRegex.IsMatch(v)) set.Add(v);
                        }
                    }
                }
            }
            return set;
        }

        private static string ResolveDisplayText(RegistryKey key, string fallbackName)
        {
            string mapped;
            if (KnownNames.TryGetValue(fallbackName, out mapped)) return mapped;
            if (key != null)
            {
                string[] props = new string[] { "MUIVerb", "" };
                foreach (string prop in props)
                {
                    string raw = key.GetValue(prop) as string;
                    if (!string.IsNullOrWhiteSpace(raw))
                    {
                        string resolved = ResolveIndirectString(raw);
                        resolved = Regex.Replace(resolved, "&([A-Za-z0-9])", "$1");
                        if (!string.IsNullOrWhiteSpace(resolved) && !resolved.StartsWith("@") && !GuidRegex.IsMatch(resolved))
                        {
                            return resolved;
                        }
                    }
                }
            }
            return fallbackName;
        }

        public static List<MenuItemEntry> GetCategoryItems(CategoryDef category)
        {
            List<MenuItemEntry> list = new List<MenuItemEntry>();
            if (category == null) return list;
            RegistryKey hkcr = Registry.ClassesRoot;

            if (category.Kind == "HKCR")
            {
                string scope = category.Scope;
                HashSet<string> blocked = GetBlockedClsidSet();

                using (RegistryKey shellKey = hkcr.OpenSubKey(scope + @"\shell"))
                {
                    if (shellKey != null)
                    {
                        foreach (string name in shellKey.GetSubKeyNames())
                        {
                            using (RegistryKey sub = shellKey.OpenSubKey(name))
                            {
                                if (sub == null) continue;
                                bool isDisabled = (sub.GetValue("LegacyDisable") != null);
                                string display = ResolveDisplayText(sub, name);
                                string cmdPath = "";
                                using (RegistryKey cmdKey = sub.OpenSubKey("command"))
                                {
                                    if (cmdKey != null)
                                    {
                                        cmdPath = ResolveExePathFromCommand(cmdKey.GetValue("") as string);
                                    }
                                }
                                string regFull = @"HKCR\" + scope + @"\shell\" + name;
                                list.Add(new MenuItemEntry
                                {
                                    Id = "shell::" + scope + "::" + name,
                                    Kind = "shell",
                                    TypeTag = "[静态菜单]",
                                    DisplayName = display,
                                    RawName = name,
                                    IsEnabled = !isDisabled,
                                    Clsid = "",
                                    RegPath = regFull,
                                    FilePath = cmdPath,
                                    InfoText = string.IsNullOrEmpty(cmdPath) ? regFull : (cmdPath + "   (" + regFull + ")")
                                });
                            }
                        }
                    }
                }

                using (RegistryKey sxKey = hkcr.OpenSubKey(scope + @"\shellex\ContextMenuHandlers"))
                {
                    if (sxKey != null)
                    {
                        foreach (string name in sxKey.GetSubKeyNames())
                        {
                            if (name.Trim() == "@nilesoft.shell") continue;
                            string clsid = "";
                            using (RegistryKey sub = sxKey.OpenSubKey(name))
                            {
                                if (sub != null)
                                {
                                    string defVal = sub.GetValue("") as string;
                                    if (!string.IsNullOrEmpty(defVal) && GuidRegex.IsMatch(defVal)) clsid = defVal;
                                    else if (GuidRegex.IsMatch(name)) clsid = name;
                                }
                            }
                            string display;
                            if (!KnownNames.TryGetValue(name, out display)) display = name;
                            string binPath = ResolveClsidBinaryPath(clsid);
                            bool isDisabled = (!string.IsNullOrEmpty(clsid) && blocked.Contains(clsid));
                            string regFull = @"HKCR\" + scope + @"\shellex\ContextMenuHandlers\" + name;
                            string info = !string.IsNullOrEmpty(binPath)
                                ? (binPath + "   (" + clsid + ")")
                                : (!string.IsNullOrEmpty(clsid) ? (regFull + " (" + clsid + ")") : regFull);

                            list.Add(new MenuItemEntry
                            {
                                Id = "shellex::" + scope + "::" + name,
                                Kind = "shellex",
                                TypeTag = "[DLL扩展]",
                                DisplayName = display,
                                RawName = name,
                                IsEnabled = !isDisabled,
                                Clsid = clsid,
                                RegPath = regFull,
                                FilePath = binPath,
                                InfoText = info
                            });
                        }
                    }
                }
            }
            else if (category.Kind == "ShellNew")
            {
                HashSet<string> extSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (RegistryKey postSetup = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Discardable\PostSetup\ShellNew"))
                {
                    if (postSetup != null)
                    {
                        string[] classes = postSetup.GetValue("Classes") as string[];
                        if (classes != null)
                        {
                            foreach (string c in classes)
                            {
                                if (!string.IsNullOrEmpty(c) && c.StartsWith(".")) extSet.Add(c);
                            }
                        }
                    }
                }
                string[] commons = new string[] { ".txt", ".docx", ".xlsx", ".pptx", ".zip", ".bmp", ".rtf", ".lnk", ".ps1", ".md", ".rar", ".7z" };
                foreach (string c in commons) extSet.Add(c);

                List<string> sortedExts = new List<string>(extSet);
                sortedExts.Sort(StringComparer.OrdinalIgnoreCase);

                foreach (string ext in sortedExts)
                {
                    using (RegistryKey extKey = hkcr.OpenSubKey(ext))
                    {
                        if (extKey == null) continue;
                        string progId = extKey.GetValue("") as string;
                        List<string> candidates = new List<string> { ext + @"\ShellNew", ext + @"\ShellNew-" };
                        if (!string.IsNullOrWhiteSpace(progId))
                        {
                            candidates.Add(ext + @"\" + progId + @"\ShellNew");
                            candidates.Add(ext + @"\" + progId + @"\ShellNew-");
                        }

                        string matchedPath = null;
                        bool isEnabled = true;
                        foreach (string cand in candidates)
                        {
                            using (RegistryKey ck = hkcr.OpenSubKey(cand))
                            {
                                if (ck != null)
                                {
                                    matchedPath = cand;
                                    isEnabled = !cand.EndsWith("ShellNew-", StringComparison.OrdinalIgnoreCase);
                                    break;
                                }
                            }
                        }
                        if (matchedPath == null) continue;

                        string friendly = ext;
                        if (!string.IsNullOrWhiteSpace(progId))
                        {
                            using (RegistryKey pk = hkcr.OpenSubKey(progId))
                            {
                                if (pk != null)
                                {
                                    string desc = ResolveDisplayText(pk, progId);
                                    friendly = desc + " (" + ext + ")";
                                }
                            }
                        }

                        list.Add(new MenuItemEntry
                        {
                            Id = "shellnew::" + ext,
                            Kind = "ShellNew",
                            TypeTag = "[新建]",
                            DisplayName = friendly,
                            RawName = ext,
                            IsEnabled = isEnabled,
                            Clsid = "",
                            RegPath = @"HKCR\" + matchedPath,
                            FilePath = "",
                            InfoText = @"HKCR\" + matchedPath
                        });
                    }
                }
            }
            else if (category.Kind == "SendTo")
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\SendTo");
                if (Directory.Exists(dir))
                {
                    string[] files = Directory.GetFiles(dir);
                    Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                    foreach (string f in files)
                    {
                        string name = Path.GetFileName(f);
                        if (string.Equals(name, "desktop.ini", StringComparison.OrdinalIgnoreCase)) continue;
                        bool isHidden = ((File.GetAttributes(f) & FileAttributes.Hidden) != 0);
                        list.Add(new MenuItemEntry
                        {
                            Id = "sendto::" + f,
                            Kind = "FileAttr",
                            TypeTag = "[发送到]",
                            DisplayName = Path.GetFileNameWithoutExtension(f),
                            RawName = name,
                            IsEnabled = !isHidden,
                            Clsid = "",
                            RegPath = f,
                            FilePath = f,
                            InfoText = f
                        });
                    }
                }
            }
            else if (category.Kind == "OpenWith")
            {
                using (RegistryKey appsKey = hkcr.OpenSubKey("Applications"))
                {
                    if (appsKey != null)
                    {
                        string[] apps = appsKey.GetSubKeyNames();
                        Array.Sort(apps, StringComparer.OrdinalIgnoreCase);
                        foreach (string app in apps)
                        {
                            using (RegistryKey ak = appsKey.OpenSubKey(app))
                            {
                                if (ak == null) continue;
                                string cmdPath = "";
                                using (RegistryKey cmdKey = ak.OpenSubKey(@"shell\open\command"))
                                {
                                    if (cmdKey == null) continue;
                                    cmdPath = ResolveExePathFromCommand(cmdKey.GetValue("") as string);
                                }
                                string friendly = ak.GetValue("FriendlyAppName") as string;
                                friendly = string.IsNullOrWhiteSpace(friendly) ? app : ResolveIndirectString(friendly);
                                bool noOpenWith = (ak.GetValue("NoOpenWith") != null);
                                string regFull = @"HKCR\Applications\" + app;
                                list.Add(new MenuItemEntry
                                {
                                    Id = "openwith::" + app,
                                    Kind = "OpenWith",
                                    TypeTag = "[打开方式]",
                                    DisplayName = friendly + " (" + app + ")",
                                    RawName = app,
                                    IsEnabled = !noOpenWith,
                                    Clsid = "",
                                    RegPath = regFull,
                                    FilePath = cmdPath,
                                    InfoText = string.IsNullOrEmpty(cmdPath) ? regFull : (cmdPath + "   (" + regFull + ")")
                                });
                            }
                        }
                    }
                }
            }
            else if (category.Kind == "WinX")
            {
                string winxDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\Windows\WinX");
                if (Directory.Exists(winxDir))
                {
                    string[] files = Directory.GetFiles(winxDir, "*.lnk", SearchOption.AllDirectories);
                    Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                    foreach (string f in files)
                    {
                        bool isHidden = ((File.GetAttributes(f) & FileAttributes.Hidden) != 0);
                        string grp = Path.GetFileName(Path.GetDirectoryName(f));
                        string disp = Regex.Replace(Path.GetFileNameWithoutExtension(f), @"^\d+\s*-\s*", "");
                        list.Add(new MenuItemEntry
                        {
                            Id = "winx::" + f,
                            Kind = "FileAttr",
                            TypeTag = "[" + grp + "]",
                            DisplayName = disp,
                            RawName = Path.GetFileName(f),
                            IsEnabled = !isHidden,
                            Clsid = "",
                            RegPath = f,
                            FilePath = f,
                            InfoText = f
                        });
                    }
                }
            }

            return list;
        }
    }
}
