using System;
using System.Collections.Generic;

namespace RightClickStudio
{
    public class CategoryDef
    {
        public string Key { get; set; }
        public string Label { get; set; }
        public string Kind { get; set; }
        public string Scope { get; set; }

        public CategoryDef(string key, string label, string kind, string scope)
        {
            Key = key;
            Label = label;
            Kind = kind;
            Scope = scope;
        }
    }

    public class SysOrganizeDef
    {
        public string Id { get; set; }
        public string Label { get; set; }
        public string Desc { get; set; }

        public SysOrganizeDef(string id, string label, string desc)
        {
            Id = id;
            Label = label;
            Desc = desc;
        }
    }

    public class BuiltinModuleDef
    {
        public string Key { get; set; }
        public string File { get; set; }
        public string Label { get; set; }

        public BuiltinModuleDef(string key, string file, string label)
        {
            Key = key;
            File = file;
            Label = label;
        }
    }

    public class MenuItemEntry
    {
        public string Id { get; set; }
        public string Kind { get; set; }
        public string TypeTag { get; set; }
        public string DisplayName { get; set; }
        public string RawName { get; set; }
        public bool IsEnabled { get; set; }
        public string Clsid { get; set; }
        public string RegPath { get; set; }
        public string FilePath { get; set; }
        public string InfoText { get; set; }
    }

    public class PendingChange
    {
        public MenuItemEntry Item { get; set; }
        public bool NewEnabled { get; set; }
    }

    public class PendingNewItem
    {
        public string Scope { get; set; }
        public string Title { get; set; }
        public string Exe { get; set; }
        public string Args { get; set; }
    }

    public class DynamicItemRule
    {
        public string Title { get; set; }
        public string Cmd { get; set; }
        public string Args { get; set; }
        public string Type { get; set; }
        public string Exts { get; set; }
        public string KeyMod { get; set; }
        public bool Admin { get; set; }
        public string Image { get; set; }

        public DynamicItemRule()
        {
            Title = "";
            Cmd = "";
            Args = "";
            Type = "*";
            Exts = "";
            KeyMod = "none";
            Image = "";
        }
    }

    public class GotoDirRule
    {
        public string Title { get; set; }
        public string Path { get; set; }
    }

    public class QuickActionsState
    {
        public bool Pwsh { get; set; }
        public bool PwshAdmin { get; set; }
        public bool GitBash { get; set; }
        public bool VsCode { get; set; }
        public bool Notepad { get; set; }
        public bool CopyPath { get; set; }
        public bool CopyName { get; set; }
        public bool FileSha256 { get; set; }
        public bool FileMd5 { get; set; }
        public bool RestartExplorer { get; set; }
        public bool RefreshIcon { get; set; }
        public bool SleepMonitor { get; set; }
        public bool ToggleTheme { get; set; }
    }

    public class GotoBuiltinsState
    {
        public bool AppData { get; set; }
        public bool Hosts { get; set; }
        public bool Startup { get; set; }
        public bool Temp { get; set; }
        public bool Downloads { get; set; }
    }

    public class ThemeExtState
    {
        public bool ImageEnabled { get; set; }
        public string FontName { get; set; }
        public string FontSize { get; set; }
        public string BgColor { get; set; }
        public string BorderColor { get; set; }
        public string TextNormal { get; set; }
        public string TextSelect { get; set; }
        public string BackSelect { get; set; }
        public string SepColor { get; set; }

        public ThemeExtState()
        {
            ImageEnabled = true;
            FontName = "";
            FontSize = "";
            BgColor = "auto";
            BorderColor = "auto";
            TextNormal = "auto";
            TextSelect = "auto";
            BackSelect = "auto";
            SepColor = "auto";
        }
    }

    public class AppRulesJson
    {
        public string Language { get; set; }
        public List<string> HideKeywords { get; set; }
        public List<string> ShiftOnlyKeywords { get; set; }
        public Dictionary<string, string> SysOrganize { get; set; }
        public List<DynamicItemRule> DynamicItems { get; set; }
        public GotoBuiltinsState GotoBuiltins { get; set; }
        public List<GotoDirRule> GotoDirs { get; set; }
        public QuickActionsState QuickActions { get; set; }
        public ThemeExtState ThemeExt { get; set; }

