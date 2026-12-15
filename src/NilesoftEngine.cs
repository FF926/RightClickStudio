using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace RightClickStudio
{
    public static class NilesoftEngine
    {
        private const string BlockedSubKey = @"Software\Microsoft\Windows\CurrentVersion\Shell Extensions\Blocked";

        public static string DetectNilesoftDir()
        {
            string[] candidates = new string[]
            {
                @"C:\Program Files\Nilesoft Shell",
                @"C:\Program Files (x86)\Nilesoft Shell",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Nilesoft Shell")
            };
            foreach (string c in candidates)
            {
                if (Directory.Exists(c) && File.Exists(Path.Combine(c, "shell.exe"))) return c;
            }
            return @"C:\Program Files\Nilesoft Shell";
        }

        public static List<SysOrganizeDef> GetSysOrganizeDefs()
        {
            return new List<SysOrganizeDef>
            {
                new SysOrganizeDef("id.give_access_to",           "授予访问权限",       "共享给特定用户/局域网访问"),
                new SysOrganizeDef("id.restore_previous_versions", "还原以前的版本",     "系统卷影副本历史版本"),
                new SysOrganizeDef("id.include_in_library",       "包含到库中",         "添加到 Windows 文档/图片库"),
                new SysOrganizeDef("id.share",                    "共享 (Modern Share)","Win11 原生共享面板"),
                new SysOrganizeDef("id.send_to",                  "发送到",             "发送文件到快捷方式子菜单"),
                new SysOrganizeDef("id.print",                    "打印",               "直接发送到默认打印机"),
                new SysOrganizeDef("id.create_shortcut",          "创建快捷方式",       "在当前目录生成 .lnk"),
                new SysOrganizeDef("id.set_as_desktop_background","设为桌面背景",       "右键图片设为壁纸"),
                new SysOrganizeDef("id.cast_to_device",           "播放到设备 / 投屏",  "DLNA/无线投屏到电视设备"),
                new SysOrganizeDef("id.format",                   "格式化",             "磁盘/U盘格式化入口"),
                new SysOrganizeDef("id.eject",                    "弹出",               "弹出可移动磁盘/光驱")
            };
        }

        public static List<BuiltinModuleDef> GetBuiltinModuleDefs()
        {
            return new List<BuiltinModuleDef>
            {
                new BuiltinModuleDef("ModModify",     @"imports\modify.nss",      "modify.nss — 整理系统冗余菜单 (顶栏图标/折叠更多选项)"),
                new BuiltinModuleDef("ModTerminal",   @"imports\terminal.nss",    "terminal.nss — 终端菜单 (PowerShell / CMD / Terminal)"),
                new BuiltinModuleDef("ModFileManage", @"imports\file-manage.nss", "file-manage.nss — 文件管理快捷操作 (复制路径/属性等)"),
                new BuiltinModuleDef("ModDevelop",    @"imports\develop.nss",     "develop.nss — 开发工具菜单 (默认按住 Shift 显示)"),
                new BuiltinModuleDef("ModGoto",       @"imports\goto.nss",        "goto.nss — 「转到」系统常用目录与设置跳转"),
                new BuiltinModuleDef("ModTaskbar",    @"imports\taskbar.nss",     "taskbar.nss — 任务栏增强右键菜单")
            };
        }

        public static NilesoftFullState LoadConfig(string nilesoftDir, string rulesJsonPath)
        {
            NilesoftFullState cfg = new NilesoftFullState();
            cfg.Language = I18n.DetectDefaultLang();
            foreach (SysOrganizeDef sd in GetSysOrganizeDefs()) cfg.SysOrganize[sd.Id] = "default";

            string themePath = Path.Combine(nilesoftDir, @"imports\theme.nss");
            string shellPath = Path.Combine(nilesoftDir, "shell.nss");
            string customPath = Path.Combine(nilesoftDir, @"imports\custom.nss");

            if (File.Exists(themePath))
            {
                string t = File.ReadAllText(themePath, Encoding.UTF8);
                Match m;
                m = Regex.Match(t, @"dark\s*=\s*(auto|true|false)");
                if (m.Success) cfg.Dark = m.Groups[1].Value;
                m = Regex.Match(t, @"effect\s*=\s*(\d+)");
                if (m.Success) cfg.Effect = int.Parse(m.Groups[1].Value);
                m = Regex.Match(t, @"opacity\s*=\s*(\d+)");
                if (m.Success) cfg.Opacity = int.Parse(m.Groups[1].Value);
                m = Regex.Match(t, @"shadow\s*\{[^}]*enabled\s*=\s*(true|false)");
                if (m.Success) cfg.Shadow = (m.Groups[1].Value == "true");
                m = Regex.Match(t, @"border\s*\{[^}]*radius\s*=\s*(\d+)");
                if (m.Success) cfg.BorderRadius = int.Parse(m.Groups[1].Value);
                m = Regex.Match(t, @"border\s*\{[^}]*padding\s*=\s*\[\s*(\d+)\s*,\s*(\d+)\s*\]");
                if (m.Success) { cfg.BorderPadX = int.Parse(m.Groups[1].Value); cfg.BorderPadY = int.Parse(m.Groups[2].Value); }
                m = Regex.Match(t, @"item\s*\{[\s\S]*?radius\s*=\s*(\d+)");
                if (m.Success) cfg.ItemRadius = int.Parse(m.Groups[1].Value);
                m = Regex.Match(t, @"item\s*\{[\s\S]*?padding\s*=\s*\[\s*(\d+)\s*,\s*(\d+)\s*\]");
                if (m.Success) { cfg.ItemPadX = int.Parse(m.Groups[1].Value); cfg.ItemPadY = int.Parse(m.Groups[2].Value); }
            }

            if (File.Exists(shellPath))
            {
                string s = File.ReadAllText(shellPath, Encoding.UTF8);
                Match md = Regex.Match(s, @"showdelay\s*=\s*(\d+)");
                if (md.Success) cfg.ShowDelay = int.Parse(md.Groups[1].Value);
                cfg.ModModify     = Regex.IsMatch(s, @"(?m)^\s*import\s+'imports/modify\.nss'");
                cfg.ModTerminal   = Regex.IsMatch(s, @"(?m)^\s*import\s+'imports/terminal\.nss'");
                cfg.ModFileManage = Regex.IsMatch(s, @"(?m)^\s*import\s+'imports/file-manage\.nss'");
                cfg.ModDevelop    = Regex.IsMatch(s, @"(?m)^\s*import\s+'imports/develop\.nss'");
                cfg.ModGoto       = Regex.IsMatch(s, @"(?m)^\s*import\s+'imports/goto\.nss'");
                cfg.ModTaskbar    = Regex.IsMatch(s, @"(?m)^\s*import\s+'imports/taskbar\.nss'");
            }

            if (File.Exists(rulesJsonPath))
            {
                try
                {
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    string raw = File.ReadAllText(rulesJsonPath, Encoding.UTF8);
                    AppRulesJson j = js.Deserialize<AppRulesJson>(raw);
                    if (j != null)
                    {
                        if (!string.IsNullOrWhiteSpace(j.Language)) cfg.Language = I18n.NormalizeLang(j.Language);
                        if (j.HideKeywords != null) cfg.HideKeywords = j.HideKeywords;
                        if (j.ShiftOnlyKeywords != null) cfg.ShiftOnlyKeywords = j.ShiftOnlyKeywords;
                        if (j.SysOrganize != null)
                        {
                            foreach (KeyValuePair<string, string> kv in j.SysOrganize) cfg.SysOrganize[kv.Key] = kv.Value;
                        }
                        if (j.DynamicItems != null) cfg.DynamicItems = j.DynamicItems;
                        if (j.GotoBuiltins != null) cfg.GotoBuiltins = j.GotoBuiltins;
                        if (j.GotoDirs != null) cfg.GotoDirs = j.GotoDirs;
                        if (j.QuickActions != null) cfg.QuickActions = j.QuickActions;
                        if (j.ThemeExt != null)
                        {
                            cfg.ImageEnabled = j.ThemeExt.ImageEnabled;
                            cfg.FontName     = j.ThemeExt.FontName ?? "";
                            cfg.FontSize     = j.ThemeExt.FontSize ?? "";
                            cfg.BgColor      = string.IsNullOrWhiteSpace(j.ThemeExt.BgColor) ? "auto" : j.ThemeExt.BgColor;
                            cfg.BorderColor  = string.IsNullOrWhiteSpace(j.ThemeExt.BorderColor) ? "auto" : j.ThemeExt.BorderColor;
                            cfg.TextNormal   = string.IsNullOrWhiteSpace(j.ThemeExt.TextNormal) ? "auto" : j.ThemeExt.TextNormal;
                            cfg.TextSelect   = string.IsNullOrWhiteSpace(j.ThemeExt.TextSelect) ? "auto" : j.ThemeExt.TextSelect;
                            cfg.BackSelect   = string.IsNullOrWhiteSpace(j.ThemeExt.BackSelect) ? "auto" : j.ThemeExt.BackSelect;
                            cfg.SepColor     = string.IsNullOrWhiteSpace(j.ThemeExt.SepColor) ? "auto" : j.ThemeExt.SepColor;
                        }
                    }
                }
                catch { }
            }
            else if (File.Exists(customPath))
            {
                string c = File.ReadAllText(customPath, Encoding.UTF8);
                Match m = Regex.Match(c, @"remove\s*\(\s*find\s*=\s*""([^""]*)""\s*\)");
                if (m.Success)
                {
                    foreach (string kw in m.Groups[1].Value.Split('|'))
                    {
                        if (!string.IsNullOrWhiteSpace(kw)) cfg.HideKeywords.Add(kw.Trim());
                    }
                }
            }

            return cfg;
        }

        public static void SaveRulesJson(NilesoftFullState state, string rulesJsonPath)
        {
            string dir = Path.GetDirectoryName(rulesJsonPath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            AppRulesJson obj = new AppRulesJson
            {
                Language = state.Language,
                HideKeywords = state.HideKeywords,
                ShiftOnlyKeywords = state.ShiftOnlyKeywords,
                SysOrganize = state.SysOrganize,
                DynamicItems = state.DynamicItems,
                GotoBuiltins = state.GotoBuiltins,
                GotoDirs = state.GotoDirs,
                QuickActions = state.QuickActions,
                ThemeExt = new ThemeExtState
                {
                    ImageEnabled = state.ImageEnabled,
                    FontName = state.FontName,
                    FontSize = state.FontSize,
                    BgColor = state.BgColor,
                    BorderColor = state.BorderColor,
                    TextNormal = state.TextNormal,
                    TextSelect = state.TextSelect,
                    BackSelect = state.BackSelect,
                    SepColor = state.SepColor
                }
            };
            JavaScriptSerializer js = new JavaScriptSerializer();
            File.WriteAllText(rulesJsonPath, js.Serialize(obj), Encoding.UTF8);
        }

        public static void UpdateLanguageOnly(string nilesoftDir, string rulesJsonPath, string lang)
        {
            try
            {
                string norm = I18n.NormalizeLang(lang);
                if (!File.Exists(rulesJsonPath))
                {
                    NilesoftFullState baseState = LoadConfig(nilesoftDir, rulesJsonPath);
                    baseState.Language = norm;
                    SaveRulesJson(baseState, rulesJsonPath);
                    return;
                }
                JavaScriptSerializer js = new JavaScriptSerializer();
                AppRulesJson obj = js.Deserialize<AppRulesJson>(File.ReadAllText(rulesJsonPath, Encoding.UTF8));
                if (obj == null)
                {
                    NilesoftFullState baseState = LoadConfig(nilesoftDir, rulesJsonPath);
                    baseState.Language = norm;
                    SaveRulesJson(baseState, rulesJsonPath);
                    return;
                }
                obj.Language = norm;
                string dir = Path.GetDirectoryName(rulesJsonPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(rulesJsonPath, js.Serialize(obj), Encoding.UTF8);
            }
            catch { }
        }

        private static string FormatNssColor(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return "auto";
            string v = val.Trim();
            return (v == "" || v.Equals("auto", StringComparison.OrdinalIgnoreCase)) ? "auto" : v;
        }

        public static void BuildFiles(NilesoftFullState state, out string themeText, out string shellText, out string customText)
        {
            string bgCol  = FormatNssColor(state.BgColor);
            string bdCol  = FormatNssColor(state.BorderColor);
            string txNorm = FormatNssColor(state.TextNormal);
            string txSel  = FormatNssColor(state.TextSelect);
            string bkSel  = FormatNssColor(state.BackSelect);
            string sepCol = FormatNssColor(state.SepColor);
            string imgEn  = state.ImageEnabled ? "true" : "false";
            string shEn   = state.Shadow ? "true" : "false";

            StringBuilder fontSb = new StringBuilder();
            int fs;
            bool hasFontSize = int.TryParse((state.FontSize ?? "").Trim(), out fs);
            if (!string.IsNullOrWhiteSpace(state.FontName) || hasFontSize)
            {
                fontSb.AppendLine();
                fontSb.AppendLine("\tfont");
                fontSb.AppendLine("\t{");
                if (!string.IsNullOrWhiteSpace(state.FontName))
                    fontSb.AppendLine(string.Format("\t\tname=\"{0}\"", state.FontName.Trim().Replace("\"", "\\\"")));
                if (hasFontSize)
                    fontSb.AppendLine(string.Format("\t\tsize={0}", fs));
                fontSb.Append("\t}");
            }

            StringBuilder itemExtra = new StringBuilder();
            if (txNorm != "auto" || txSel != "auto")
            {
                itemExtra.AppendLine();
                itemExtra.AppendLine("\t\ttext");
                itemExtra.AppendLine("\t\t{");
                if (txNorm != "auto") itemExtra.AppendLine("\t\t\tnormal=" + txNorm);
                if (txSel != "auto")  itemExtra.AppendLine("\t\t\tselect=" + txSel);
                itemExtra.Append("\t\t}");
            }
            if (bkSel != "auto")
            {
                itemExtra.AppendLine();
                itemExtra.AppendLine("\t\tback");
                itemExtra.AppendLine("\t\t{");
                itemExtra.AppendLine("\t\t\tselect=" + bkSel);
                itemExtra.Append("\t\t}");
            }

            string sepBlock = (sepCol != "auto")
                ? ("\r\n\tseparator\r\n\t{\r\n\t\tcolor=" + sepCol + "\r\n\t}")
                : "";

            themeText = string.Format(
@"theme
{{
	name=""modern""
	dark={0}{1}

	background
	{{
		color={2}
		opacity={3}
		effect={4}
	}}

	border
	{{
		enabled=true
		size=1
		radius={5}
		color={6}
		padding=[{7}, {8}]
	}}

	shadow
	{{
		enabled={9}
	}}

	item
	{{
		radius={10}
		padding=[{11}, {12}]{13}
	}}{14}

	image.enabled={15}
	image.align=2
}}",
                state.Dark, fontSb.ToString(), bgCol, state.Opacity, state.Effect,
                state.BorderRadius, bdCol, state.BorderPadX, state.BorderPadY,
                shEn, state.ItemRadius, state.ItemPadX, state.ItemPadY, itemExtra.ToString(), sepBlock, imgEn);

            List<string> customLines = new List<string>();

            if (state.HideKeywords.Count > 0)
            {
                customLines.Add("// 1. 按文字隐藏");
                customLines.Add(string.Format("remove(find=\"{0}\")", string.Join("|", state.HideKeywords).Replace("\"", "\\\"")));
                customLines.Add("");
            }

            List<string> sysOrgLines = new List<string>();
            foreach (KeyValuePair<string, string> kv in state.SysOrganize)
            {
                if (kv.Value == "remove") sysOrgLines.Add(string.Format("modify(where=this.id=={0} vis=vis.remove)", kv.Key));
                else if (kv.Value == "more") sysOrgLines.Add(string.Format("modify(where=this.id=={0} menu=title.more_options)", kv.Key));
                else if (kv.Value == "shift") sysOrgLines.Add(string.Format("modify(where=this.id=={0} vis=key.shift())", kv.Key));
            }
            if (sysOrgLines.Count > 0)
            {
                customLines.Add("// 2. 系统冗余项整理");
                customLines.AddRange(sysOrgLines);
                customLines.Add("");
            }

            if (state.ShiftOnlyKeywords.Count > 0)
            {
                customLines.Add("// 3. 按住 Shift 才显示");
                foreach (string skw in state.ShiftOnlyKeywords)
                {
                    customLines.Add(string.Format("modify(find=\"{0}\" vis=key.shift())", skw.Replace("\"", "\\\"")));
                }
                customLines.Add("");
            }

            if (state.DynamicItems.Count > 0)
            {
                customLines.Add("// 4. 自定义条件动态菜单");
                foreach (DynamicItemRule d in state.DynamicItems)
                {
                    List<string> parts = new List<string>();
                    parts.Add("title='" + (d.Title ?? "").Replace("'", "''") + "'");
                    if (!string.IsNullOrWhiteSpace(d.Type) && d.Type != "*") parts.Add("type='" + d.Type + "'");
                    if (!string.IsNullOrWhiteSpace(d.Exts))
                    {
                        string[] rawExts = d.Exts.Split(new char[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        List<string> fmtExts = new List<string>();
                        foreach (string re in rawExts)
                        {
                            string e = re.Trim();
                            if (!e.StartsWith(".")) e = "." + e;
                            fmtExts.Add("'" + e + "'");
                        }
                        if (fmtExts.Count > 0)
                            parts.Add("where=str.equals(sel.file.ext, [" + string.Join(", ", fmtExts) + "])");
                    }
                    if (d.Admin) parts.Add("admin=true");
                    if (d.KeyMod == "shift") parts.Add("vis=key.shift()");
                    else if (d.KeyMod == "ctrl") parts.Add("vis=key.control()");
                    else if (d.KeyMod == "alt") parts.Add("vis=key.alt()");
                    if (!string.IsNullOrWhiteSpace(d.Image)) parts.Add("image='" + d.Image.Trim().Replace("'", "''") + "'");
                    else parts.Add("image=inherit");
                    parts.Add("cmd='" + (d.Cmd ?? "").Replace("'", "''") + "'");
                    if (!string.IsNullOrWhiteSpace(d.Args)) parts.Add("args='" + d.Args.Replace("'", "''") + "'");
                    customLines.Add("item(" + string.Join(" ", parts) + ")");
                }
                customLines.Add("");
            }

            QuickActionsState qa = state.QuickActions;
            List<string> qaLines = new List<string>();
            if (qa.Pwsh)
            {
                string adm = qa.PwshAdmin ? " admin=true" : "";
                qaLines.Add("item(type='dir|back|desktop' title='在此处打开 PowerShell 7'" + adm + " image=\\uE756 cmd='pwsh.exe' args='-NoExit -WorkingDirectory \"@sel.dir\"')");
            }
            if (qa.GitBash)
            {
                string gb = File.Exists(@"C:\App\Git\git-bash.exe") ? @"C:\App\Git\git-bash.exe"
                    : (File.Exists(@"C:\Program Files\Git\git-bash.exe") ? @"C:\Program Files\Git\git-bash.exe" : "git-bash.exe");
                qaLines.Add(string.Format("item(type='dir|back|desktop' title='在此处打开 Git Bash' image='{0}' cmd='{0}' args='--cd=\"@sel.dir\"')", gb));
            }
            if (qa.VsCode)
                qaLines.Add("item(type='*' where=sel.count>0||this.type==type.back title='用 VS Code 打开' image=[\\uE272, #22A7F2] cmd='code' args='\"@sel.path\"')");
            if (qa.Notepad)
                qaLines.Add("item(type='file' mode='single' title='用记事本打开' image=\\uE17A cmd='notepad.exe' args='\"@sel.path\"')");
            if (qa.CopyPath)
                qaLines.Add("item(where=sel.count>0 title='复制完整路径' image=\\uE8C8 cmd=command.copy(sel.path))");
            if (qa.CopyName)
                qaLines.Add("item(where=sel.count>0 title='仅复制文件名' image=\\uE8C8 cmd=command.copy(sel.file.name))");
            if (qa.FileSha256)
                qaLines.Add("item(type='file' mode='single' title='计算 SHA256 哈希' image=\\uE136 cmd='pwsh.exe' args='-NoExit -Command \"Get-FileHash ''@sel.path'' -Algorithm SHA256 | Format-List\"')");
            if (qa.FileMd5)
                qaLines.Add("item(type='file' mode='single' title='计算 MD5 哈希' image=\\uE136 cmd='pwsh.exe' args='-NoExit -Command \"Get-FileHash ''@sel.path'' -Algorithm MD5 | Format-List\"')");
            if (qa.RestartExplorer)
                qaLines.Add("item(type='desktop|taskbar' title='重启资源管理器' image=\\uE149 cmd=command.restart_explorer)");
            if (qa.RefreshIcon)
                qaLines.Add("item(type='desktop|taskbar' title='刷新桌面与图标缓存' image=\\uE149 cmd='ie4uinit.exe' args='-show')");
            if (qa.SleepMonitor)
                qaLines.Add("item(type='desktop|taskbar' title='立即关闭显示器 (熄屏)' image=\\uE708 cmd='powershell.exe' args='-NoProfile -WindowStyle Hidden -Command \"(Add-Type -MemberDefinition ''[DllImport(\\\"user32.dll\\\")]public static extern int SendMessage(int h,int m,int w,int l);'' -Name M -PassThru)::SendMessage(0xffff,0x0112,0xf170,2)\"')");
            if (qa.ToggleTheme)
                qaLines.Add("item(type='desktop|taskbar' title='切换深色/浅色模式' image=\\uE0F3 cmd='powershell.exe' args='-NoProfile -WindowStyle Hidden -Command \"$p=''HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize''; $v=1-(Get-ItemPropertyValue $p AppsUseLightTheme); Set-ItemProperty $p AppsUseLightTheme $v; Set-ItemProperty $p SystemUsesLightTheme $v\"')");

            if (qaLines.Count > 0)
            {
                customLines.Add("// 5. 快捷工具箱");
                customLines.AddRange(qaLines);
                customLines.Add("");
            }

            GotoBuiltinsState gbState = state.GotoBuiltins;
            List<string> gotoEntries = new List<string>();
            if (gbState.AppData)   gotoEntries.Add("\titem(title='AppData 目录' image=inherit cmd=user.appdata)");
            if (gbState.Hosts)     gotoEntries.Add("\titem(title='hosts 文件目录' image=inherit cmd='@sys.bin\\drivers\\etc')");
            if (gbState.Startup)   gotoEntries.Add("\titem(title='开机启动项文件夹' image=inherit cmd='shell:startup')");
            if (gbState.Temp)      gotoEntries.Add("\titem(title='Temp 临时目录' image=inherit cmd=user.temp)");
            if (gbState.Downloads) gotoEntries.Add("\titem(title='下载目录' image=inherit cmd=user.downloads)");
            foreach (GotoDirRule g in state.GotoDirs)
            {
                gotoEntries.Add(string.Format("\titem(title='{0}' image=inherit cmd='{1}')",
                    (g.Title ?? "").Replace("'", "''"), (g.Path ?? "").Replace("'", "''")));
            }
            if (gotoEntries.Count > 0)
            {
                customLines.Add("// 6. 常用目录快速前往");
                customLines.Add("menu(type='*' where=window.is_taskbar||sel.count||this.type==type.back mode=mode.multiple title='常用目录' image=\\uE1F4)");
                customLines.Add("{");
                customLines.AddRange(gotoEntries);
                customLines.Add("}");
            }

            customText = string.Join("\r\n", customLines);
            bool hasCustom = !string.IsNullOrWhiteSpace(customText);

            shellText = string.Format(
@"settings
{{
	priority=1
	exclude.where = !process.is_explorer
	showdelay = {0}
	modify.remove.duplicate=1
	tip.enabled=true
}}

import 'imports/theme.nss'
import 'imports/images.nss'

{1}

menu(mode=""multiple"" title=""Pin/Unpin"" image=icon.pin)
{{
}}

menu(mode=""multiple"" title=title.more_options image=icon.more_options)
{{
}}

{2}
{3}
{4}
{5}
{6}
{7}",
                state.ShowDelay,
                ModLine(state.ModModify, "imports/modify.nss"),
                ModLine(state.ModTerminal, "imports/terminal.nss"),
                ModLine(state.ModFileManage, "imports/file-manage.nss"),
                ModLine(state.ModDevelop, "imports/develop.nss"),
                ModLine(state.ModGoto, "imports/goto.nss"),
                ModLine(state.ModTaskbar, "imports/taskbar.nss"),
                hasCustom ? "import 'imports/custom.nss'" : "// import 'imports/custom.nss'");
        }

        private static string ModLine(bool enabled, string file)
        {
            return enabled ? ("import '" + file + "'") : ("// import '" + file + "'");
        }

        private static string StripHkcrPrefix(string path)
        {
            if (path.StartsWith(@"HKCR\", StringComparison.OrdinalIgnoreCase)) return path.Substring(5);
            return path;
        }

        private static void CopyRegistryTree(RegistryKey src, RegistryKey dst)
        {
            foreach (string valName in src.GetValueNames())
            {
                dst.SetValue(valName, src.GetValue(valName), src.GetValueKind(valName));
            }
            foreach (string subName in src.GetSubKeyNames())
            {
                using (RegistryKey srcSub = src.OpenSubKey(subName))
                using (RegistryKey dstSub = dst.CreateSubKey(subName))
                {
                    if (srcSub != null && dstSub != null) CopyRegistryTree(srcSub, dstSub);
                }
            }
        }

        private static void RenameHkcrSubKey(string fullHkcrPath, string newLeafName)
        {
            string rel = StripHkcrPrefix(fullHkcrPath);
            int idx = rel.LastIndexOf('\\');
            if (idx <= 0) return;
            string parentRel = rel.Substring(0, idx);
            string oldLeaf = rel.Substring(idx + 1);
            if (string.Equals(oldLeaf, newLeafName, StringComparison.OrdinalIgnoreCase)) return;

            using (RegistryKey parent = Registry.ClassesRoot.OpenSubKey(parentRel, true))
            {
                if (parent == null) return;
                using (RegistryKey src = parent.OpenSubKey(oldLeaf))
                {
                    if (src == null) return;
                    using (RegistryKey dst = parent.CreateSubKey(newLeafName))
                    {
                        CopyRegistryTree(src, dst);
                    }
                }
                parent.DeleteSubKeyTree(oldLeaf, false);
            }
        }

        public static void ExecuteApplyPayload(string payloadJsonPath)
        {
            JavaScriptSerializer js = new JavaScriptSerializer();
            ApplyPayload payload = js.Deserialize<ApplyPayload>(File.ReadAllText(payloadJsonPath, Encoding.UTF8));
            if (payload == null) return;

            foreach (ApplyRegOp op in payload.RegOps)
            {
                if (op.Op == "BlockClsid" && !string.IsNullOrEmpty(op.Clsid))
                {
                    using (RegistryKey k = Registry.CurrentUser.CreateSubKey(BlockedSubKey))
                    {
                        if (k != null) k.SetValue(op.Clsid, op.Value ?? "", RegistryValueKind.String);
                    }
                }
                else if (op.Op == "UnblockClsid" && !string.IsNullOrEmpty(op.Clsid))
                {
                    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(BlockedSubKey, true))
                    {
                        if (k != null) k.DeleteValue(op.Clsid, false);
                    }
                    using (RegistryKey k = Registry.LocalMachine.OpenSubKey(BlockedSubKey, true))
                    {
                        if (k != null) k.DeleteValue(op.Clsid, false);
                    }
                }
                else if (op.Op == "SetLegacyDisable")
                {
                    using (RegistryKey k = Registry.ClassesRoot.OpenSubKey(StripHkcrPrefix(op.SubKey), true))
                    {
                        if (k != null) k.SetValue("LegacyDisable", "", RegistryValueKind.String);
                    }
                }
                else if (op.Op == "ClearLegacyDisable")
                {
                    using (RegistryKey k = Registry.ClassesRoot.OpenSubKey(StripHkcrPrefix(op.SubKey), true))
                    {
                        if (k != null) k.DeleteValue("LegacyDisable", false);
                    }
                }
                else if (op.Op == "SetNoOpenWith")
                {
                    using (RegistryKey k = Registry.ClassesRoot.OpenSubKey(StripHkcrPrefix(op.SubKey), true))
                    {
                        if (k != null) k.SetValue("NoOpenWith", "", RegistryValueKind.String);
                    }
                }
                else if (op.Op == "ClearNoOpenWith")
                {
                    using (RegistryKey k = Registry.ClassesRoot.OpenSubKey(StripHkcrPrefix(op.SubKey), true))
                    {
                        if (k != null) k.DeleteValue("NoOpenWith", false);
                    }
                }
                else if (op.Op == "RenameShellNew")
                {
                    RenameHkcrSubKey(op.SubKey, op.TargetName);
                }
                else if (op.Op == "AddShellItem")
                {
                    string safeName = Regex.Replace(op.Title ?? "CustomItem", @"[\\/:*?""<>|]", "_");
                    string basePath = StripHkcrPrefix(op.SubKey) + @"\shell\" + safeName;
                    using (RegistryKey bk = Registry.ClassesRoot.CreateSubKey(basePath))
                    {
                        if (bk != null)
                        {
                            bk.SetValue("", op.Title ?? safeName, RegistryValueKind.String);
                            if (!string.IsNullOrWhiteSpace(op.Exe)) bk.SetValue("Icon", op.Exe, RegistryValueKind.String);
                            using (RegistryKey ck = bk.CreateSubKey("command"))
                            {
                                string cmdVal = string.Format("\"{0}\" {1}", op.Exe, op.Args ?? "").Trim();
                                if (ck != null) ck.SetValue("", cmdVal, RegistryValueKind.String);
                            }
                        }
                    }
                }
            }

            if (payload.WriteNilesoft && !string.IsNullOrWhiteSpace(payload.NilesoftDir) && Directory.Exists(payload.NilesoftDir))
            {
                if (!string.IsNullOrEmpty(payload.TempThemePath) && File.Exists(payload.TempThemePath))
                    File.Copy(payload.TempThemePath, Path.Combine(payload.NilesoftDir, @"imports\theme.nss"), true);
                if (!string.IsNullOrEmpty(payload.TempShellPath) && File.Exists(payload.TempShellPath))
                    File.Copy(payload.TempShellPath, Path.Combine(payload.NilesoftDir, "shell.nss"), true);
                if (!string.IsNullOrEmpty(payload.TempCustomPath) && File.Exists(payload.TempCustomPath))
                    File.Copy(payload.TempCustomPath, Path.Combine(payload.NilesoftDir, @"imports\custom.nss"), true);
            }

            if (payload.RestartShell && !string.IsNullOrWhiteSpace(payload.NilesoftDir))
            {
                string shellExe = Path.Combine(payload.NilesoftDir, "shell.exe");
                if (File.Exists(shellExe))
                {
                    Process p = Process.Start(new ProcessStartInfo(shellExe, "-restart") { UseShellExecute = false, CreateNoWindow = true });
                    if (p != null) p.WaitForExit(10000);
                }
            }
        }

        public static void ExecuteRestoreBackup(string backupDir, string nilesoftDir)
        {
            if (!Directory.Exists(nilesoftDir)) return;
            string bTheme = Path.Combine(backupDir, "theme.nss.bak");
            string bShell = Path.Combine(backupDir, "shell.nss.bak");
            string bCustom = Path.Combine(backupDir, "custom.nss.bak");

            if (File.Exists(bTheme))  File.Copy(bTheme,  Path.Combine(nilesoftDir, @"imports\theme.nss"), true);
            if (File.Exists(bShell))  File.Copy(bShell,  Path.Combine(nilesoftDir, "shell.nss"), true);
            if (File.Exists(bCustom)) File.Copy(bCustom, Path.Combine(nilesoftDir, @"imports\custom.nss"), true);

            string shellExe = Path.Combine(nilesoftDir, "shell.exe");
            if (File.Exists(shellExe))
            {
                Process p = Process.Start(new ProcessStartInfo(shellExe, "-restart") { UseShellExecute = false, CreateNoWindow = true });
                if (p != null) p.WaitForExit(10000);
            }
        }
    }
}
