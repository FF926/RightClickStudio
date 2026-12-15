using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Xml;

namespace RightClickStudio
{
    public class MainWindow
    {
        private readonly string _appDir;
        private readonly string _rulesJsonPath;
        private readonly string _backupDir;
        private readonly string _nilesoftDir;

        private readonly Window _window;
        private readonly Button _btnNavContext, _btnNavToolbox, _btnNavDynamic, _btnNavTheme, _btnRefresh;
        private readonly ComboBox _cmbLang;
        private readonly Grid _viewContext, _viewDynamic, _viewTheme;
        private readonly ScrollViewer _viewToolbox;

        private readonly ListBox _lstCategories;
        private readonly TextBox _txtSearch;
        private readonly Button _btnNewItem;
        private readonly StackPanel _panelItems;
        private readonly TextBlock _txtStatusPath;

        private readonly CheckBox _chkQaPwsh, _chkQaPwshAdmin, _chkQaGitBash, _chkQaVsCode, _chkQaNotepad;
        private readonly CheckBox _chkQaCopyPath, _chkQaCopyName, _chkQaSha256, _chkQaMd5;
        private readonly CheckBox _chkQaRestart, _chkQaRefreshIcon, _chkQaSleepMonitor, _chkQaTheme;
        private readonly Button _btnAddGoto;
        private readonly StackPanel _panelGotoDirs;
        private readonly CheckBox _chkGotoAppData, _chkGotoHosts, _chkGotoStartup, _chkGotoTemp, _chkGotoDownloads;

        private readonly Button _btnAddDyn;
        private readonly StackPanel _panelDynItems;

        private readonly ComboBox _cmbDark, _cmbEffect;
        private readonly Slider _sldOpacity, _sldBorderRadius, _sldItemRadius;
        private readonly TextBlock _txtOpacity, _txtBorderRadius, _txtItemRadius;
        private readonly TextBox _txtBorderPadX, _txtBorderPadY, _txtItemPadX, _txtItemPadY, _txtShowDelay;
        private readonly CheckBox _chkShadow, _chkImageEnabled;
        private readonly TextBox _txtFontName, _txtFontSize;
        private readonly TextBox _txtBgColor, _txtBorderColor, _txtTextNormal, _txtTextSelect, _txtBackSelect, _txtSepColor;
        private readonly Button _btnPickBgColor, _btnResetBgColor, _btnPickBorderColor, _btnResetBorderColor;
        private readonly Button _btnPickTextNormal, _btnResetTextNormal, _btnPickTextSelect, _btnResetTextSelect;
        private readonly Button _btnPickBackSelect, _btnResetBackSelect, _btnPickSepColor, _btnResetSepColor;

        private readonly WrapPanel _panelThemePresets;
        private readonly Border _previewMenuBorder, _previewHoverRow, _previewSep;
        private readonly Border _previewRow1, _previewRow3, _previewRow4, _previewRow5;
        private readonly DropShadowEffect _previewShadow, _previewSubShadow;
        private readonly TextBlock _previewIcon1, _previewIcon2, _previewIcon3, _previewIcon4, _previewIcon5;
        private readonly TextBlock _previewTxt1, _previewTxt2, _previewTxt3, _previewTxt4, _previewTxt5, _previewArrow2;
        private readonly Border _previewSubMenuBorder, _previewSubHoverRow, _previewSubSep;
        private readonly Border _previewSubRow1, _previewSubRow3, _previewSubRow4;
        private readonly TextBlock _previewSubIcon1, _previewSubIcon2, _previewSubIcon3, _previewSubIcon4;
        private readonly TextBlock _previewSubTxt1, _previewSubTxt2, _previewSubTxt3, _previewSubTxt4;
        private string _activePresetId = "";

        private readonly Button _btnOpenDir, _btnRestoreBackup, _btnSave, _btnClose;
        private readonly CheckBox _chkRestartExplorer;

        private readonly List<CategoryDef> _categories;
        private readonly Dictionary<string, PendingChange> _pendingChanges = new Dictionary<string, PendingChange>();
        private readonly List<PendingNewItem> _pendingNewItems = new List<PendingNewItem>();
        private readonly List<string> _hideKeywordsList = new List<string>();
        private readonly List<string> _shiftKeywordsList = new List<string>();
        private readonly Dictionary<string, string> _sysOrganizeState = new Dictionary<string, string>();
        private readonly Dictionary<string, bool> _modStates = new Dictionary<string, bool>();
        private readonly List<DynamicItemRule> _dynamicItemsList = new List<DynamicItemRule>();
        private readonly List<GotoDirRule> _gotoDirsList = new List<GotoDirRule>();

        private List<MenuItemEntry> _currentItems = new List<MenuItemEntry>();
        private CategoryDef _currentCategory;
        private bool _nilesoftDirty;
        private bool _isLoading;

        public MainWindow()
        {
            _appDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            _rulesJsonPath = Path.Combine(_appDir, "nilesoft_rules.json");
            _backupDir = Path.Combine(_appDir, "backup");
            _nilesoftDir = NilesoftEngine.DetectNilesoftDir();
            _categories = RegistryScanner.GetCategories();

            _window = LoadMainXaml();
            ApplyWindowChrome(_window);

            _btnNavContext = (Button)_window.FindName("BtnNavContext");
            _btnNavToolbox = (Button)_window.FindName("BtnNavToolbox");
            _btnNavDynamic = (Button)_window.FindName("BtnNavDynamic");
            _btnNavTheme = (Button)_window.FindName("BtnNavTheme");
            _btnRefresh = (Button)_window.FindName("BtnRefresh");
            _cmbLang = (ComboBox)_window.FindName("CmbLang");

            _viewContext = (Grid)_window.FindName("ViewContext");
            _viewToolbox = (ScrollViewer)_window.FindName("ViewToolbox");
            _viewDynamic = (Grid)_window.FindName("ViewDynamic");
            _viewTheme = (Grid)_window.FindName("ViewTheme");

            _lstCategories = (ListBox)_window.FindName("LstCategories");
            _txtSearch = (TextBox)_window.FindName("TxtSearch");
            _btnNewItem = (Button)_window.FindName("BtnNewItem");
            _panelItems = (StackPanel)_window.FindName("PanelItems");
            _txtStatusPath = (TextBlock)_window.FindName("TxtStatusPath");

            _chkQaPwsh = (CheckBox)_window.FindName("ChkQaPwsh");
            _chkQaPwshAdmin = (CheckBox)_window.FindName("ChkQaPwshAdmin");
            _chkQaGitBash = (CheckBox)_window.FindName("ChkQaGitBash");
            _chkQaVsCode = (CheckBox)_window.FindName("ChkQaVsCode");
            _chkQaNotepad = (CheckBox)_window.FindName("ChkQaNotepad");
            _chkQaCopyPath = (CheckBox)_window.FindName("ChkQaCopyPath");
            _chkQaCopyName = (CheckBox)_window.FindName("ChkQaCopyName");
            _chkQaSha256 = (CheckBox)_window.FindName("ChkQaSha256");
            _chkQaMd5 = (CheckBox)_window.FindName("ChkQaMd5");
            _chkQaRestart = (CheckBox)_window.FindName("ChkQaRestart");
            _chkQaRefreshIcon = (CheckBox)_window.FindName("ChkQaRefreshIcon");
            _chkQaSleepMonitor = (CheckBox)_window.FindName("ChkQaSleepMonitor");
            _chkQaTheme = (CheckBox)_window.FindName("ChkQaTheme");
            _btnAddGoto = (Button)_window.FindName("BtnAddGoto");
            _panelGotoDirs = (StackPanel)_window.FindName("PanelGotoDirs");
            _chkGotoAppData = (CheckBox)_window.FindName("ChkGotoAppData");
            _chkGotoHosts = (CheckBox)_window.FindName("ChkGotoHosts");
            _chkGotoStartup = (CheckBox)_window.FindName("ChkGotoStartup");
            _chkGotoTemp = (CheckBox)_window.FindName("ChkGotoTemp");
            _chkGotoDownloads = (CheckBox)_window.FindName("ChkGotoDownloads");

            _btnAddDyn = (Button)_window.FindName("BtnAddDyn");
            _panelDynItems = (StackPanel)_window.FindName("PanelDynItems");

            _cmbDark = (ComboBox)_window.FindName("CmbDark");
            _cmbEffect = (ComboBox)_window.FindName("CmbEffect");
            _sldOpacity = (Slider)_window.FindName("SldOpacity");
            _txtOpacity = (TextBlock)_window.FindName("TxtOpacity");
            _sldBorderRadius = (Slider)_window.FindName("SldBorderRadius");
            _txtBorderRadius = (TextBlock)_window.FindName("TxtBorderRadius");
            _sldItemRadius = (Slider)_window.FindName("SldItemRadius");
            _txtItemRadius = (TextBlock)_window.FindName("TxtItemRadius");
            _txtBorderPadX = (TextBox)_window.FindName("TxtBorderPadX");
            _txtBorderPadY = (TextBox)_window.FindName("TxtBorderPadY");
            _txtItemPadX = (TextBox)_window.FindName("TxtItemPadX");
            _txtItemPadY = (TextBox)_window.FindName("TxtItemPadY");
            _txtShowDelay = (TextBox)_window.FindName("TxtShowDelay");
            _chkShadow = (CheckBox)_window.FindName("ChkShadow");
            _chkImageEnabled = (CheckBox)_window.FindName("ChkImageEnabled");
            _txtFontName = (TextBox)_window.FindName("TxtFontName");
            _txtFontSize = (TextBox)_window.FindName("TxtFontSize");
            _txtBgColor = (TextBox)_window.FindName("TxtBgColor");
            _txtBorderColor = (TextBox)_window.FindName("TxtBorderColor");
            _txtTextNormal = (TextBox)_window.FindName("TxtTextNormal");
            _txtTextSelect = (TextBox)_window.FindName("TxtTextSelect");
            _txtBackSelect = (TextBox)_window.FindName("TxtBackSelect");
            _txtSepColor = (TextBox)_window.FindName("TxtSepColor");

            _btnPickBgColor = (Button)_window.FindName("BtnPickBgColor");
            _btnResetBgColor = (Button)_window.FindName("BtnResetBgColor");
            _btnPickBorderColor = (Button)_window.FindName("BtnPickBorderColor");
            _btnResetBorderColor = (Button)_window.FindName("BtnResetBorderColor");
            _btnPickTextNormal = (Button)_window.FindName("BtnPickTextNormal");
            _btnResetTextNormal = (Button)_window.FindName("BtnResetTextNormal");
            _btnPickTextSelect = (Button)_window.FindName("BtnPickTextSelect");
            _btnResetTextSelect = (Button)_window.FindName("BtnResetTextSelect");
            _btnPickBackSelect = (Button)_window.FindName("BtnPickBackSelect");
            _btnResetBackSelect = (Button)_window.FindName("BtnResetBackSelect");
            _btnPickSepColor = (Button)_window.FindName("BtnPickSepColor");
            _btnResetSepColor = (Button)_window.FindName("BtnResetSepColor");

            _panelThemePresets = (WrapPanel)_window.FindName("PanelThemePresets");
            _previewMenuBorder = (Border)_window.FindName("PreviewMenuBorder");
            _previewShadow = (DropShadowEffect)_window.FindName("PreviewShadow");
            _previewHoverRow = (Border)_window.FindName("PreviewHoverRow");
            _previewSep = (Border)_window.FindName("PreviewSep");
            _previewRow1 = (Border)_window.FindName("PreviewRow1");
            _previewRow3 = (Border)_window.FindName("PreviewRow3");
            _previewRow4 = (Border)_window.FindName("PreviewRow4");
            _previewRow5 = (Border)_window.FindName("PreviewRow5");
            _previewIcon1 = (TextBlock)_window.FindName("PreviewIcon1");
            _previewIcon2 = (TextBlock)_window.FindName("PreviewIcon2");
            _previewIcon3 = (TextBlock)_window.FindName("PreviewIcon3");
            _previewIcon4 = (TextBlock)_window.FindName("PreviewIcon4");
            _previewIcon5 = (TextBlock)_window.FindName("PreviewIcon5");
            _previewTxt1 = (TextBlock)_window.FindName("PreviewTxt1");
            _previewTxt2 = (TextBlock)_window.FindName("PreviewTxt2");
            _previewTxt3 = (TextBlock)_window.FindName("PreviewTxt3");
            _previewTxt4 = (TextBlock)_window.FindName("PreviewTxt4");
            _previewTxt5 = (TextBlock)_window.FindName("PreviewTxt5");
            _previewArrow2 = (TextBlock)_window.FindName("PreviewArrow2");

            _previewSubMenuBorder = (Border)_window.FindName("PreviewSubMenuBorder");
            _previewSubShadow = (DropShadowEffect)_window.FindName("PreviewSubShadow");
            _previewSubHoverRow = (Border)_window.FindName("PreviewSubHoverRow");
            _previewSubSep = (Border)_window.FindName("PreviewSubSep");
            _previewSubRow1 = (Border)_window.FindName("PreviewSubRow1");
            _previewSubRow3 = (Border)_window.FindName("PreviewSubRow3");
            _previewSubRow4 = (Border)_window.FindName("PreviewSubRow4");
            _previewSubIcon1 = (TextBlock)_window.FindName("PreviewSubIcon1");
            _previewSubIcon2 = (TextBlock)_window.FindName("PreviewSubIcon2");
            _previewSubIcon3 = (TextBlock)_window.FindName("PreviewSubIcon3");
            _previewSubIcon4 = (TextBlock)_window.FindName("PreviewSubIcon4");
            _previewSubTxt1 = (TextBlock)_window.FindName("PreviewSubTxt1");
            _previewSubTxt2 = (TextBlock)_window.FindName("PreviewSubTxt2");
            _previewSubTxt3 = (TextBlock)_window.FindName("PreviewSubTxt3");
            _previewSubTxt4 = (TextBlock)_window.FindName("PreviewSubTxt4");

            _btnOpenDir = (Button)_window.FindName("BtnOpenDir");
            _btnRestoreBackup = (Button)_window.FindName("BtnRestoreBackup");
            _chkRestartExplorer = (CheckBox)_window.FindName("ChkRestartExplorer");
            _btnSave = (Button)_window.FindName("BtnSave");
            _btnClose = (Button)_window.FindName("BtnClose");

            WireEvents();
            LoadNilesoftFields();

            foreach (CategoryDef cat in _categories)
            {
                ListBoxItem lbi = new ListBoxItem();
                lbi.Content = I18n.T("cat." + cat.Key, cat.Label);
                lbi.Tag = cat;
                lbi.Padding = new Thickness(12, 6, 12, 6);
                _lstCategories.Items.Add(lbi);
            }
            ApplyLanguage();
            _lstCategories.SelectedIndex = 0;
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private static ImageSource _cachedAppIcon;

        public static ImageSource GetAppIcon()
        {
            if (_cachedAppIcon != null) return _cachedAppIcon;
            try
            {
                DrawingVisual dv = new DrawingVisual();
                using (DrawingContext dc = dv.RenderOpen())
                {
                    Brush bg = new SolidColorBrush(Color.FromRgb(79, 125, 243));
                    Brush fg = Brushes.White;
                    Brush sub = new SolidColorBrush(Color.FromRgb(203, 219, 255));
                    dc.DrawRoundedRectangle(bg, null, new Rect(2, 2, 28, 28), 7, 7);
                    dc.DrawRoundedRectangle(fg, null, new Rect(8, 9, 16, 2.8), 1.4, 1.4);
                    dc.DrawRoundedRectangle(sub, null, new Rect(8, 14.6, 16, 2.8), 1.4, 1.4);
                    dc.DrawRoundedRectangle(fg, null, new Rect(8, 20.2, 11, 2.8), 1.4, 1.4);
                }
                RenderTargetBitmap rtb = new RenderTargetBitmap(32, 32, 96, 96, PixelFormats.Pbgra32);
                rtb.Render(dv);
                rtb.Freeze();
                _cachedAppIcon = rtb;
            }
            catch { }
            return _cachedAppIcon;
        }

        public static void ApplyWindowChrome(Window w)
        {
            if (w == null) return;
            try
            {
                ImageSource icon = GetAppIcon();
                if (icon != null) w.Icon = icon;
            }
            catch { }
            w.SourceInitialized += (s, e) =>
            {
                try
                {
                    IntPtr hwnd = new WindowInteropHelper(w).Handle;
                    if (hwnd == IntPtr.Zero) return;
                    int dark = 1;
                    DwmSetWindowAttribute(hwnd, 20, ref dark, 4);
                    DwmSetWindowAttribute(hwnd, 19, ref dark, 4);
                    int captionColor = 0x00261D1B; // #1B1D26 (COLORREF 0x00BBGGRR)
                    DwmSetWindowAttribute(hwnd, 35, ref captionColor, 4);
                    int textColor = 0x00F0E8E6;    // #E6E8F0
                    DwmSetWindowAttribute(hwnd, 36, ref textColor, 4);
                }
                catch { }
            };
        }

        public void Show()
        {
            Application app = new Application();
            app.Run(_window);
        }

        public string RunSelfTest()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Categories count: " + _categories.Count);
            string[] checkKeys = new string[] { "SysOrganize", "File", "Directory", "ShellNew", "SendTo", "OpenWith", "WinX", "HideText", "ShiftOnly", "BuiltinMods" };
            foreach (string key in checkKeys)
            {
                CategoryDef cat = _categories.Find(c => c.Key == key);
                LoadCategory(cat);
                sb.AppendLine(string.Format("Category [{0}] rows => {1}", cat.Label, _panelItems.Children.Count));
            }
            ApplyThemePreset("catppuccin_mocha");
            sb.AppendLine("Presets count: " + _panelThemePresets.Children.Count + ", Catppuccin SubHover: " + ((SolidColorBrush)_previewSubHoverRow.Background).Color.ToString());
            ApplyThemePreset("darkround");
            sb.AppendLine("Preset darkround HoverRow: " + ((SolidColorBrush)_previewHoverRow.Background).Color.ToString());
            NilesoftFullState st = BuildStateFromUI();
            st.SysOrganize["id.give_access_to"] = "remove";
            st.QuickActions.Pwsh = true;
            st.QuickActions.SleepMonitor = true;
            string tText, sText, cText;
            NilesoftEngine.BuildFiles(st, out tText, out sText, out cText);
            sb.AppendLine("Generated theme len: " + tText.Length + ", shell len: " + sText.Length + ", custom len: " + cText.Length);
            string origLang = I18n.CurrentLang;
            string[] testLangs = new string[] { I18n.LangZhCN, I18n.LangEn, I18n.LangZhTW, I18n.LangJa };
            foreach (string lg in testLangs)
            {
                _isLoading = true;
                I18n.SetLang(lg);
                SelectComboByTag(_cmbLang, lg);
                _isLoading = false;
                ApplyLanguage();
                sb.AppendLine(string.Format("Lang [{0}] => NavContext={1}, ThemeTitle={2}", lg, _btnNavContext.Content, _window.Title));
            }
            _isLoading = true;
            I18n.SetLang(origLang);
            SelectComboByTag(_cmbLang, origLang);
            _isLoading = false;
            ApplyLanguage();
            _window.Close();
            return sb.ToString();
        }