        public AppRulesJson()
        {
            HideKeywords = new List<string>();
            ShiftOnlyKeywords = new List<string>();
            SysOrganize = new Dictionary<string, string>();
            DynamicItems = new List<DynamicItemRule>();
            GotoBuiltins = new GotoBuiltinsState();
            GotoDirs = new List<GotoDirRule>();
            QuickActions = new QuickActionsState();
            ThemeExt = new ThemeExtState();
        }
    }

    public class NilesoftFullState
    {
        public string Language { get; set; }
        public string Dark { get; set; }
        public int Effect { get; set; }
        public int Opacity { get; set; }
        public int BorderRadius { get; set; }
        public int ItemRadius { get; set; }
        public int BorderPadX { get; set; }
        public int BorderPadY { get; set; }
        public int ItemPadX { get; set; }
        public int ItemPadY { get; set; }
        public int ShowDelay { get; set; }
        public bool Shadow { get; set; }
        public bool ImageEnabled { get; set; }
        public string FontName { get; set; }
        public string FontSize { get; set; }
        public string BgColor { get; set; }
        public string BorderColor { get; set; }
        public string TextNormal { get; set; }
        public string TextSelect { get; set; }
        public string BackSelect { get; set; }
        public string SepColor { get; set; }

        public bool ModModify { get; set; }
        public bool ModTerminal { get; set; }
        public bool ModFileManage { get; set; }
        public bool ModDevelop { get; set; }
        public bool ModGoto { get; set; }
        public bool ModTaskbar { get; set; }

        public List<string> HideKeywords { get; set; }
        public List<string> ShiftOnlyKeywords { get; set; }
        public Dictionary<string, string> SysOrganize { get; set; }
        public List<DynamicItemRule> DynamicItems { get; set; }
        public GotoBuiltinsState GotoBuiltins { get; set; }
        public List<GotoDirRule> GotoDirs { get; set; }
        public QuickActionsState QuickActions { get; set; }

        public NilesoftFullState()
        {
            Dark = "auto";
            Effect = 2;
            Opacity = 76;
            BorderRadius = 2;
            ItemRadius = 2;
            BorderPadX = 10;
            BorderPadY = 6;
            ItemPadX = 8;
            ItemPadY = 5;
            ShowDelay = 200;
            Shadow = true;
            ImageEnabled = true;
            FontName = "";
            FontSize = "";
            BgColor = "auto";
            BorderColor = "auto";
            TextNormal = "auto";
            TextSelect = "auto";
            BackSelect = "auto";
            SepColor = "auto";

            ModModify = true;
            ModTerminal = true;
            ModFileManage = true;
            ModDevelop = true;
            ModGoto = true;
            ModTaskbar = true;

            HideKeywords = new List<string>();
            ShiftOnlyKeywords = new List<string>();
            SysOrganize = new Dictionary<string, string>();
            DynamicItems = new List<DynamicItemRule>();
            GotoBuiltins = new GotoBuiltinsState();
            GotoDirs = new List<GotoDirRule>();
            QuickActions = new QuickActionsState();
        }
    }

    public class ApplyRegOp
    {
        public string Op { get; set; } // BlockClsid, UnblockClsid, SetLegacyDisable, ClearLegacyDisable, SetNoOpenWith, ClearNoOpenWith, RenameShellNew, AddShellItem
        public string Clsid { get; set; }
        public string Value { get; set; }
        public string SubKey { get; set; } // relative to HKCR
        public string TargetName { get; set; }
        public string Title { get; set; }
        public string Exe { get; set; }
        public string Args { get; set; }
    }

    public class ApplyPayload
    {
        public List<ApplyRegOp> RegOps { get; set; }
        public bool WriteNilesoft { get; set; }
        public string NilesoftDir { get; set; }
        public string TempThemePath { get; set; }
        public string TempShellPath { get; set; }
        public string TempCustomPath { get; set; }
        public bool RestartShell { get; set; }

        public ApplyPayload()
        {
            RegOps = new List<ApplyRegOp>();
        }
    }
}