        private static void DoEvents(Dispatcher disp)
        {
            disp.Invoke(DispatcherPriority.ContextIdle, new Action(delegate { }));
            disp.Invoke(DispatcherPriority.Render, new Action(delegate { }));
        }

        private static void SaveVisualPng(FrameworkElement root, string filePath)
        {
            root.UpdateLayout();
            int w = Math.Max(1, (int)Math.Ceiling(root.ActualWidth));
            int h = Math.Max(1, (int)Math.Ceiling(root.ActualHeight));
            RenderTargetBitmap rtb = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(root);
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                encoder.Save(fs);
            }
        }

        public void CaptureScreenshots(string outDir)
        {
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
            _window.ShowActivated = false;
            _window.Show();
            FrameworkElement root = _window.Content as FrameworkElement;
            DoEvents(_window.Dispatcher);

            SwitchMainView("context");
            for (int i = 0; i < _lstCategories.Items.Count; i++)
            {
                ListBoxItem lbi = _lstCategories.Items[i] as ListBoxItem;
                if (lbi != null && ((CategoryDef)lbi.Tag).Key == "HideText") { _lstCategories.SelectedIndex = i; break; }
            }
            DoEvents(_window.Dispatcher);
            SaveVisualPng(root, Path.Combine(outDir, "01b-hide-text.png"));

            for (int i = 0; i < _lstCategories.Items.Count; i++)
            {
                ListBoxItem lbi = _lstCategories.Items[i] as ListBoxItem;
                if (lbi != null && ((CategoryDef)lbi.Tag).Key == "File") { _lstCategories.SelectedIndex = i; break; }
            }
            DoEvents(_window.Dispatcher);
            SaveVisualPng(root, Path.Combine(outDir, "01-cleaner.png"));

            SwitchMainView("toolbox");
            DoEvents(_window.Dispatcher);
            SaveVisualPng(root, Path.Combine(outDir, "02-toolbox.png"));

            SwitchMainView("dynamic");
            DoEvents(_window.Dispatcher);
            SaveVisualPng(root, Path.Combine(outDir, "03-dynamic.png"));

            SwitchMainView("theme");
            ApplyThemePreset("catppuccin_mocha");
            DoEvents(_window.Dispatcher);
            SaveVisualPng(root, Path.Combine(outDir, "04-theme-preview.png"));

            _window.Close();
        }

        private void WireEvents()
        {
            _lstCategories.SelectionChanged += (s, e) =>
            {
                ListBoxItem sel = _lstCategories.SelectedItem as ListBoxItem;
                if (sel != null) LoadCategory((CategoryDef)sel.Tag);
            };
            _txtSearch.TextChanged += (s, e) => { RenderItemList(); };

            _btnNavContext.Click += (s, e) => { SwitchMainView("context"); };
            _btnNavToolbox.Click += (s, e) => { SwitchMainView("toolbox"); };
            _btnNavDynamic.Click += (s, e) => { SwitchMainView("dynamic"); };
            _btnNavTheme.Click += (s, e) => { SwitchMainView("theme"); };

            _cmbLang.SelectionChanged += (s, e) =>
            {
                if (_isLoading) return;
                ComboBoxItem sel = _cmbLang.SelectedItem as ComboBoxItem;
                if (sel == null) return;
                string lang = sel.Tag.ToString();
                I18n.SetLang(lang);
                NilesoftEngine.UpdateLanguageOnly(_nilesoftDir, _rulesJsonPath, lang);
                ApplyLanguage();
            };

            _btnRefresh.Click += (s, e) =>
            {
                if (_viewContext.Visibility == Visibility.Visible && _currentCategory != null)
                    LoadCategory(_currentCategory);
                else
                    LoadNilesoftFields();
            };

            _btnNewItem.Click += (s, e) => { OnNewItemClick(); };
            _btnAddDyn.Click += (s, e) =>
            {
                DynamicItemRule d = Dialogs.ShowNewDynamicItemDialog(_window);
                if (d != null)
                {
                    _dynamicItemsList.Add(d);
                    _nilesoftDirty = true;
                    UpdateSaveBadge();
                    RenderDynAndGotoLists();
                }
            };
            _btnAddGoto.Click += (s, e) =>
            {
                using (System.Windows.Forms.FolderBrowserDialog fbd = new System.Windows.Forms.FolderBrowserDialog())
                {
                    fbd.Description = I18n.T("dlg.goto_pick_desc");
                    if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        string path = fbd.SelectedPath;
                        string leaf = Path.GetFileName(path);
                        if (string.IsNullOrWhiteSpace(leaf)) leaf = path;
                        _gotoDirsList.Add(new GotoDirRule { Title = leaf, Path = path });
                        _nilesoftDirty = true;
                        UpdateSaveBadge();
                        RenderDynAndGotoLists();
                    }
                }
            };

            BindColorPicker(_btnPickBgColor, _btnResetBgColor, _txtBgColor);
            BindColorPicker(_btnPickBorderColor, _btnResetBorderColor, _txtBorderColor);
            BindColorPicker(_btnPickTextNormal, _btnResetTextNormal, _txtTextNormal);
            BindColorPicker(_btnPickTextSelect, _btnResetTextSelect, _txtTextSelect);
            BindColorPicker(_btnPickBackSelect, _btnResetBackSelect, _txtBackSelect);
            BindColorPicker(_btnPickSepColor, _btnResetSepColor, _txtSepColor);

            _sldOpacity.ValueChanged += (s, e) => { _txtOpacity.Text = ((int)_sldOpacity.Value).ToString(); MarkNilesoftDirty(); };
            _sldBorderRadius.ValueChanged += (s, e) => { _txtBorderRadius.Text = ((int)_sldBorderRadius.Value).ToString(); MarkNilesoftDirty(); };
            _sldItemRadius.ValueChanged += (s, e) => { _txtItemRadius.Text = ((int)_sldItemRadius.Value).ToString(); MarkNilesoftDirty(); };
            _cmbDark.SelectionChanged += (s, e) => { MarkNilesoftDirty(); };
            _cmbEffect.SelectionChanged += (s, e) => { MarkNilesoftDirty(); };

            TextBox[] tbs = new TextBox[] { _txtBorderPadX, _txtBorderPadY, _txtItemPadX, _txtItemPadY, _txtShowDelay, _txtFontName, _txtFontSize, _txtBgColor, _txtBorderColor, _txtTextNormal, _txtTextSelect, _txtBackSelect, _txtSepColor };
            foreach (TextBox tb in tbs) tb.TextChanged += (s, e) => { MarkNilesoftDirty(); };

            CheckBox[] chks = new CheckBox[] { _chkShadow, _chkImageEnabled, _chkQaPwsh, _chkQaPwshAdmin, _chkQaGitBash, _chkQaVsCode, _chkQaNotepad, _chkQaCopyPath, _chkQaCopyName, _chkQaSha256, _chkQaMd5, _chkQaRestart, _chkQaRefreshIcon, _chkQaSleepMonitor, _chkQaTheme, _chkGotoAppData, _chkGotoHosts, _chkGotoStartup, _chkGotoTemp, _chkGotoDownloads };
            foreach (CheckBox chk in chks) chk.Click += (s, e) => { MarkNilesoftDirty(); };

            _btnOpenDir.Click += (s, e) =>
            {
                if (Directory.Exists(_nilesoftDir)) Process.Start("explorer.exe", _nilesoftDir);
                else Process.Start("explorer.exe", _appDir);
            };
            _btnRestoreBackup.Click += (s, e) => { OnRestoreBackupClick(); };
            _btnSave.Click += (s, e) => { OnSaveClick(); };
            _btnClose.Click += (s, e) => { _window.Close(); };
        }

        private void BindColorPicker(Button pickBtn, Button resetBtn, TextBox box)
        {
            pickBtn.Click += (s, e) =>
            {
                using (System.Windows.Forms.ColorDialog cd = new System.Windows.Forms.ColorDialog())
                {
                    cd.FullOpen = true;
                    Color cur = TryParseColor(box.Text, Colors.CornflowerBlue);
                    cd.Color = System.Drawing.Color.FromArgb(cur.R, cur.G, cur.B);
                    if (cd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        box.Text = string.Format("#{0:X2}{1:X2}{2:X2}", cd.Color.R, cd.Color.G, cd.Color.B);
                    }
                }
            };
            resetBtn.Click += (s, e) => { box.Text = "auto"; };
        }

        private void MarkNilesoftDirty()
        {
            UpdateThemePreview();
            if (!_isLoading)
            {
                _nilesoftDirty = true;
                UpdateSaveBadge();
            }
        }

        private void UpdateSaveBadge()
        {
            int count = _pendingChanges.Count + _pendingNewItems.Count + (_nilesoftDirty ? 1 : 0);
            _btnSave.Content = (count > 0) ? I18n.F("btn.save_apply_count", count) : I18n.T("btn.save_apply");
        }

        private void SetTb(string name, string key)
        {
            TextBlock tb = _window.FindName(name) as TextBlock;
            if (tb != null) tb.Text = I18n.T(key);
        }

        private void SetBtn(string name, string key)
        {
            Button b = _window.FindName(name) as Button;
            if (b != null) b.Content = I18n.T(key);
        }

        private void SetComboItems(ComboBox cmb, string[] keys)
        {
            if (cmb == null) return;
            for (int i = 0; i < cmb.Items.Count && i < keys.Length; i++)
            {
                ComboBoxItem item = cmb.Items[i] as ComboBoxItem;
                if (item != null) item.Content = I18n.T(keys[i]);
            }
        }

        private static string TranslateTypeTag(string rawTag)
        {
            if (rawTag == "[静态菜单]") return I18n.T("tag.static");
            if (rawTag == "[DLL扩展]") return I18n.T("tag.dll");
            if (rawTag == "[新建]") return I18n.T("tag.shellnew");
            if (rawTag == "[发送到]") return I18n.T("tag.sendto");
            if (rawTag == "[打开方式]") return I18n.T("tag.openwith");
            return rawTag;
        }

        private void ApplyLanguage()
        {
            _window.Title = I18n.T("app.title");
            _btnNavContext.Content = I18n.T("nav.context");
            _btnNavToolbox.Content = I18n.T("nav.toolbox");
            _btnNavDynamic.Content = I18n.T("nav.dynamic");
            _btnNavTheme.Content = I18n.T("nav.theme");
            _btnRefresh.Content = I18n.T("nav.refresh");
            SetTb("TxtSubtitle", "nav.subtitle");

            _txtSearch.ToolTip = I18n.T("search.tooltip");

            foreach (object obj in _lstCategories.Items)
            {
                ListBoxItem lbi = obj as ListBoxItem;
                if (lbi != null && lbi.Tag is CategoryDef)
                {
                    CategoryDef cat = (CategoryDef)lbi.Tag;
                    lbi.Content = I18n.T("cat." + cat.Key, cat.Label);
                }
            }

            SetTb("TxtTbDevTitle", "tb.dev.title");
            SetTb("TxtTbFileTitle", "tb.file.title");
            SetTb("TxtTbSysTitle", "tb.sys.title");
            SetTb("TxtTbGotoTitle", "tb.goto.title");
            _chkQaPwsh.Content = I18n.T("qa.pwsh");
            _chkQaPwshAdmin.Content = I18n.T("qa.pwsh_admin");
            _chkQaGitBash.Content = I18n.T("qa.git_bash");
            _chkQaVsCode.Content = I18n.T("qa.vscode");
            _chkQaNotepad.Content = I18n.T("qa.notepad");
            _chkQaCopyPath.Content = I18n.T("qa.copy_path");
            _chkQaCopyName.Content = I18n.T("qa.copy_name");
            _chkQaSha256.Content = I18n.T("qa.sha256");
            _chkQaMd5.Content = I18n.T("qa.md5");
            _chkQaRestart.Content = I18n.T("qa.restart");
            _chkQaRefreshIcon.Content = I18n.T("qa.refresh_icon");
            _chkQaSleepMonitor.Content = I18n.T("qa.sleep_monitor");
            _chkQaTheme.Content = I18n.T("qa.theme");
            _btnAddGoto.Content = I18n.T("btn.add_goto");
            _chkGotoAppData.Content = I18n.T("goto.appdata");
            _chkGotoHosts.Content = I18n.T("goto.hosts");
            _chkGotoStartup.Content = I18n.T("goto.startup");
            _chkGotoTemp.Content = I18n.T("goto.temp");
            _chkGotoDownloads.Content = I18n.T("goto.downloads");

            SetTb("TxtDynDesc", "dyn.desc");
            _btnAddDyn.Content = I18n.T("dyn.btn_add");

            SetTb("TxtPresetsLabel", "theme.presets");
            RenderThemePresetCards();

            SetTb("TxtThemeMatTitle", "theme.mat_title");
            SetTb("TxtDarkModeLabel", "theme.dark_mode");
            SetComboItems(_cmbDark, new string[] { "theme.dark_auto", "theme.dark_dark", "theme.dark_light" });
            SetTb("TxtEffectLabel", "theme.effect");
            SetComboItems(_cmbEffect, new string[] { "theme.eff_2", "theme.eff_3", "theme.eff_1", "theme.eff_0" });
            SetTb("TxtOpacityLabel", "theme.opacity");
            SetTb("TxtBorderRadiusLabel", "theme.frame_radius");
            SetTb("TxtItemRadiusLabel", "theme.item_radius");
            SetTb("TxtBorderPadLabel", "theme.frame_pad");
            SetTb("TxtItemPadLabel", "theme.item_pad");
            SetTb("TxtShowDelayLabel", "theme.popup_delay");
            SetTb("TxtShowDelayHint", "theme.popup_delay_hint");
            _chkShadow.Content = I18n.T("theme.shadow");
            _chkImageEnabled.Content = I18n.T("theme.show_icon");

            SetTb("TxtThemeColorTitle", "theme.color_title");
            SetTb("TxtFontNameLabel", "theme.font_name");
            SetTb("TxtFontSizeLabel", "theme.font_size");
            SetTb("TxtBgColorLabel", "theme.bg_color");
            SetTb("TxtBorderColorLabel", "theme.border_color");
            SetTb("TxtTextNormalLabel", "theme.text_normal");
            SetTb("TxtTextSelectLabel", "theme.text_select");
            SetTb("TxtBackSelectLabel", "theme.bg_select");
            SetTb("TxtSepColorLabel", "theme.sep_color");
            _btnResetBgColor.Content = I18n.T("btn.auto_default");
            _btnResetBorderColor.Content = I18n.T("btn.auto_default");
            _btnResetTextNormal.Content = I18n.T("btn.auto_default");
            _btnResetTextSelect.Content = I18n.T("btn.auto_default");
            _btnResetBackSelect.Content = I18n.T("btn.auto_default");
            _btnResetSepColor.Content = I18n.T("btn.auto_default");

            SetTb("TxtPreviewTitle", "theme.preview_title");
            _previewTxt1.Text = I18n.T("prev.open");
            _previewTxt2.Text = I18n.T("prev.view");
            _previewTxt3.Text = I18n.T("prev.copy");
            _previewTxt4.Text = I18n.T("prev.pwsh");
            _previewTxt5.Text = I18n.T("prev.props");
            _previewSubTxt1.Text = I18n.T("prev.sub_large");
            _previewSubTxt2.Text = I18n.T("prev.sub_medium");
            _previewSubTxt3.Text = I18n.T("prev.sub_small");
            _previewSubTxt4.Text = I18n.T("prev.sub_auto");
            SetTb("TxtPreviewNote", "theme.preview_note");

            _btnOpenDir.Content = I18n.T("btn.open_dir");
            _btnRestoreBackup.Content = I18n.T("btn.restore");
            _chkRestartExplorer.Content = I18n.T("chk.restart_explorer");
            _btnClose.Content = I18n.T("btn.close");
            UpdateSaveBadge();

            RenderDynAndGotoLists();
            if (_currentCategory != null)
            {
                UpdateCategoryActionAndStatus();
                RenderItemList();
            }
            else
            {
                _txtStatusPath.Text = I18n.T("status.default_hint");
            }
        }

        private void SwitchMainView(string viewName)
        {
            _viewContext.Visibility = (viewName == "context") ? Visibility.Visible : Visibility.Collapsed;
            _viewToolbox.Visibility = (viewName == "toolbox") ? Visibility.Visible : Visibility.Collapsed;
            _viewDynamic.Visibility = (viewName == "dynamic") ? Visibility.Visible : Visibility.Collapsed;
            _viewTheme.Visibility   = (viewName == "theme")   ? Visibility.Visible : Visibility.Collapsed;

            Brush active = (Brush)new BrushConverter().ConvertFromString("#4F7DF3");
            Brush idle   = (Brush)new BrushConverter().ConvertFromString("#232634");
            Brush activeBd = (Brush)new BrushConverter().ConvertFromString("#628DF6");
            Brush idleBd   = (Brush)new BrushConverter().ConvertFromString("#2F3446");
            _btnNavContext.Background = (viewName == "context") ? active : idle;
            _btnNavToolbox.Background = (viewName == "toolbox") ? active : idle;
            _btnNavDynamic.Background = (viewName == "dynamic") ? active : idle;
            _btnNavTheme.Background   = (viewName == "theme")   ? active : idle;
            _btnNavContext.BorderBrush = (viewName == "context") ? activeBd : idleBd;
            _btnNavToolbox.BorderBrush = (viewName == "toolbox") ? activeBd : idleBd;
            _btnNavDynamic.BorderBrush = (viewName == "dynamic") ? activeBd : idleBd;
            _btnNavTheme.BorderBrush   = (viewName == "theme")   ? activeBd : idleBd;
        }

        private static Color TryParseColor(string hex, Color fallback)
        {
            string h = (hex ?? "").Trim();
            if (Regex.IsMatch(h, "^#[0-9A-Fa-f]{6}$") || Regex.IsMatch(h, "^#[0-9A-Fa-f]{8}$"))
            {
                try { return (Color)ColorConverter.ConvertFromString(h); } catch { }
            }
            return fallback;
        }

        private static void UpdateColorSwatch(Button btn, string text)
        {
            string t = (text ?? "").Trim();
            if (Regex.IsMatch(t, "^#[0-9A-Fa-f]{6}$") || Regex.IsMatch(t, "^#[0-9A-Fa-f]{8}$"))
            {
                try
                {
                    Color c = (Color)ColorConverter.ConvertFromString(t);
                    btn.Background = new SolidColorBrush(c);
                    return;
                }
                catch { }
            }
            btn.Background = (Brush)new BrushConverter().ConvertFromString("#444452");
        }

        private void UpdateThemePreview()
        {
            if (_previewMenuBorder == null) return;
            ComboBoxItem darkSel = _cmbDark.SelectedItem as ComboBoxItem;
            string darkTag = (darkSel != null) ? (string)darkSel.Tag : "auto";
            bool isLight = (darkTag == "false");

            Color defBg     = isLight ? Color.FromRgb(245, 245, 248) : Color.FromRgb(34, 34, 40);
            Color defBd     = isLight ? Color.FromArgb(70, 0, 0, 0) : Color.FromArgb(75, 255, 255, 255);
            Color defTxt    = isLight ? Color.FromRgb(30, 30, 36) : Color.FromRgb(236, 236, 240);
            Color defSelTxt = Color.FromRgb(255, 255, 255);
            Color defSelBg  = Color.FromRgb(45, 108, 223);
            Color defSep    = isLight ? Color.FromArgb(45, 0, 0, 0) : Color.FromArgb(55, 255, 255, 255);

            int opVal = Math.Max(20, Math.Min(100, (int)_sldOpacity.Value));
            ComboBoxItem effSel = _cmbEffect.SelectedItem as ComboBoxItem;
            int effTag = (effSel != null) ? int.Parse(effSel.Tag.ToString()) : 2;
            byte alpha = (effTag == 0) ? (byte)255 : (byte)Math.Round(255.0 * (opVal / 100.0));

            Color bgCol = TryParseColor(_txtBgColor.Text, defBg);
            bgCol.A = alpha;
            SolidColorBrush bgBrush = new SolidColorBrush(bgCol);
            SolidColorBrush bdBrush = new SolidColorBrush(TryParseColor(_txtBorderColor.Text, defBd));
            CornerRadius frameRadius = new CornerRadius((int)_sldBorderRadius.Value * 4);

            _previewMenuBorder.Background = bgBrush;
            _previewMenuBorder.BorderBrush = bdBrush;
            _previewMenuBorder.CornerRadius = frameRadius;
            _previewSubMenuBorder.Background = bgBrush;
            _previewSubMenuBorder.BorderBrush = bdBrush;
            _previewSubMenuBorder.CornerRadius = frameRadius;

            int bpX = 10, bpY = 6, parsed;
            if (int.TryParse(_txtBorderPadX.Text, out parsed)) bpX = Math.Min(24, Math.Max(0, parsed));
            if (int.TryParse(_txtBorderPadY.Text, out parsed)) bpY = Math.Min(24, Math.Max(0, parsed));
            Thickness framePad = new Thickness(bpX, bpY, bpX, bpY);
            _previewMenuBorder.Padding = framePad;
            _previewSubMenuBorder.Padding = framePad;

            CornerRadius itemRadius = new CornerRadius((int)_sldItemRadius.Value * 3);
            _previewHoverRow.CornerRadius = itemRadius;
            _previewSubHoverRow.CornerRadius = itemRadius;
            int ipX = 8, ipY = 5;
            if (int.TryParse(_txtItemPadX.Text, out parsed)) ipX = Math.Min(24, Math.Max(0, parsed));
            if (int.TryParse(_txtItemPadY.Text, out parsed)) ipY = Math.Min(20, Math.Max(0, parsed));
            Thickness itemThick = new Thickness(ipX, ipY, ipX, ipY);
            _previewRow1.Padding = itemThick;
            _previewHoverRow.Padding = itemThick;
            _previewRow3.Padding = itemThick;
            _previewRow4.Padding = itemThick;
            _previewRow5.Padding = itemThick;
            _previewSubRow1.Padding = itemThick;
            _previewSubHoverRow.Padding = itemThick;
            _previewSubRow3.Padding = itemThick;
            _previewSubRow4.Padding = itemThick;

            SolidColorBrush txtNormBrush = new SolidColorBrush(TryParseColor(_txtTextNormal.Text, defTxt));
            SolidColorBrush txtSelBrush = new SolidColorBrush(TryParseColor(_txtTextSelect.Text, defSelTxt));
            SolidColorBrush backSelBrush = new SolidColorBrush(TryParseColor(_txtBackSelect.Text, defSelBg));
            SolidColorBrush sepBrush = new SolidColorBrush(TryParseColor(_txtSepColor.Text, defSep));

            _previewTxt1.Foreground = txtNormBrush;
            _previewTxt3.Foreground = txtNormBrush;
            _previewTxt4.Foreground = txtNormBrush;
            _previewTxt5.Foreground = txtNormBrush;
            _previewTxt2.Foreground = txtSelBrush;
            _previewArrow2.Foreground = txtSelBrush;
            _previewHoverRow.Background = backSelBrush;
            _previewSep.Background = sepBrush;

            _previewSubTxt1.Foreground = txtNormBrush;
            _previewSubTxt3.Foreground = txtNormBrush;
            _previewSubTxt4.Foreground = txtNormBrush;
            _previewSubTxt2.Foreground = txtSelBrush;
            _previewSubHoverRow.Background = backSelBrush;
            _previewSubSep.Background = sepBrush;

            double shOp = (_chkShadow.IsChecked == true) ? 0.55 : 0.0;
            _previewShadow.Opacity = shOp;
            _previewSubShadow.Opacity = shOp;

            Visibility icVis = (_chkImageEnabled.IsChecked == true) ? Visibility.Visible : Visibility.Collapsed;
            TextBlock[] icons = new TextBlock[]
            {
                _previewIcon1, _previewIcon2, _previewIcon3, _previewIcon4, _previewIcon5,
                _previewSubIcon1, _previewSubIcon2, _previewSubIcon3, _previewSubIcon4
            };
            foreach (TextBlock ic in icons) ic.Visibility = icVis;

            int fSize = 12;
            if (int.TryParse(_txtFontSize.Text, out parsed)) fSize = Math.Max(9, Math.Min(20, parsed));
            FontFamily ff = new FontFamily("Microsoft YaHei UI");
            if (!string.IsNullOrWhiteSpace(_txtFontName.Text))
            {
                try { ff = new FontFamily(_txtFontName.Text.Trim()); } catch { }
            }
            TextBlock[] txts = new TextBlock[]
            {
                _previewTxt1, _previewTxt2, _previewTxt3, _previewTxt4, _previewTxt5, _previewArrow2,
                _previewSubTxt1, _previewSubTxt2, _previewSubTxt3, _previewSubTxt4
            };
            foreach (TextBlock t in txts) { t.FontSize = fSize; t.FontFamily = ff; }

            UpdateColorSwatch(_btnPickBgColor, _txtBgColor.Text);
            UpdateColorSwatch(_btnPickBorderColor, _txtBorderColor.Text);
            UpdateColorSwatch(_btnPickTextNormal, _txtTextNormal.Text);
            UpdateColorSwatch(_btnPickTextSelect, _txtTextSelect.Text);
            UpdateColorSwatch(_btnPickBackSelect, _txtBackSelect.Text);
            UpdateColorSwatch(_btnPickSepColor, _txtSepColor.Text);
        }

        private void SelectComboByTag(ComboBox cmb, string tag)
        {
            foreach (ComboBoxItem item in cmb.Items)
            {
                if (string.Equals(item.Tag.ToString(), tag, StringComparison.OrdinalIgnoreCase))
                {
                    cmb.SelectedItem = item;
                    return;
                }
            }
        }

        private void RenderThemePresetCards()
        {
            if (_panelThemePresets == null) return;
            _panelThemePresets.Children.Clear();
            BrushConverter bc = new BrushConverter();
            foreach (ThemePresetDef p in ThemePresets.GetAll())
            {
                bool isSel = string.Equals(_activePresetId, p.Id, StringComparison.OrdinalIgnoreCase);
                Button btn = new Button
                {
                    Width = 212,
                    Margin = new Thickness(0, 0, 8, 8),
                    Padding = new Thickness(10, 8, 10, 8),
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Background = (Brush)bc.ConvertFromString(isSel ? "#27293D" : "#222532"),
                    BorderBrush = (Brush)bc.ConvertFromString(isSel ? "#8B5CF6" : "#32374A"),
                    BorderThickness = new Thickness(isSel ? 1.5 : 1.0),
                    Tag = p.Id
                };

                StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
                Border capsule = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    BorderBrush = (Brush)bc.ConvertFromString("#44FFFFFF"),
                    BorderThickness = new Thickness(1),
                    ClipToBounds = true,
                    Margin = new Thickness(0, 0, 8, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                StackPanel swStack = new StackPanel { Orientation = Orientation.Horizontal };
                if (p.Swatches != null)
                {
                    for (int i = 0; i < p.Swatches.Length; i++)
                    {
                        swStack.Children.Add(new Border
                        {
                            Width = 8,
                            Height = 16,
                            Background = new SolidColorBrush(TryParseColor(p.Swatches[i], Colors.Gray))
                        });
                    }
                }
                capsule.Child = swStack;

                string label = string.IsNullOrEmpty(p.NameKey) ? p.FallbackName : I18n.T(p.NameKey, p.FallbackName);
                TextBlock tb = new TextBlock
                {
                    Text = label,
                    FontSize = 12,
                    Foreground = (Brush)bc.ConvertFromString(isSel ? "#FFFFFF" : "#DCE0EC"),
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    MaxWidth = 152,
                    VerticalAlignment = VerticalAlignment.Center
                };

                sp.Children.Add(capsule);
                sp.Children.Add(tb);
                btn.Content = sp;
                string idCopy = p.Id;
                btn.Click += (s, e) => { ApplyThemePreset(idCopy); };
                _panelThemePresets.Children.Add(btn);
            }
        }

        public void ApplyThemePreset(string presetName)
        {
            ThemePresetDef p = ThemePresets.FindById(presetName);
            if (p == null) return;
            _isLoading = true;
            SelectComboByTag(_cmbDark, p.Dark);
            SelectComboByTag(_cmbEffect, p.Effect.ToString());
            _sldOpacity.Value = p.Opacity;
            _sldBorderRadius.Value = p.BorderRadius;
            _sldItemRadius.Value = p.ItemRadius;
            _txtBorderPadX.Text = p.BorderPadX.ToString();
            _txtBorderPadY.Text = p.BorderPadY.ToString();
            _txtItemPadX.Text = p.ItemPadX.ToString();
            _txtItemPadY.Text = p.ItemPadY.ToString();
            _chkShadow.IsChecked = p.Shadow;
            _txtBgColor.Text = p.BgColor;
            _txtBorderColor.Text = p.BorderColor;
            _txtTextNormal.Text = p.TextNormal;
            _txtTextSelect.Text = p.TextSelect;
            _txtBackSelect.Text = p.BackSelect;
            _txtSepColor.Text = p.SepColor;
            _isLoading = false;

            _activePresetId = p.Id;
            RenderThemePresetCards();
            UpdateThemePreview();
            _nilesoftDirty = true;
            UpdateSaveBadge();
        }

        private void LoadNilesoftFields()
        {
            _isLoading = true;
            NilesoftFullState cfg = NilesoftEngine.LoadConfig(_nilesoftDir, _rulesJsonPath);
            I18n.SetLang(cfg.Language);
            SelectComboByTag(_cmbLang, I18n.CurrentLang);

            SelectComboByTag(_cmbDark, cfg.Dark);
            SelectComboByTag(_cmbEffect, cfg.Effect.ToString());
            _sldOpacity.Value = cfg.Opacity; _txtOpacity.Text = cfg.Opacity.ToString();
            _sldBorderRadius.Value = cfg.BorderRadius; _txtBorderRadius.Text = cfg.BorderRadius.ToString();
            _sldItemRadius.Value = cfg.ItemRadius; _txtItemRadius.Text = cfg.ItemRadius.ToString();
            _txtBorderPadX.Text = cfg.BorderPadX.ToString(); _txtBorderPadY.Text = cfg.BorderPadY.ToString();
            _txtItemPadX.Text = cfg.ItemPadX.ToString(); _txtItemPadY.Text = cfg.ItemPadY.ToString();
            _txtShowDelay.Text = cfg.ShowDelay.ToString();
            _chkShadow.IsChecked = cfg.Shadow;
            _chkImageEnabled.IsChecked = cfg.ImageEnabled;
            _txtFontName.Text = cfg.FontName; _txtFontSize.Text = cfg.FontSize;
            _txtBgColor.Text = cfg.BgColor; _txtBorderColor.Text = cfg.BorderColor;
            _txtTextNormal.Text = cfg.TextNormal; _txtTextSelect.Text = cfg.TextSelect;
            _txtBackSelect.Text = cfg.BackSelect; _txtSepColor.Text = cfg.SepColor;

            _modStates["ModModify"] = cfg.ModModify;
            _modStates["ModTerminal"] = cfg.ModTerminal;
            _modStates["ModFileManage"] = cfg.ModFileManage;
            _modStates["ModDevelop"] = cfg.ModDevelop;
            _modStates["ModGoto"] = cfg.ModGoto;
            _modStates["ModTaskbar"] = cfg.ModTaskbar;

            _sysOrganizeState.Clear();
            foreach (KeyValuePair<string, string> kv in cfg.SysOrganize) _sysOrganizeState[kv.Key] = kv.Value;

            _chkQaPwsh.IsChecked = cfg.QuickActions.Pwsh;
            _chkQaPwshAdmin.IsChecked = cfg.QuickActions.PwshAdmin;
            _chkQaGitBash.IsChecked = cfg.QuickActions.GitBash;
            _chkQaVsCode.IsChecked = cfg.QuickActions.VsCode;
            _chkQaNotepad.IsChecked = cfg.QuickActions.Notepad;
            _chkQaCopyPath.IsChecked = cfg.QuickActions.CopyPath;
            _chkQaCopyName.IsChecked = cfg.QuickActions.CopyName;
            _chkQaSha256.IsChecked = cfg.QuickActions.FileSha256;
            _chkQaMd5.IsChecked = cfg.QuickActions.FileMd5;
            _chkQaRestart.IsChecked = cfg.QuickActions.RestartExplorer;
            _chkQaRefreshIcon.IsChecked = cfg.QuickActions.RefreshIcon;
            _chkQaSleepMonitor.IsChecked = cfg.QuickActions.SleepMonitor;
            _chkQaTheme.IsChecked = cfg.QuickActions.ToggleTheme;

            _chkGotoAppData.IsChecked = cfg.GotoBuiltins.AppData;
            _chkGotoHosts.IsChecked = cfg.GotoBuiltins.Hosts;
            _chkGotoStartup.IsChecked = cfg.GotoBuiltins.Startup;
            _chkGotoTemp.IsChecked = cfg.GotoBuiltins.Temp;
            _chkGotoDownloads.IsChecked = cfg.GotoBuiltins.Downloads;

            _hideKeywordsList.Clear(); _hideKeywordsList.AddRange(cfg.HideKeywords);
            _shiftKeywordsList.Clear(); _shiftKeywordsList.AddRange(cfg.ShiftOnlyKeywords);
            _dynamicItemsList.Clear(); _dynamicItemsList.AddRange(cfg.DynamicItems);
            _gotoDirsList.Clear(); _gotoDirsList.AddRange(cfg.GotoDirs);

            RenderDynAndGotoLists();
            _nilesoftDirty = false;
            _isLoading = false;
            UpdateThemePreview();
            UpdateSaveBadge();
        }

        private Border CreateDeleteRowCard(string title, string tag, string tooltipText, RoutedEventHandler onDelete)
        {
            BrushConverter bc = new BrushConverter();
            Border b = new Border();
            b.Background = (Brush)bc.ConvertFromString("#1D202B");
            b.BorderBrush = (Brush)bc.ConvertFromString("#2B3040");
            b.BorderThickness = new Thickness(1);
            b.CornerRadius = new CornerRadius(8);
            b.Padding = new Thickness(14, 9, 14, 9);
            b.Margin = new Thickness(0, 0, 0, 7);
            b.ToolTip = tooltipText;

            Grid g = new Grid();
            ColumnDefinition c1 = new ColumnDefinition(); c1.Width = new GridLength(1, GridUnitType.Star);
            ColumnDefinition c2 = new ColumnDefinition(); c2.Width = GridLength.Auto;
            g.ColumnDefinitions.Add(c1); g.ColumnDefinitions.Add(c2);

            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            TextBlock lbl = new TextBlock { Text = title, FontSize = 13.5, Foreground = (Brush)bc.ConvertFromString("#EAEAEA") };
            TextBlock lt = new TextBlock { Text = "  " + tag, FontSize = 11.5, Foreground = (Brush)bc.ConvertFromString("#8C92A4") };
            sp.Children.Add(lbl); sp.Children.Add(lt);
            Grid.SetColumn(sp, 0);

            Button btn = new Button
            {
                Content = I18n.T("btn.delete"),
                Padding = new Thickness(10, 3, 10, 3),
                FontSize = 12,
                Background = (Brush)bc.ConvertFromString("#7A3434"),
                BorderBrush = (Brush)bc.ConvertFromString("#9A4444")
            };
            btn.Click += onDelete;
            Grid.SetColumn(btn, 1);

            g.Children.Add(sp); g.Children.Add(btn);
            b.Child = g;
            return b;
        }

        private void RenderDynAndGotoLists()
        {
            _panelDynItems.Children.Clear();
            for (int i = 0; i < _dynamicItemsList.Count; i++)
            {
                DynamicItemRule d = _dynamicItemsList[i];
                string whereDesc = I18n.T("dyn.where.all");
                if (d.Type == "file") whereDesc = I18n.T("dyn.where.file");
                else if (d.Type == "dir") whereDesc = I18n.T("dyn.where.dir");
                else if (d.Type == "back") whereDesc = I18n.T("dyn.where.back");
                else if (d.Type == "dir|back") whereDesc = I18n.T("dyn.where.dirback");
                else if (d.Type == "desktop") whereDesc = I18n.T("dyn.where.desktop");
                else if (d.Type == "taskbar") whereDesc = I18n.T("dyn.where.taskbar");
                if (!string.IsNullOrEmpty(d.Exts)) whereDesc += " [" + d.Exts + "]";

                string keyDesc = "";
                if (d.KeyMod == "shift") keyDesc = I18n.T("dyn.key.shift");
                else if (d.KeyMod == "ctrl") keyDesc = I18n.T("dyn.key.ctrl");
                else if (d.KeyMod == "alt") keyDesc = I18n.T("dyn.key.alt");

                string admDesc = d.Admin ? I18n.T("dyn.admin_suffix") : "";
                string summary = whereDesc + keyDesc + " → " + d.Title + admDesc;
                int idx = i;
                _panelDynItems.Children.Add(CreateDeleteRowCard(summary, "[" + d.Cmd + "]", d.Cmd + " " + d.Args, (s, e) =>
                {
                    _dynamicItemsList.RemoveAt(idx);
                    _nilesoftDirty = true;
                    UpdateSaveBadge();
                    RenderDynAndGotoLists();
                }));
            }

            _panelGotoDirs.Children.Clear();
            for (int i = 0; i < _gotoDirsList.Count; i++)
            {
                GotoDirRule g = _gotoDirsList[i];
                int idx = i;
                _panelGotoDirs.Children.Add(CreateDeleteRowCard(g.Title, g.Path, g.Path, (s, e) =>
                {
                    _gotoDirsList.RemoveAt(idx);
                    _nilesoftDirty = true;
                    UpdateSaveBadge();
                    RenderDynAndGotoLists();
                }));
            }
        }

        private void UpdateCategoryActionAndStatus()
        {
            if (_currentCategory == null) return;
            if (_currentCategory.Kind == "SysOrganize")
            {
                _btnNewItem.Content = I18n.T("btn.new_item");
                _btnNewItem.IsEnabled = false;
                _txtStatusPath.Text = I18n.T("status.sysorg");
            }
            else if (_currentCategory.Kind == "BuiltinMods")
            {
                _btnNewItem.Content = I18n.T("btn.new_item");
                _btnNewItem.IsEnabled = false;
                _txtStatusPath.Text = I18n.T("status.builtin");
            }
            else if (_currentCategory.Kind == "HideText")
            {
                _btnNewItem.Content = I18n.T("btn.add_keyword");
                _btnNewItem.IsEnabled = true;
                _txtStatusPath.Text = I18n.F("status.hidetext", _hideKeywordsList.Count);
            }
            else if (_currentCategory.Kind == "ShiftOnly")
            {
                _btnNewItem.Content = I18n.T("btn.add_shiftonly");
                _btnNewItem.IsEnabled = true;
                _txtStatusPath.Text = I18n.F("status.shiftonly", _shiftKeywordsList.Count);
            }
            else
            {
                _btnNewItem.Content = I18n.T("btn.new_item");
                _btnNewItem.IsEnabled = (_currentCategory.Kind == "HKCR");
                string catLabel = I18n.T("cat." + _currentCategory.Key, _currentCategory.Label);
                _txtStatusPath.Text = I18n.F("status.cat_count", catLabel, _currentItems.Count);
            }
        }

        public void LoadCategory(CategoryDef category)
        {
            _currentCategory = category;
            if (category.Kind == "SysOrganize" || category.Kind == "BuiltinMods" || category.Kind == "HideText" || category.Kind == "ShiftOnly")
            {
                _currentItems = new List<MenuItemEntry>();
            }
            else
            {
                _currentItems = RegistryScanner.GetCategoryItems(category);
            }
            UpdateCategoryActionAndStatus();
            RenderItemList();
        }

        private void RenderItemList()
        {
            _panelItems.Children.Clear();
            string filter = _txtSearch.Text.Trim();
            BrushConverter bc = new BrushConverter();

            if (_currentCategory != null && _currentCategory.Kind == "SysOrganize")
            {
                foreach (SysOrganizeDef sd in NilesoftEngine.GetSysOrganizeDefs())
                {
                    string sdLabel = I18n.T("sysorg." + sd.Id + ".label", sd.Label);
                    string sdDesc = I18n.T("sysorg." + sd.Id + ".desc", sd.Desc);
                    if (filter != "" && sdLabel.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 && sdDesc.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 && sd.Label.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;

                    Border rowBorder = new Border
                    {
                        Background = (Brush)bc.ConvertFromString("#1D202B"),
                        BorderBrush = (Brush)bc.ConvertFromString("#2B3040"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(8),
                        Padding = new Thickness(14, 9, 14, 9),
                        Margin = new Thickness(0, 0, 0, 7),
                        Tag = sd
                    };

                    Grid g = new Grid();
                    ColumnDefinition c1 = new ColumnDefinition(); c1.Width = new GridLength(1, GridUnitType.Star);
                    ColumnDefinition c2 = new ColumnDefinition(); c2.Width = GridLength.Auto;
                    g.ColumnDefinitions.Add(c1); g.ColumnDefinitions.Add(c2);

                    StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
                    sp.Children.Add(new TextBlock { Text = sdLabel, FontSize = 13.5, Foreground = (Brush)bc.ConvertFromString("#EAEAEA") });
                    sp.Children.Add(new TextBlock { Text = "  (" + sdDesc + ")", FontSize = 11.5, Foreground = (Brush)bc.ConvertFromString("#8C92A4") });
                    Grid.SetColumn(sp, 0);

                    ComboBox cmb = new ComboBox { Width = 165 };
                    cmb.Items.Add(new ComboBoxItem { Tag = "default", Content = I18n.T("sysorg.opt.default") });
                    cmb.Items.Add(new ComboBoxItem { Tag = "remove", Content = I18n.T("sysorg.opt.remove") });
                    cmb.Items.Add(new ComboBoxItem { Tag = "more", Content = I18n.T("sysorg.opt.more") });
                    cmb.Items.Add(new ComboBoxItem { Tag = "shift", Content = I18n.T("sysorg.opt.shift") });

                    string curVal;
                    if (!_sysOrganizeState.TryGetValue(sd.Id, out curVal)) curVal = "default";
                    SelectComboByTag(cmb, curVal);

                    string idCopy = sd.Id;
                    cmb.SelectionChanged += (s, e) =>
                    {
                        ComboBoxItem sel = cmb.SelectedItem as ComboBoxItem;
                        if (sel != null)
                        {
                            _sysOrganizeState[idCopy] = (string)sel.Tag;
                            _nilesoftDirty = true;
                            UpdateSaveBadge();
                        }
                    };
                    Grid.SetColumn(cmb, 1);

                    rowBorder.MouseEnter += (s, e) => { _txtStatusPath.Text = I18n.F("status.sysorg_id", ((SysOrganizeDef)((Border)s).Tag).Id); };
                    g.Children.Add(sp); g.Children.Add(cmb);
                    rowBorder.Child = g;
                    _panelItems.Children.Add(rowBorder);
                }
                return;
            }

            if (_currentCategory != null && _currentCategory.Kind == "BuiltinMods")
            {
                foreach (BuiltinModuleDef bm in NilesoftEngine.GetBuiltinModuleDefs())
                {
                    string bmLabel = I18n.T("mod." + bm.Key + ".desc", bm.Label);
                    if (filter != "" && bmLabel.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 && bm.Label.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;

                    Border rowBorder = new Border
                    {
                        Background = (Brush)bc.ConvertFromString("#1D202B"),
                        BorderBrush = (Brush)bc.ConvertFromString("#2B3040"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(8),
                        Padding = new Thickness(14, 11, 14, 11),
                        Margin = new Thickness(0, 0, 0, 7),
                        Tag = bm
                    };

                    Grid g = new Grid();
                    ColumnDefinition c1 = new ColumnDefinition(); c1.Width = new GridLength(1, GridUnitType.Star);
                    ColumnDefinition c2 = new ColumnDefinition(); c2.Width = GridLength.Auto;
                    g.ColumnDefinitions.Add(c1); g.ColumnDefinitions.Add(c2);

                    TextBlock lbl = new TextBlock { Text = bmLabel, FontSize = 13.5, Foreground = (Brush)bc.ConvertFromString("#EAEAEA") };
                    Grid.SetColumn(lbl, 0);

                    CheckBox toggle = new CheckBox { Style = (Style)_window.Resources["ToggleSwitch"] };
                    bool modOn;
                    _modStates.TryGetValue(bm.Key, out modOn);
                    toggle.IsChecked = modOn;
                    string keyCopy = bm.Key;
                    toggle.Click += (s, e) =>
                    {
                        _modStates[keyCopy] = (((CheckBox)s).IsChecked == true);
                        _nilesoftDirty = true;
                        UpdateSaveBadge();
                    };
                    Grid.SetColumn(toggle, 1);

                    rowBorder.MouseEnter += (s, e) => { _txtStatusPath.Text = Path.Combine(_nilesoftDir, ((BuiltinModuleDef)((Border)s).Tag).File); };
                    g.Children.Add(lbl); g.Children.Add(toggle);
                    rowBorder.Child = g;
                    _panelItems.Children.Add(rowBorder);
                }
                return;
            }

            if (_currentCategory != null && (_currentCategory.Kind == "HideText" || _currentCategory.Kind == "ShiftOnly"))
            {
                bool isShift = (_currentCategory.Kind == "ShiftOnly");
                List<string> targetList = isShift ? _shiftKeywordsList : _hideKeywordsList;
                string tagText = isShift ? I18n.T("tag.shiftonly") : I18n.T("tag.hidetext");
                string customFile = Path.Combine(_nilesoftDir, @"imports\custom.nss");

                foreach (string kw in targetList.ToArray())
                {
                    if (filter != "" && kw.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    string kwCopy = kw;
                    _panelItems.Children.Add(CreateDeleteRowCard(kw, tagText, customFile, (s, e) =>
                    {
                        targetList.Remove(kwCopy);
                        _nilesoftDirty = true;
                        UpdateSaveBadge();
                        _txtStatusPath.Text = I18n.F("status.removed_pending", kwCopy);
                        RenderItemList();
                    }));
                }
                return;
            }

            foreach (MenuItemEntry item in _currentItems)
            {
                if (filter != "" && item.DisplayName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 && item.RawName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                PendingChange pc;
                bool effectiveEnabled = _pendingChanges.TryGetValue(item.Id, out pc) ? pc.NewEnabled : item.IsEnabled;

                Border rowBorder = new Border
                {
                    Background = (Brush)bc.ConvertFromString("#1D202B"),
                    BorderBrush = (Brush)bc.ConvertFromString("#2B3040"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(14, 9, 14, 9),
                    Margin = new Thickness(0, 0, 0, 7),
                    Tag = item
                };

                Grid grid = new Grid();
                ColumnDefinition c1 = new ColumnDefinition(); c1.Width = new GridLength(1, GridUnitType.Star);
                ColumnDefinition c2 = new ColumnDefinition(); c2.Width = GridLength.Auto;
                ColumnDefinition c3 = new ColumnDefinition(); c3.Width = GridLength.Auto;
                grid.ColumnDefinitions.Add(c1); grid.ColumnDefinitions.Add(c2); grid.ColumnDefinitions.Add(c3);

                StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
                sp.Children.Add(new TextBlock { Text = item.DisplayName, FontSize = 13.5, Foreground = (Brush)bc.ConvertFromString("#EAEAEA") });
                sp.Children.Add(new TextBlock { Text = "  " + TranslateTypeTag(item.TypeTag), FontSize = 11.5, Foreground = (Brush)bc.ConvertFromString("#8C92A4") });
                Grid.SetColumn(sp, 0);

                Button btnLoc = new Button
                {
                    Content = I18n.T("btn.locate"),
                    Padding = new Thickness(8, 2, 8, 2),
                    Margin = new Thickness(8, 0, 10, 0),
                    FontSize = 11.5,
                    Tag = item,
                    ToolTip = item.InfoText
                };
                btnLoc.Click += (s, e) =>
                {
                    MenuItemEntry it = (MenuItemEntry)((Button)s).Tag;
                    if (!string.IsNullOrWhiteSpace(it.FilePath) && File.Exists(it.FilePath))
                    {
                        Process.Start("explorer.exe", string.Format("/select,\"{0}\"", it.FilePath));
                    }
                    else
                    {
                        Clipboard.SetText(it.RegPath);
                        _txtStatusPath.Text = I18n.F("status.copied_path", it.RegPath);
                    }
                };
                Grid.SetColumn(btnLoc, 1);

                CheckBox toggle = new CheckBox
                {
                    Style = (Style)_window.Resources["ToggleSwitch"],
                    IsChecked = effectiveEnabled,
                    Tag = item
                };
                toggle.Click += (s, e) =>
                {
                    CheckBox cb = (CheckBox)s;
                    MenuItemEntry it = (MenuItemEntry)cb.Tag;
                    bool newVal = (cb.IsChecked == true);
                    if (newVal == it.IsEnabled) _pendingChanges.Remove(it.Id);
                    else _pendingChanges[it.Id] = new PendingChange { Item = it, NewEnabled = newVal };
                    UpdateSaveBadge();
                };
                Grid.SetColumn(toggle, 2);

                rowBorder.MouseEnter += (s, e) => { _txtStatusPath.Text = ((MenuItemEntry)((Border)s).Tag).InfoText; };
                grid.Children.Add(sp); grid.Children.Add(btnLoc); grid.Children.Add(toggle);
                rowBorder.Child = grid;
                _panelItems.Children.Add(rowBorder);
            }
        }

        private void OnNewItemClick()
        {
            if (_currentCategory == null) return;
            if (_currentCategory.Kind == "HideText" || _currentCategory.Kind == "ShiftOnly")
            {
                bool isShift = (_currentCategory.Kind == "ShiftOnly");
                string title = isShift ? I18n.T("dlg.add_shiftonly.title") : I18n.T("dlg.add_hidetext.title");
                string prompt = isShift ? I18n.T("dlg.add_shiftonly.prompt") : I18n.T("dlg.add_hidetext.prompt");
                string rawKw = Dialogs.ShowSimpleInputDialog(_window, title, prompt);
                List<string> targetList = isShift ? _shiftKeywordsList : _hideKeywordsList;
                if (!string.IsNullOrWhiteSpace(rawKw))
                {
                    int added = 0;
                    foreach (string part in rawKw.Split('|'))
                    {
                        string k = part.Trim();
                        if (k != "" && !targetList.Contains(k)) { targetList.Add(k); added++; }
                    }
                    if (added > 0) { _nilesoftDirty = true; UpdateSaveBadge(); RenderItemList(); }
                }
                return;
            }
            if (_currentCategory.Kind != "HKCR") return;
            string catLabel = I18n.T("cat." + _currentCategory.Key, _currentCategory.Label);
            PendingNewItem created = Dialogs.ShowNewMenuItemDialog(_window, catLabel, _currentCategory.Scope);
            if (created != null)
            {
                _pendingNewItems.Add(created);
                UpdateSaveBadge();
                _txtStatusPath.Text = I18n.F("status.queued_new", created.Title);
            }
        }

        private NilesoftFullState BuildStateFromUI()
        {
            NilesoftFullState st = new NilesoftFullState();
            st.Language = I18n.CurrentLang;
            st.Dark = ((ComboBoxItem)_cmbDark.SelectedItem).Tag.ToString();
            st.Effect = int.Parse(((ComboBoxItem)_cmbEffect.SelectedItem).Tag.ToString());
            st.Opacity = (int)_sldOpacity.Value;
            st.BorderRadius = (int)_sldBorderRadius.Value;
            st.ItemRadius = (int)_sldItemRadius.Value;
            int v;
            st.BorderPadX = int.TryParse(_txtBorderPadX.Text, out v) ? v : 10;
            st.BorderPadY = int.TryParse(_txtBorderPadY.Text, out v) ? v : 6;
            st.ItemPadX = int.TryParse(_txtItemPadX.Text, out v) ? v : 8;
            st.ItemPadY = int.TryParse(_txtItemPadY.Text, out v) ? v : 5;
            st.ShowDelay = int.TryParse(_txtShowDelay.Text, out v) ? v : 200;
            st.Shadow = (_chkShadow.IsChecked == true);
            st.ImageEnabled = (_chkImageEnabled.IsChecked == true);
            st.FontName = _txtFontName.Text.Trim();
            st.FontSize = _txtFontSize.Text.Trim();
            st.BgColor = _txtBgColor.Text.Trim();
            st.BorderColor = _txtBorderColor.Text.Trim();
            st.TextNormal = _txtTextNormal.Text.Trim();
            st.TextSelect = _txtTextSelect.Text.Trim();
            st.BackSelect = _txtBackSelect.Text.Trim();
            st.SepColor = _txtSepColor.Text.Trim();

            st.ModModify = _modStates["ModModify"];
            st.ModTerminal = _modStates["ModTerminal"];
            st.ModFileManage = _modStates["ModFileManage"];
            st.ModDevelop = _modStates["ModDevelop"];
            st.ModGoto = _modStates["ModGoto"];
            st.ModTaskbar = _modStates["ModTaskbar"];

            st.HideKeywords.AddRange(_hideKeywordsList);
            st.ShiftOnlyKeywords.AddRange(_shiftKeywordsList);
            foreach (KeyValuePair<string, string> kv in _sysOrganizeState) st.SysOrganize[kv.Key] = kv.Value;
            st.DynamicItems.AddRange(_dynamicItemsList);
            st.GotoDirs.AddRange(_gotoDirsList);

            st.GotoBuiltins = new GotoBuiltinsState
            {
                AppData = (_chkGotoAppData.IsChecked == true),
                Hosts = (_chkGotoHosts.IsChecked == true),
                Startup = (_chkGotoStartup.IsChecked == true),
                Temp = (_chkGotoTemp.IsChecked == true),
                Downloads = (_chkGotoDownloads.IsChecked == true)
            };
            st.QuickActions = new QuickActionsState
            {
                Pwsh = (_chkQaPwsh.IsChecked == true),
                PwshAdmin = (_chkQaPwshAdmin.IsChecked == true),
                GitBash = (_chkQaGitBash.IsChecked == true),
                VsCode = (_chkQaVsCode.IsChecked == true),
                Notepad = (_chkQaNotepad.IsChecked == true),
                CopyPath = (_chkQaCopyPath.IsChecked == true),
                CopyName = (_chkQaCopyName.IsChecked == true),
                FileSha256 = (_chkQaSha256.IsChecked == true),
                FileMd5 = (_chkQaMd5.IsChecked == true),
                RestartExplorer = (_chkQaRestart.IsChecked == true),
                RefreshIcon = (_chkQaRefreshIcon.IsChecked == true),
                SleepMonitor = (_chkQaSleepMonitor.IsChecked == true),
                ToggleTheme = (_chkQaTheme.IsChecked == true)
            };
            return st;
        }

        private void OnRestoreBackupClick()
        {
            if (!File.Exists(Path.Combine(_backupDir, "theme.nss.bak")) && !File.Exists(Path.Combine(_backupDir, "shell.nss.bak")))
            {
                MessageBox.Show(_window, I18n.T("msg.no_backup_yet"), I18n.T("msg.info"));
                return;
            }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(Assembly.GetExecutingAssembly().Location)
                {
                    Arguments = string.Format("--restore \"{0}\"", _backupDir),
                    Verb = "runas",
                    UseShellExecute = true
                };
                Process p = Process.Start(psi);
                if (p != null) p.WaitForExit();
                LoadNilesoftFields();
                if (_currentCategory != null) LoadCategory(_currentCategory);
                MessageBox.Show(_window, I18n.T("msg.restore_done"), I18n.T("msg.done"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(_window, I18n.F("msg.restore_fail", ex.Message), I18n.T("msg.info"));
            }
        }

        private void OnSaveClick()
        {
            // 1. Apply FileAttr (SendTo / WinX) directly without UAC
            foreach (PendingChange pc in _pendingChanges.Values)
            {
                MenuItemEntry it = pc.Item;
                if (it.Kind == "FileAttr" && File.Exists(it.FilePath))
                {
                    FileAttributes attrs = File.GetAttributes(it.FilePath);
                    FileAttributes next = pc.NewEnabled ? (attrs & ~FileAttributes.Hidden) : (attrs | FileAttributes.Hidden);
                    File.SetAttributes(it.FilePath, next);
                }
            }

            // 2. Build elevated ApplyPayload
            ApplyPayload payload = new ApplyPayload
            {
                NilesoftDir = _nilesoftDir,
                RestartShell = (_chkRestartExplorer.IsChecked == true)
            };

            foreach (PendingChange pc in _pendingChanges.Values)
            {
                MenuItemEntry it = pc.Item;
                if (it.Kind == "shellex" && !string.IsNullOrEmpty(it.Clsid))
                {
                    payload.RegOps.Add(new ApplyRegOp
                    {
                        Op = pc.NewEnabled ? "UnblockClsid" : "BlockClsid",
                        Clsid = it.Clsid,
                        Value = it.RawName
                    });
                }
                else if (it.Kind == "shell")
                {
                    payload.RegOps.Add(new ApplyRegOp
                    {
                        Op = pc.NewEnabled ? "ClearLegacyDisable" : "SetLegacyDisable",
                        SubKey = it.RegPath
                    });
                }
                else if (it.Kind == "OpenWith")
                {
                    payload.RegOps.Add(new ApplyRegOp
                    {
                        Op = pc.NewEnabled ? "ClearNoOpenWith" : "SetNoOpenWith",
                        SubKey = it.RegPath
                    });
                }
                else if (it.Kind == "ShellNew")
                {
                    payload.RegOps.Add(new ApplyRegOp
                    {
                        Op = "RenameShellNew",
                        SubKey = it.RegPath,
                        TargetName = pc.NewEnabled ? "ShellNew" : "ShellNew-"
                    });
                }
            }

            foreach (PendingNewItem ni in _pendingNewItems)
            {
                payload.RegOps.Add(new ApplyRegOp
                {
                    Op = "AddShellItem",
                    SubKey = ni.Scope,
                    Title = ni.Title,
                    Exe = ni.Exe,
                    Args = ni.Args
                });
            }

            if (_nilesoftDirty && Directory.Exists(_nilesoftDir))
            {
                if (!Directory.Exists(_backupDir)) Directory.CreateDirectory(_backupDir);
                string themePath = Path.Combine(_nilesoftDir, @"imports\theme.nss");
                string shellPath = Path.Combine(_nilesoftDir, "shell.nss");
                string customPath = Path.Combine(_nilesoftDir, @"imports\custom.nss");
                if (File.Exists(themePath))  File.Copy(themePath,  Path.Combine(_backupDir, "theme.nss.bak"), true);
                if (File.Exists(shellPath))  File.Copy(shellPath,  Path.Combine(_backupDir, "shell.nss.bak"), true);
                if (File.Exists(customPath)) File.Copy(customPath, Path.Combine(_backupDir, "custom.nss.bak"), true);

                NilesoftFullState st = BuildStateFromUI();
                NilesoftEngine.SaveRulesJson(st, _rulesJsonPath);

                string themeText, shellText, customText;
                NilesoftEngine.BuildFiles(st, out themeText, out shellText, out customText);

                payload.TempThemePath  = Path.Combine(Path.GetTempPath(), "rcs_theme.nss");
                payload.TempShellPath  = Path.Combine(Path.GetTempPath(), "rcs_shell.nss");
                payload.TempCustomPath = Path.Combine(Path.GetTempPath(), "rcs_custom.nss");
                File.WriteAllText(payload.TempThemePath,  themeText,  Encoding.UTF8);
                File.WriteAllText(payload.TempShellPath,  shellText,  Encoding.UTF8);
                File.WriteAllText(payload.TempCustomPath, customText, Encoding.UTF8);
                payload.WriteNilesoft = true;
            }

            if (payload.RegOps.Count > 0 || payload.WriteNilesoft)
            {
                string payloadPath = Path.Combine(Path.GetTempPath(), "rcs_apply.json");
                JavaScriptSerializer js = new JavaScriptSerializer();
                File.WriteAllText(payloadPath, js.Serialize(payload), Encoding.UTF8);

                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo(Assembly.GetExecutingAssembly().Location)
                    {
                        Arguments = string.Format("--apply \"{0}\"", payloadPath),
                        Verb = "runas",
                        UseShellExecute = true
                    };
                    Process p = Process.Start(psi);
                    if (p != null) p.WaitForExit();
                    if (p != null && p.ExitCode != 0)
                    {
                        MessageBox.Show(_window, I18n.F("msg.apply_nonzero", p.ExitCode), I18n.T("msg.info"));
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(_window, I18n.F("msg.apply_fail", ex.Message), I18n.T("msg.info"));
                    return;
                }
            }

            _pendingChanges.Clear();
            _pendingNewItems.Clear();
            _nilesoftDirty = false;
            UpdateSaveBadge();
            if (_currentCategory != null) LoadCategory(_currentCategory);
            MessageBox.Show(_window, I18n.T("msg.apply_done"), I18n.T("msg.done"));
        }

        private static Window LoadMainXaml()
        {
            string xaml = @"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='RightClick Studio — Windows 右键与 Nilesoft Shell 管理中心' Width='1200' Height='750' MinWidth='980' MinHeight='640'
        WindowStartupLocation='CenterScreen'
        Background='#14151B' Foreground='#EAECEF' FontFamily='Microsoft YaHei UI'>
    <Window.Resources>
        <Style TargetType='TextBlock'>
            <Setter Property='Foreground' Value='#E6E8F0'/>
            <Setter Property='VerticalAlignment' Value='Center'/>
        </Style>
        <Style TargetType='TextBox'>
            <Setter Property='Background' Value='#222532'/>
            <Setter Property='Foreground' Value='#FFFFFF'/>
            <Setter Property='BorderBrush' Value='#32374A'/>
            <Setter Property='BorderThickness' Value='1'/>
            <Setter Property='Padding' Value='10,6'/>
            <Setter Property='CaretBrush' Value='#FFFFFF'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='TextBox'>
                        <Border x:Name='TbBd' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='6'>
                            <ScrollViewer x:Name='PART_ContentHost' VerticalAlignment='Center' Margin='{TemplateBinding Padding}'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsKeyboardFocused' Value='True'>
                                <Setter TargetName='TbBd' Property='BorderBrush' Value='#4F7DF3'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
        <Style TargetType='ListBoxItem'>
            <Setter Property='Foreground' Value='#C6CBD9'/>
            <Setter Property='Margin' Value='4,2'/>
            <Setter Property='Padding' Value='12,8'/>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='ListBoxItem'>
                        <Border x:Name='LbiBd' Background='Transparent' CornerRadius='7' Padding='{TemplateBinding Padding}'>
                            <ContentPresenter VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsMouseOver' Value='True'>
                                <Setter TargetName='LbiBd' Property='Background' Value='#232634'/>
                                <Setter Property='Foreground' Value='#FFFFFF'/>
                            </Trigger>
                            <Trigger Property='IsSelected' Value='True'>
                                <Setter TargetName='LbiBd' Property='Background' Value='#283552'/>
                                <Setter Property='Foreground' Value='#FFFFFF'/>
                                <Setter Property='FontWeight' Value='SemiBold'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
        <Style TargetType='Button'>
            <Setter Property='Background' Value='#232634'/>
            <Setter Property='Foreground' Value='#FFFFFF'/>
            <Setter Property='BorderBrush' Value='#2F3446'/>
            <Setter Property='BorderThickness' Value='1'/>
            <Setter Property='Padding' Value='13,7'/>
            <Setter Property='HorizontalContentAlignment' Value='Center'/>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='Button'>
                        <Border x:Name='Bd' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='7' Padding='{TemplateBinding Padding}'>
                            <ContentPresenter HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}' VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsMouseOver' Value='True'>
                                <Setter TargetName='Bd' Property='Opacity' Value='0.90'/>
                                <Setter TargetName='Bd' Property='BorderBrush' Value='#6C8EF5'/>
                            </Trigger>
                            <Trigger Property='IsPressed' Value='True'>
                                <Setter TargetName='Bd' Property='Opacity' Value='0.75'/>
                            </Trigger>
                            <Trigger Property='IsEnabled' Value='False'>
                                <Setter TargetName='Bd' Property='Opacity' Value='0.4'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
        <Style x:Key='ToggleSwitch' TargetType='CheckBox'>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='CheckBox'>
                        <Border x:Name='Track' Width='44' Height='22' CornerRadius='11' Background='#434759' VerticalAlignment='Center'>
                            <Ellipse x:Name='Knob' Width='16' Height='16' Fill='#FFFFFF' HorizontalAlignment='Left' Margin='3,0,3,0'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsChecked' Value='True'>
                                <Setter TargetName='Track' Property='Background' Value='#4F7DF3'/>
                                <Setter TargetName='Knob' Property='HorizontalAlignment' Value='Right'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
        <Style x:Key='PlainCheck' TargetType='CheckBox'>
            <Setter Property='Foreground' Value='#E6E8F0'/>
            <Setter Property='Margin' Value='0,6'/>
            <Setter Property='FontSize' Value='13'/>
        </Style>
        <Style TargetType='ScrollBar'>
            <Setter Property='Stylus.IsFlicksEnabled' Value='False'/>
            <Setter Property='Background' Value='Transparent'/>
            <Setter Property='Width' Value='7'/>
            <Setter Property='MinWidth' Value='7'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='ScrollBar'>
                        <Grid Background='Transparent'>
                            <Track x:Name='PART_Track' IsDirectionReversed='True'>
                                <Track.Thumb>
                                    <Thumb>
                                        <Thumb.Template>
                                            <ControlTemplate TargetType='Thumb'>
                                                <Border x:Name='SbThumb' CornerRadius='3.5' Background='#383E52' Margin='1,2'/>
                                                <ControlTemplate.Triggers>
                                                    <Trigger Property='IsMouseOver' Value='True'>
                                                        <Setter TargetName='SbThumb' Property='Background' Value='#56607E'/>
                                                    </Trigger>
                                                    <Trigger Property='IsDragging' Value='True'>
                                                        <Setter TargetName='SbThumb' Property='Background' Value='#7482A8'/>
                                                    </Trigger>
                                                </ControlTemplate.Triggers>
                                            </ControlTemplate>
                                        </Thumb.Template>
                                    </Thumb>
                                </Track.Thumb>
                            </Track>
                        </Grid>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
            <Style.Triggers>
                <Trigger Property='Orientation' Value='Horizontal'>
                    <Setter Property='Width' Value='Auto'/>
                    <Setter Property='MinWidth' Value='0'/>
                    <Setter Property='Height' Value='7'/>
                    <Setter Property='MinHeight' Value='7'/>
                    <Setter Property='Template'>
                        <Setter.Value>
                            <ControlTemplate TargetType='ScrollBar'>
                                <Grid Background='Transparent'>
                                    <Track x:Name='PART_Track' IsDirectionReversed='False'>
                                        <Track.Thumb>
                                            <Thumb>
                                                <Thumb.Template>
                                                    <ControlTemplate TargetType='Thumb'>
                                                        <Border x:Name='SbHThumb' CornerRadius='3.5' Background='#383E52' Margin='2,1'/>
                                                        <ControlTemplate.Triggers>
                                                            <Trigger Property='IsMouseOver' Value='True'>
                                                                <Setter TargetName='SbHThumb' Property='Background' Value='#56607E'/>
                                                            </Trigger>
                                                        </ControlTemplate.Triggers>
                                                    </ControlTemplate>
                                                </Thumb.Template>
                                            </Thumb>
                                        </Track.Thumb>
                                    </Track>
                                </Grid>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Trigger>
            </Style.Triggers>
        </Style>
        <Style TargetType='ComboBoxItem'>
            <Setter Property='Foreground' Value='#E6E8F0'/>
            <Setter Property='Background' Value='Transparent'/>
            <Setter Property='Padding' Value='10,6'/>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='ComboBoxItem'>
                        <Border x:Name='CbiBd' Background='{TemplateBinding Background}' CornerRadius='5' Margin='3,1' Padding='{TemplateBinding Padding}'>
                            <ContentPresenter VerticalAlignment='Center'/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property='IsHighlighted' Value='True'>
                                <Setter TargetName='CbiBd' Property='Background' Value='#2B3247'/>
                            </Trigger>
                            <Trigger Property='IsSelected' Value='True'>
                                <Setter TargetName='CbiBd' Property='Background' Value='#344770'/>
                                <Setter Property='Foreground' Value='#FFFFFF'/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
        <Style TargetType='ComboBox'>
            <Setter Property='Foreground' Value='#E6E8F0'/>
            <Setter Property='Background' Value='#222532'/>
            <Setter Property='BorderBrush' Value='#32374A'/>
            <Setter Property='BorderThickness' Value='1'/>
            <Setter Property='Padding' Value='10,5'/>
            <Setter Property='Cursor' Value='Hand'/>
            <Setter Property='SnapsToDevicePixels' Value='True'/>
            <Setter Property='Template'>
                <Setter.Value>
                    <ControlTemplate TargetType='ComboBox'>
                        <Grid>
                            <ToggleButton x:Name='ToggleButton' Focusable='False'
                                          IsChecked='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'
                                          ClickMode='Press'>
                                <ToggleButton.Template>
                                    <ControlTemplate TargetType='ToggleButton'>
                                        <Border x:Name='CbBd' Background='#222532' BorderBrush='#32374A' BorderThickness='1' CornerRadius='6'>
                                            <Grid>
                                                <Grid.ColumnDefinitions>
                                                    <ColumnDefinition Width='*'/>
                                                    <ColumnDefinition Width='24'/>
                                                </Grid.ColumnDefinitions>
                                                <TextBlock Grid.Column='1' Text='▾' Foreground='#8B91A6' FontSize='11' HorizontalAlignment='Center' VerticalAlignment='Center'/>
                                            </Grid>
                                        </Border>
                                        <ControlTemplate.Triggers>
                                            <Trigger Property='IsMouseOver' Value='True'>
                                                <Setter TargetName='CbBd' Property='BorderBrush' Value='#4F7DF3'/>
                                                <Setter TargetName='CbBd' Property='Background' Value='#282C3C'/>
                                            </Trigger>
                                        </ControlTemplate.Triggers>
                                    </ControlTemplate>
                                </ToggleButton.Template>
                            </ToggleButton>
                            <ContentPresenter x:Name='ContentSite' IsHitTestVisible='False'
                                              Content='{TemplateBinding SelectionBoxItem}'
                                              ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}'
                                              ContentTemplateSelector='{TemplateBinding ItemTemplateSelector}'
                                              Margin='10,5,26,5' VerticalAlignment='Center' HorizontalAlignment='Left'/>
                            <Popup x:Name='Popup' Placement='Bottom' IsOpen='{TemplateBinding IsDropDownOpen}' AllowsTransparency='True' Focusable='False' PopupAnimation='Fade'>
                                <Border x:Name='DropDownBorder' MinWidth='{TemplateBinding ActualWidth}' MaxHeight='{TemplateBinding MaxDropDownHeight}'
                                        Background='#1C1F2B' BorderBrush='#353B4E' BorderThickness='1' CornerRadius='7' Margin='0,3,0,0' Padding='0,3'>
                                    <ScrollViewer VerticalScrollBarVisibility='Auto'>
                                        <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Contained'/>
                                    </ScrollViewer>
                                </Border>
                            </Popup>
                        </Grid>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
    </Window.Resources>

    <Grid Background='#14151B'>
        <Grid.RowDefinitions>
            <RowDefinition Height='58'/>
            <RowDefinition Height='*'/>
            <RowDefinition Height='28'/>
            <RowDefinition Height='58'/>
        </Grid.RowDefinitions>

        <Border Grid.Row='0' Background='#1B1D26' BorderBrush='#2A2E3D' BorderThickness='0,0,0,1' Padding='16,0'>
            <Grid VerticalAlignment='Center'>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width='*'/>
                    <ColumnDefinition Width='Auto'/>
                </Grid.ColumnDefinitions>
                <StackPanel Grid.Column='0' Orientation='Horizontal' VerticalAlignment='Center'>
                    <Button x:Name='BtnNavContext' Content='右键瘦身' Background='#4F7DF3' BorderBrush='#628DF6' FontWeight='SemiBold' Margin='0,0,8,0'/>
                    <Button x:Name='BtnNavToolbox' Content='快捷工具箱' Margin='0,0,8,0'/>
                    <Button x:Name='BtnNavDynamic' Content='条件动态菜单' Margin='0,0,8,0'/>
                    <Button x:Name='BtnNavTheme' Content='外观与预览' Margin='0,0,12,0'/>
                    <Button x:Name='BtnRefresh' Content='刷新' Margin='0,0,10,0'/>
                    <TextBlock x:Name='TxtSubtitle' Text='纯原生 C# 单文件 · 按需打开，关闭后零后台进程' Foreground='#8B91A6' FontSize='12' Margin='8,0,0,0'/>
                </StackPanel>
                <ComboBox x:Name='CmbLang' Grid.Column='1' Width='108' VerticalAlignment='Center' ToolTip='Language / 语言 / 言語'>
                    <ComboBoxItem Tag='zh-CN' Content='简体中文'/>
                    <ComboBoxItem Tag='en' Content='English'/>
                    <ComboBoxItem Tag='zh-TW' Content='繁體中文'/>
                    <ComboBoxItem Tag='ja' Content='日本語'/>
                </ComboBox>
            </Grid>
        </Border>

        <Grid x:Name='ViewContext' Grid.Row='1'>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width='204'/>
                <ColumnDefinition Width='*'/>
            </Grid.ColumnDefinitions>
            <Border Grid.Column='0' Background='#181A22' BorderBrush='#2A2E3D' BorderThickness='0,0,1,0'>
                <ListBox x:Name='LstCategories' Background='Transparent' BorderThickness='0' Foreground='#E6E8F0' FontSize='13' Padding='4,6' ScrollViewer.HorizontalScrollBarVisibility='Disabled'/>
            </Border>
            <Grid Grid.Column='1' Margin='14'>
                <Grid.RowDefinitions>
                    <RowDefinition Height='Auto'/>
                    <RowDefinition Height='*'/>
                </Grid.RowDefinitions>
                <Grid Grid.Row='0' Margin='0,0,0,12'>
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width='*'/>
                        <ColumnDefinition Width='Auto'/>
                    </Grid.ColumnDefinitions>
                    <TextBox x:Name='TxtSearch' Grid.Column='0' ToolTip='输入关键词筛选当前列表...'/>
                    <Button x:Name='BtnNewItem' Grid.Column='1' Content='+ 新建菜单项' Margin='10,0,0,0' Background='#225A43' BorderBrush='#2F7A5B'/>
                </Grid>
                <Border Grid.Row='1' Background='#181A22' BorderBrush='#272B38' BorderThickness='1' CornerRadius='10' Padding='8'>
                    <ScrollViewer VerticalScrollBarVisibility='Auto'>
                        <StackPanel x:Name='PanelItems'/>
                    </ScrollViewer>
                </Border>
            </Grid>
        </Grid>

        <ScrollViewer x:Name='ViewToolbox' Grid.Row='1' Visibility='Collapsed' VerticalScrollBarVisibility='Auto' Padding='18'>
            <Grid>
                <Grid.RowDefinitions>
                    <RowDefinition Height='Auto'/>
                    <RowDefinition Height='16'/>
                    <RowDefinition Height='Auto'/>
                </Grid.RowDefinitions>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width='*'/>
                    <ColumnDefinition Width='16'/>
                    <ColumnDefinition Width='*'/>
                </Grid.ColumnDefinitions>

                <Border Grid.Row='0' Grid.Column='0' Background='#1C1E26' CornerRadius='10' Padding='18' BorderBrush='#2B2F3D' BorderThickness='1'>
                    <StackPanel>
                        <TextBlock x:Name='TxtTbDevTitle' Text='开发与终端 (右键文件夹/空白处)' FontWeight='SemiBold' Foreground='#93B4FF' FontSize='14' Margin='0,0,0,10'/>
                        <StackPanel Orientation='Horizontal'>
                            <CheckBox x:Name='ChkQaPwsh' Style='{StaticResource PlainCheck}' Content='在此处打开 PowerShell 7'/>
                            <CheckBox x:Name='ChkQaPwshAdmin' Style='{StaticResource PlainCheck}' Content='以管理员运行' Margin='16,6,0,6' Foreground='#FFD480'/>
                        </StackPanel>
                        <CheckBox x:Name='ChkQaGitBash' Style='{StaticResource PlainCheck}' Content='在此处打开 Git Bash'/>
                        <CheckBox x:Name='ChkQaVsCode' Style='{StaticResource PlainCheck}' Content='用 VS Code 打开选中的文件/文件夹'/>
                        <CheckBox x:Name='ChkQaNotepad' Style='{StaticResource PlainCheck}' Content='用记事本打开选中的文件'/>
                    </StackPanel>
                </Border>

                <Border Grid.Row='0' Grid.Column='2' Background='#1C1E26' CornerRadius='10' Padding='18' BorderBrush='#2B2F3D' BorderThickness='1'>
                    <StackPanel>
                        <TextBlock x:Name='TxtTbFileTitle' Text='文件处理 (右键文件/文件夹)' FontWeight='SemiBold' Foreground='#93B4FF' FontSize='14' Margin='0,0,0,10'/>
                        <CheckBox x:Name='ChkQaCopyPath' Style='{StaticResource PlainCheck}' Content='复制完整文件路径'/>
                        <CheckBox x:Name='ChkQaCopyName' Style='{StaticResource PlainCheck}' Content='仅复制文件名'/>
                        <CheckBox x:Name='ChkQaSha256' Style='{StaticResource PlainCheck}' Content='计算文件 SHA256 哈希值'/>
                        <CheckBox x:Name='ChkQaMd5' Style='{StaticResource PlainCheck}' Content='计算文件 MD5 哈希值'/>
                    </StackPanel>
                </Border>

                <Border Grid.Row='2' Grid.Column='0' Background='#1C1E26' CornerRadius='10' Padding='18' BorderBrush='#2B2F3D' BorderThickness='1'>
                    <StackPanel>
                        <TextBlock x:Name='TxtTbSysTitle' Text='系统一键操作 (仅桌面/任务栏右键出现)' FontWeight='SemiBold' Foreground='#93B4FF' FontSize='14' Margin='0,0,0,10'/>
                        <CheckBox x:Name='ChkQaRestart' Style='{StaticResource PlainCheck}' Content='重启资源管理器 (修复桌面/任务栏卡顿)'/>
                        <CheckBox x:Name='ChkQaRefreshIcon' Style='{StaticResource PlainCheck}' Content='刷新桌面与图标缓存'/>
                        <CheckBox x:Name='ChkQaSleepMonitor' Style='{StaticResource PlainCheck}' Content='立即关闭显示器 (一键熄屏)'/>
                        <CheckBox x:Name='ChkQaTheme' Style='{StaticResource PlainCheck}' Content='切换 Windows 深色 / 浅色模式'/>
                    </StackPanel>
                </Border>

                <Border Grid.Row='2' Grid.Column='2' Background='#1C1E26' CornerRadius='10' Padding='18' BorderBrush='#2B2F3D' BorderThickness='1'>
                    <StackPanel>
                        <Grid Margin='0,0,0,8'>
                            <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                            <TextBlock x:Name='TxtTbGotoTitle' Text='常用目录「前往」子菜单' FontWeight='SemiBold' Foreground='#93B4FF' FontSize='14'/>
                            <Button x:Name='BtnAddGoto' Grid.Column='1' Content='+ 添加自定义目录' Background='#225A43' BorderBrush='#2F7A5B' Padding='10,5'/>
                        </Grid>
                        <WrapPanel Margin='0,0,0,8'>
                            <CheckBox x:Name='ChkGotoAppData' Style='{StaticResource PlainCheck}' Content='AppData' Margin='0,2,14,2'/>
                            <CheckBox x:Name='ChkGotoHosts' Style='{StaticResource PlainCheck}' Content='hosts 目录' Margin='0,2,14,2'/>
                            <CheckBox x:Name='ChkGotoStartup' Style='{StaticResource PlainCheck}' Content='开机启动项' Margin='0,2,14,2'/>
                            <CheckBox x:Name='ChkGotoTemp' Style='{StaticResource PlainCheck}' Content='Temp' Margin='0,2,14,2'/>
                            <CheckBox x:Name='ChkGotoDownloads' Style='{StaticResource PlainCheck}' Content='下载目录' Margin='0,2,0,2'/>
                        </WrapPanel>
                        <StackPanel x:Name='PanelGotoDirs'/>
                    </StackPanel>
                </Border>
            </Grid>
        </ScrollViewer>

        <Grid x:Name='ViewDynamic' Grid.Row='1' Visibility='Collapsed' Margin='16'>
            <Grid.RowDefinitions>
                <RowDefinition Height='Auto'/>
                <RowDefinition Height='*'/>
            </Grid.RowDefinitions>
            <Grid Grid.Row='0' Margin='0,0,0,12'>
                <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                <TextBlock x:Name='TxtDynDesc' Text='条件动态菜单（按位置、文件后缀名、Shift/Ctrl/Alt 按键、管理员身份触发）：' Foreground='#A5ACC0'/>
                <Button x:Name='BtnAddDyn' Grid.Column='1' Content='+ 向导新增规则' Background='#225A43' BorderBrush='#2F7A5B'/>
            </Grid>
            <Border Grid.Row='1' Background='#181A22' BorderBrush='#272B38' BorderThickness='1' CornerRadius='10' Padding='10'>
                <ScrollViewer VerticalScrollBarVisibility='Auto'>
                    <StackPanel x:Name='PanelDynItems'/>
                </ScrollViewer>
            </Border>
        </Grid>

        <Grid x:Name='ViewTheme' Grid.Row='1' Visibility='Collapsed' Margin='16'>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width='*'/>
                <ColumnDefinition Width='16'/>
                <ColumnDefinition Width='420'/>
            </Grid.ColumnDefinitions>

            <ScrollViewer Grid.Column='0' VerticalScrollBarVisibility='Auto' Padding='0,0,6,0'>
                <StackPanel>
                    <Border Background='#1C1E26' CornerRadius='10' Padding='16' Margin='0,0,0,12' BorderBrush='#2B2F3D' BorderThickness='1'>
                        <StackPanel>
                            <TextBlock x:Name='TxtPresetsLabel' Text='主题预设' Foreground='#93B4FF' FontWeight='SemiBold' FontSize='14' Margin='0,0,0,10'/>
                            <WrapPanel x:Name='PanelThemePresets'/>
                        </StackPanel>
                    </Border>

                    <Border Background='#1C1E26' CornerRadius='10' Padding='16' Margin='0,0,0,12' BorderBrush='#2B2F3D' BorderThickness='1'>
                        <StackPanel>
                            <TextBlock x:Name='TxtThemeMatTitle' Text='材质、圆角与间距' FontWeight='SemiBold' Foreground='#93B4FF' FontSize='14' Margin='0,0,0,10'/>
                            <Grid>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='18'/>
                                    <ColumnDefinition Width='*'/>
                                </Grid.ColumnDefinitions>
                                <StackPanel Grid.Column='0'>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='125'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtDarkModeLabel' Text='深浅色模式'/>
                                        <ComboBox x:Name='CmbDark' Grid.Column='1'>
                                            <ComboBoxItem Tag='auto' Content='自动跟随系统 (auto)'/>
                                            <ComboBoxItem Tag='true' Content='强制深色 (true)'/>
                                            <ComboBoxItem Tag='false' Content='强制浅色 (false)'/>
                                        </ComboBox>
                                    </Grid>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='125'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtEffectLabel' Text='背景材质效果'/>
                                        <ComboBox x:Name='CmbEffect' Grid.Column='1'>
                                            <ComboBoxItem Tag='2' Content='2 - 亚克力毛玻璃'/>
                                            <ComboBoxItem Tag='3' Content='3 - 云母效果 (Mica)'/>
                                            <ComboBoxItem Tag='1' Content='1 - 纯半透明'/>
                                            <ComboBoxItem Tag='0' Content='0 - 纯色无特效'/>
                                        </ComboBox>
                                    </Grid>
                                    <Grid Margin='0,6'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='125'/><ColumnDefinition Width='*'/><ColumnDefinition Width='32'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtOpacityLabel' Text='背景不透明度'/>
                                        <Slider x:Name='SldOpacity' Grid.Column='1' Minimum='20' Maximum='100' TickFrequency='1' IsSnapToTickEnabled='True' VerticalAlignment='Center'/>
                                        <TextBlock x:Name='TxtOpacity' Grid.Column='2' HorizontalAlignment='Right'/>
                                    </Grid>
                                    <Grid Margin='0,6'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='125'/><ColumnDefinition Width='*'/><ColumnDefinition Width='32'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtBorderRadiusLabel' Text='外框圆角 (0-3)'/>
                                        <Slider x:Name='SldBorderRadius' Grid.Column='1' Minimum='0' Maximum='3' TickFrequency='1' IsSnapToTickEnabled='True' VerticalAlignment='Center'/>
                                        <TextBlock x:Name='TxtBorderRadius' Grid.Column='2' HorizontalAlignment='Right'/>
                                    </Grid>
                                    <Grid Margin='0,6'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='125'/><ColumnDefinition Width='*'/><ColumnDefinition Width='32'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtItemRadiusLabel' Text='悬停条圆角 (0-3)'/>
                                        <Slider x:Name='SldItemRadius' Grid.Column='1' Minimum='0' Maximum='3' TickFrequency='1' IsSnapToTickEnabled='True' VerticalAlignment='Center'/>
                                        <TextBlock x:Name='TxtItemRadius' Grid.Column='2' HorizontalAlignment='Right'/>
                                    </Grid>
                                </StackPanel>

                                <StackPanel Grid.Column='2'>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='125'/><ColumnDefinition Width='58'/><ColumnDefinition Width='14'/><ColumnDefinition Width='58'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtBorderPadLabel' Text='外框边距 [左,上]'/>
                                        <TextBox x:Name='TxtBorderPadX' Grid.Column='1'/>
                                        <TextBlock Grid.Column='2' Text=',' HorizontalAlignment='Center'/>
                                        <TextBox x:Name='TxtBorderPadY' Grid.Column='3'/>
                                    </Grid>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='125'/><ColumnDefinition Width='58'/><ColumnDefinition Width='14'/><ColumnDefinition Width='58'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtItemPadLabel' Text='条目行距 [左,上]'/>
                                        <TextBox x:Name='TxtItemPadX' Grid.Column='1'/>
                                        <TextBlock Grid.Column='2' Text=',' HorizontalAlignment='Center'/>
                                        <TextBox x:Name='TxtItemPadY' Grid.Column='3'/>
                                    </Grid>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='125'/><ColumnDefinition Width='68'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtShowDelayLabel' Text='弹出延迟 (ms)'/>
                                        <TextBox x:Name='TxtShowDelay' Grid.Column='1'/>
                                        <TextBlock x:Name='TxtShowDelayHint' Grid.Column='2' Text=' (0=秒开)' Foreground='#8B91A6'/>
                                    </Grid>
                                    <CheckBox x:Name='ChkShadow' Style='{StaticResource PlainCheck}' Content='启用外框阴影 (shadow)' Margin='0,10,0,0'/>
                                    <CheckBox x:Name='ChkImageEnabled' Style='{StaticResource PlainCheck}' Content='显示菜单图标 (image.enabled)'/>
                                </StackPanel>
                            </Grid>
                        </StackPanel>
                    </Border>

                    <Border Background='#1C1E26' CornerRadius='10' Padding='16' BorderBrush='#2B2F3D' BorderThickness='1'>
                        <StackPanel>
                            <TextBlock x:Name='TxtThemeColorTitle' Text='字体与配色（点色块取色 / 默认=auto）' FontWeight='SemiBold' Foreground='#93B4FF' FontSize='14' Margin='0,0,0,10'/>
                            <Grid>
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width='*'/>
                                    <ColumnDefinition Width='18'/>
                                    <ColumnDefinition Width='*'/>
                                </Grid.ColumnDefinitions>
                                <StackPanel Grid.Column='0'>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='105'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtFontNameLabel' Text='字体名称'/>
                                        <TextBox x:Name='TxtFontName' Grid.Column='1'/>
                                    </Grid>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='105'/><ColumnDefinition Width='32'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtBgColorLabel' Text='背景颜色'/>
                                        <Button x:Name='BtnPickBgColor' Grid.Column='1' Width='26' Height='26' Padding='0' Margin='0,0,6,0'/>
                                        <TextBox x:Name='TxtBgColor' Grid.Column='2'/>
                                        <Button x:Name='BtnResetBgColor' Grid.Column='3' Content='默认' Padding='7,4' Margin='4,0,0,0' FontSize='11'/>
                                    </Grid>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='105'/><ColumnDefinition Width='32'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtTextNormalLabel' Text='文字默认色'/>
                                        <Button x:Name='BtnPickTextNormal' Grid.Column='1' Width='26' Height='26' Padding='0' Margin='0,0,6,0'/>
                                        <TextBox x:Name='TxtTextNormal' Grid.Column='2'/>
                                        <Button x:Name='BtnResetTextNormal' Grid.Column='3' Content='默认' Padding='7,4' Margin='4,0,0,0' FontSize='11'/>
                                    </Grid>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='105'/><ColumnDefinition Width='32'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtBackSelectLabel' Text='悬停背景色'/>
                                        <Button x:Name='BtnPickBackSelect' Grid.Column='1' Width='26' Height='26' Padding='0' Margin='0,0,6,0'/>
                                        <TextBox x:Name='TxtBackSelect' Grid.Column='2'/>
                                        <Button x:Name='BtnResetBackSelect' Grid.Column='3' Content='默认' Padding='7,4' Margin='4,0,0,0' FontSize='11'/>
                                    </Grid>
                                </StackPanel>

                                <StackPanel Grid.Column='2'>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='105'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtFontSizeLabel' Text='字体大小'/>
                                        <TextBox x:Name='TxtFontSize' Grid.Column='1'/>
                                    </Grid>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='105'/><ColumnDefinition Width='32'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtBorderColorLabel' Text='边框颜色'/>
                                        <Button x:Name='BtnPickBorderColor' Grid.Column='1' Width='26' Height='26' Padding='0' Margin='0,0,6,0'/>
                                        <TextBox x:Name='TxtBorderColor' Grid.Column='2'/>
                                        <Button x:Name='BtnResetBorderColor' Grid.Column='3' Content='默认' Padding='7,4' Margin='4,0,0,0' FontSize='11'/>
                                    </Grid>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='105'/><ColumnDefinition Width='32'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtTextSelectLabel' Text='文字悬停色'/>
                                        <Button x:Name='BtnPickTextSelect' Grid.Column='1' Width='26' Height='26' Padding='0' Margin='0,0,6,0'/>
                                        <TextBox x:Name='TxtTextSelect' Grid.Column='2'/>
                                        <Button x:Name='BtnResetTextSelect' Grid.Column='3' Content='默认' Padding='7,4' Margin='4,0,0,0' FontSize='11'/>
                                    </Grid>
                                    <Grid Margin='0,5'>
                                        <Grid.ColumnDefinitions><ColumnDefinition Width='105'/><ColumnDefinition Width='32'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                                        <TextBlock x:Name='TxtSepColorLabel' Text='分割线颜色'/>
                                        <Button x:Name='BtnPickSepColor' Grid.Column='1' Width='26' Height='26' Padding='0' Margin='0,0,6,0'/>
                                        <TextBox x:Name='TxtSepColor' Grid.Column='2'/>
                                        <Button x:Name='BtnResetSepColor' Grid.Column='3' Content='默认' Padding='7,4' Margin='4,0,0,0' FontSize='11'/>
                                    </Grid>
                                </StackPanel>
                            </Grid>
                        </StackPanel>
                    </Border>
                </StackPanel>
            </ScrollViewer>

            <Border Grid.Column='2' Background='#1C1E26' CornerRadius='10' Padding='16' BorderBrush='#2B2F3D' BorderThickness='1' VerticalAlignment='Stretch'>
                <Grid>
                    <Grid.RowDefinitions>
                        <RowDefinition Height='Auto'/>
                        <RowDefinition Height='*'/>
                        <RowDefinition Height='Auto'/>
                    </Grid.RowDefinitions>
                    <TextBlock x:Name='TxtPreviewTitle' Grid.Row='0' Text='实时右键菜单效果预览' FontWeight='SemiBold' Foreground='#93B4FF' FontSize='14' Margin='0,0,0,12'/>
                    <Border Grid.Row='1' CornerRadius='10' BorderBrush='#32374A' BorderThickness='1' ClipToBounds='True' Background='#0B1324'>
                        <Grid>
                            <Grid IsHitTestVisible='False'>
                                <Ellipse Width='320' Height='320' Margin='-90,-100,0,0' HorizontalAlignment='Left' VerticalAlignment='Top'>
                                    <Ellipse.Fill>
                                        <RadialGradientBrush>
                                            <GradientStop Color='#B82563EB' Offset='0.0'/>
                                            <GradientStop Color='#4838BDF8' Offset='0.52'/>
                                            <GradientStop Color='#000B1324' Offset='1.0'/>
                                        </RadialGradientBrush>
                                    </Ellipse.Fill>
                                </Ellipse>
                                <Ellipse Width='300' Height='300' Margin='0,0,-80,-90' HorizontalAlignment='Right' VerticalAlignment='Bottom'>
                                    <Ellipse.Fill>
                                        <RadialGradientBrush>
                                            <GradientStop Color='#B006B6D4' Offset='0.0'/>
                                            <GradientStop Color='#456366F1' Offset='0.55'/>
                                            <GradientStop Color='#000B1324' Offset='1.0'/>
                                        </RadialGradientBrush>
                                    </Ellipse.Fill>
                                </Ellipse>
                                <Ellipse Width='240' Height='240' HorizontalAlignment='Center' VerticalAlignment='Center' Margin='20,10,0,0'>
                                    <Ellipse.Fill>
                                        <RadialGradientBrush>
                                            <GradientStop Color='#683B82F6' Offset='0.0'/>
                                            <GradientStop Color='#000B1324' Offset='1.0'/>
                                        </RadialGradientBrush>
                                    </Ellipse.Fill>
                                </Ellipse>
                            </Grid>
                            <Grid VerticalAlignment='Center' Margin='14'>
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width='1.12*'/>
                                <ColumnDefinition Width='8'/>
                                <ColumnDefinition Width='0.88*'/>
                            </Grid.ColumnDefinitions>

                            <Border x:Name='PreviewMenuBorder' Grid.Column='0' Background='#C425252B' BorderBrush='#44FFFFFF' BorderThickness='1' CornerRadius='8' Padding='10,6' VerticalAlignment='Top'>
                                <Border.Effect>
                                    <DropShadowEffect x:Name='PreviewShadow' Color='#000000' BlurRadius='18' ShadowDepth='4' Opacity='0.55'/>
                                </Border.Effect>
                                <StackPanel>
                                    <Border x:Name='PreviewRow1' Padding='8,5' Margin='0,1'>
                                        <StackPanel Orientation='Horizontal'>
                                            <TextBlock x:Name='PreviewIcon1' Text='📂' Margin='0,0,7,0' FontSize='11'/>
                                            <TextBlock x:Name='PreviewTxt1' Text='打开 (O)' FontSize='12' TextTrimming='CharacterEllipsis'/>
                                        </StackPanel>
                                    </Border>
                                    <Border x:Name='PreviewHoverRow' Background='#2D6CDF' CornerRadius='6' Padding='8,5' Margin='0,1'>
                                        <Grid>
                                            <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
                                            <StackPanel Orientation='Horizontal'>
                                                <TextBlock x:Name='PreviewIcon2' Text='👁' Margin='0,0,7,0' FontSize='11'/>
                                                <TextBlock x:Name='PreviewTxt2' Text='查看 (V)' FontSize='12' Foreground='#FFFFFF' TextTrimming='CharacterEllipsis'/>
                                            </StackPanel>
                                            <TextBlock x:Name='PreviewArrow2' Grid.Column='1' Text='▸' FontSize='11' Foreground='#FFFFFF' Margin='6,0,0,0'/>
                                        </Grid>
                                    </Border>
                                    <Border x:Name='PreviewRow3' Padding='8,5' Margin='0,1'>
                                        <StackPanel Orientation='Horizontal'>
                                            <TextBlock x:Name='PreviewIcon3' Text='📋' Margin='0,0,7,0' FontSize='11'/>
                                            <TextBlock x:Name='PreviewTxt3' Text='复制完整路径' FontSize='12' TextTrimming='CharacterEllipsis'/>
                                        </StackPanel>
                                    </Border>
                                    <Border x:Name='PreviewSep' Height='1' Background='#33FFFFFF' Margin='4,5'/>
                                    <Border x:Name='PreviewRow4' Padding='8,5' Margin='0,1'>
                                        <StackPanel Orientation='Horizontal'>
                                            <TextBlock x:Name='PreviewIcon4' Text='⚡' Margin='0,0,7,0' FontSize='11'/>
                                            <TextBlock x:Name='PreviewTxt4' Text='在 PowerShell 中打开' FontSize='12' TextTrimming='CharacterEllipsis'/>
                                        </StackPanel>
                                    </Border>
                                    <Border x:Name='PreviewRow5' Padding='8,5' Margin='0,1'>
                                        <StackPanel Orientation='Horizontal'>
                                            <TextBlock x:Name='PreviewIcon5' Text='⚙' Margin='0,0,7,0' FontSize='11'/>
                                            <TextBlock x:Name='PreviewTxt5' Text='属性 (R)' FontSize='12' TextTrimming='CharacterEllipsis'/>
                                        </StackPanel>
                                    </Border>
                                </StackPanel>
                            </Border>

                            <Border x:Name='PreviewSubMenuBorder' Grid.Column='2' Background='#C425252B' BorderBrush='#44FFFFFF' BorderThickness='1' CornerRadius='8' Padding='10,6' VerticalAlignment='Top' Margin='0,28,0,0'>
                                <Border.Effect>
                                    <DropShadowEffect x:Name='PreviewSubShadow' Color='#000000' BlurRadius='18' ShadowDepth='4' Opacity='0.55'/>
                                </Border.Effect>
                                <StackPanel>
                                    <Border x:Name='PreviewSubRow1' Padding='8,5' Margin='0,1'>
                                        <StackPanel Orientation='Horizontal'>
                                            <TextBlock x:Name='PreviewSubIcon1' Text='⬜' Margin='0,0,7,0' FontSize='11'/>
                                            <TextBlock x:Name='PreviewSubTxt1' Text='大图标' FontSize='12' TextTrimming='CharacterEllipsis'/>
                                        </StackPanel>
                                    </Border>
                                    <Border x:Name='PreviewSubHoverRow' Background='#2D6CDF' CornerRadius='6' Padding='8,5' Margin='0,1'>
                                        <StackPanel Orientation='Horizontal'>
                                            <TextBlock x:Name='PreviewSubIcon2' Text='•' Margin='0,0,7,0' FontSize='11'/>
                                            <TextBlock x:Name='PreviewSubTxt2' Text='中等图标' FontSize='12' Foreground='#FFFFFF' TextTrimming='CharacterEllipsis'/>
                                        </StackPanel>
                                    </Border>
                                    <Border x:Name='PreviewSubRow3' Padding='8,5' Margin='0,1'>
                                        <StackPanel Orientation='Horizontal'>
                                            <TextBlock x:Name='PreviewSubIcon3' Text='▫' Margin='0,0,7,0' FontSize='11'/>
                                            <TextBlock x:Name='PreviewSubTxt3' Text='小图标' FontSize='12' TextTrimming='CharacterEllipsis'/>
                                        </StackPanel>
                                    </Border>
                                    <Border x:Name='PreviewSubSep' Height='1' Background='#33FFFFFF' Margin='4,5'/>
                                    <Border x:Name='PreviewSubRow4' Padding='8,5' Margin='0,1'>
                                        <StackPanel Orientation='Horizontal'>
                                            <TextBlock x:Name='PreviewSubIcon4' Text='⇅' Margin='0,0,7,0' FontSize='11'/>
                                            <TextBlock x:Name='PreviewSubTxt4' Text='自动排列图标' FontSize='12' TextTrimming='CharacterEllipsis'/>
                                        </StackPanel>
                                    </Border>
                                </StackPanel>
                            </Border>
                            </Grid>
                        </Grid>
                    </Border>
                    <TextBlock x:Name='TxtPreviewNote' Grid.Row='2' Text='注：实时模拟圆角/透明度/配色/边距/阴影效果' Foreground='#8B91A6' FontSize='11.5' Margin='0,10,0,0' TextWrapping='Wrap'/>
                </Grid>
            </Border>
        </Grid>

        <Border Grid.Row='2' Background='#111218' BorderBrush='#272B38' BorderThickness='0,1,0,0' Padding='16,0'>
            <TextBlock x:Name='TxtStatusPath' Text='悬停或点击某一项可查看其对应的程序/注册表路径' Foreground='#8B91A6' FontSize='12' TextTrimming='CharacterEllipsis'/>
        </Border>

        <Border Grid.Row='3' Background='#1B1D26' BorderBrush='#2A2E3D' BorderThickness='0,1,0,0' Padding='16,0'>
            <Grid>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width='Auto'/>
                    <ColumnDefinition Width='Auto'/>
                    <ColumnDefinition Width='*'/>
                    <ColumnDefinition Width='Auto'/>
                    <ColumnDefinition Width='Auto'/>
                </Grid.ColumnDefinitions>
                <Button x:Name='BtnOpenDir' Grid.Column='0' Content='打开配置目录' VerticalAlignment='Center' Margin='0,0,8,0'/>
                <Button x:Name='BtnRestoreBackup' Grid.Column='1' Content='恢复上次备份' VerticalAlignment='Center'/>
                <CheckBox x:Name='ChkRestartExplorer' Style='{StaticResource PlainCheck}' Grid.Column='2' Content='保存后刷新资源管理器' IsChecked='True' Margin='14,0,0,0' VerticalAlignment='Center'/>
                <Button x:Name='BtnSave' Grid.Column='3' Content='保存并应用' Background='#4F7DF3' BorderBrush='#628DF6' FontWeight='SemiBold' Margin='0,0,8,0' VerticalAlignment='Center'/>
                <Button x:Name='BtnClose' Grid.Column='4' Content='关闭' VerticalAlignment='Center'/>
            </Grid>
        </Border>
    </Grid>
</Window>";

            using (StringReader sr = new StringReader(xaml))
            using (XmlReader xr = XmlReader.Create(sr))
            {
                return (Window)XamlReader.Load(xr);
            }
        }
    }
}
