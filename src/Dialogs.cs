using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Xml;

namespace RightClickStudio
{
    public static class Dialogs
    {
        private static string Esc(string s)
        {
            return System.Security.SecurityElement.Escape(s ?? "");
        }

        private static Window LoadXamlWindow(string xaml, Window owner)
        {
            using (StringReader sr = new StringReader(xaml))
            using (XmlReader xr = XmlReader.Create(sr))
            {
                Window w = (Window)XamlReader.Load(xr);
                if (owner != null) w.Owner = owner;
                MainWindow.ApplyWindowChrome(w);
                return w;
            }
        }

        public static PendingNewItem ShowNewMenuItemDialog(Window owner, string scopeLabel, string scopePath)
        {
            string xaml = string.Format(@"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='{0}' Width='480' Height='270'
        WindowStartupLocation='CenterOwner' ResizeMode='NoResize'
        Background='#1E1E24' Foreground='#EAEAEA' FontFamily='Microsoft YaHei UI'>
    <Grid Margin='18'>
        <Grid.RowDefinitions>
            <RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='*'/><RowDefinition Height='Auto'/>
        </Grid.RowDefinitions>
        <Grid Grid.Row='0' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='110'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='{1}' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtTitle' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
        </Grid>
        <Grid Grid.Row='1' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='110'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
            <TextBlock Text='{2}' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtExe' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
            <Button x:Name='BtnBrowse' Grid.Column='2' Content='{3}' Margin='6,0,0,0' Padding='10,4' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </Grid>
        <Grid Grid.Row='2' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='110'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='{4}' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtArgs' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
        </Grid>
        <TextBlock Grid.Row='3' Text='{5}' Foreground='#8E8E9E' VerticalAlignment='Top' TextWrapping='Wrap'/>
        <StackPanel Grid.Row='4' Orientation='Horizontal' HorizontalAlignment='Right'>
            <Button x:Name='BtnOk' Content='{6}' Width='96' Padding='8,6' Background='#2D6CDF' Foreground='#FFF' BorderBrush='#3B7DF2' Margin='0,0,8,0'/>
            <Button x:Name='BtnCancel' Content='{7}' Width='82' Padding='8,6' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </StackPanel>
    </Grid>
</Window>",
                Esc(I18n.F("dlg.new_item.title", scopeLabel)),
                Esc(I18n.T("dlg.new_item.name")),
                Esc(I18n.T("dlg.new_item.exe")),
                Esc(I18n.T("dlg.new_item.browse")),
                Esc(I18n.T("dlg.new_item.args")),
                Esc(I18n.T("dlg.new_item.hint")),
                Esc(I18n.T("dlg.ok")),
                Esc(I18n.T("dlg.cancel")));

            Window dlg = LoadXamlWindow(xaml, owner);
            TextBox txtTitle = (TextBox)dlg.FindName("TxtTitle");
            TextBox txtExe = (TextBox)dlg.FindName("TxtExe");
            TextBox txtArgs = (TextBox)dlg.FindName("TxtArgs");
            Button btnBrowse = (Button)dlg.FindName("BtnBrowse");
            Button btnOk = (Button)dlg.FindName("BtnOk");
            Button btnCancel = (Button)dlg.FindName("BtnCancel");

            txtArgs.Text = (scopePath.IndexOf("Background", StringComparison.OrdinalIgnoreCase) >= 0) ? "\"%V\"" : "\"%1\"";

            btnBrowse.Click += (s, e) =>
            {
                using (System.Windows.Forms.OpenFileDialog ofd = new System.Windows.Forms.OpenFileDialog())
                {
                    ofd.Filter = I18n.T("dlg.exe_filter");
                    if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        txtExe.Text = ofd.FileName;
                        if (string.IsNullOrWhiteSpace(txtTitle.Text))
                            txtTitle.Text = Path.GetFileNameWithoutExtension(ofd.FileName);
                    }
                }
            };

            PendingNewItem result = null;
            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtExe.Text))
                {
                    MessageBox.Show(dlg, I18n.T("dlg.err.empty_fields"), I18n.T("msg.info"));
                    return;
                }
                result = new PendingNewItem
                {
                    Scope = scopePath,
                    Title = txtTitle.Text.Trim(),
                    Exe = txtExe.Text.Trim(),
                    Args = txtArgs.Text.Trim()
                };
                dlg.DialogResult = true;
                dlg.Close();
            };
            btnCancel.Click += (s, e) => { dlg.Close(); };

            if (dlg.ShowDialog() == true) return result;
            return null;
        }

        public static string ShowSimpleInputDialog(Window owner, string title, string prompt)
        {
            string xaml = string.Format(@"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='{0}' Width='460' Height='185'
        WindowStartupLocation='CenterOwner' ResizeMode='NoResize'
        Background='#1E1E24' Foreground='#EAEAEA' FontFamily='Microsoft YaHei UI'>
    <Grid Margin='18'>
        <Grid.RowDefinitions>
            <RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='*'/><RowDefinition Height='Auto'/>
        </Grid.RowDefinitions>
        <TextBlock Grid.Row='0' Text='{1}' Margin='0,0,0,8' TextWrapping='Wrap'/>
        <TextBox x:Name='TxtVal' Grid.Row='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='8,5'/>
        <StackPanel Grid.Row='3' Orientation='Horizontal' HorizontalAlignment='Right'>
            <Button x:Name='BtnOk' Content='{2}' Width='96' Padding='8,6' Background='#2D6CDF' Foreground='#FFF' BorderBrush='#3B7DF2' Margin='0,0,8,0'/>
            <Button x:Name='BtnCancel' Content='{3}' Width='82' Padding='8,6' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </StackPanel>
    </Grid>
</Window>", Esc(title), Esc(prompt), Esc(I18n.T("dlg.ok")), Esc(I18n.T("dlg.cancel")));

            Window dlg = LoadXamlWindow(xaml, owner);
            TextBox txtVal = (TextBox)dlg.FindName("TxtVal");
            Button btnOk = (Button)dlg.FindName("BtnOk");
            Button btnCancel = (Button)dlg.FindName("BtnCancel");

            string result = "";
            btnOk.Click += (s, e) => { result = txtVal.Text.Trim(); dlg.DialogResult = true; dlg.Close(); };
            btnCancel.Click += (s, e) => { dlg.Close(); };
            if (dlg.ShowDialog() == true) return result;
            return "";
        }

        public static DynamicItemRule ShowNewDynamicItemDialog(Window owner)
        {
            string xaml = string.Format(@"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='{0}' Width='580' Height='460'
        WindowStartupLocation='CenterOwner' ResizeMode='NoResize'
        Background='#1E1E24' Foreground='#EAEAEA' FontFamily='Microsoft YaHei UI'>
    <Grid Margin='18'>
        <Grid.RowDefinitions>
            <RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/>
            <RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/>
            <RowDefinition Height='Auto'/><RowDefinition Height='*'/><RowDefinition Height='Auto'/>
        </Grid.RowDefinitions>
        <Grid Grid.Row='0' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='135'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='{1}' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtTitle' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
        </Grid>
        <Grid Grid.Row='1' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='135'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='{2}' VerticalAlignment='Center'/>
            <ComboBox x:Name='CmbType' Grid.Column='1'>
                <ComboBoxItem Tag='*' Content='{3}' IsSelected='True'/>
                <ComboBoxItem Tag='file' Content='{4}'/>
                <ComboBoxItem Tag='dir' Content='{5}'/>
                <ComboBoxItem Tag='back' Content='{6}'/>
                <ComboBoxItem Tag='dir|back' Content='{7}'/>
                <ComboBoxItem Tag='desktop' Content='{8}'/>
                <ComboBoxItem Tag='taskbar' Content='{9}'/>
            </ComboBox>
        </Grid>
        <Grid Grid.Row='2' Margin='0,0,0,6'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='135'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='{10}' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtExts' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4' ToolTip='{11}'/>
        </Grid>
        <StackPanel Grid.Row='3' Orientation='Horizontal' Margin='135,0,0,10'>
            <Button x:Name='BtnExtZip' Content='{12}' Padding='8,2' Margin='0,0,6,0' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
            <Button x:Name='BtnExtImg' Content='{13}' Padding='8,2' Margin='0,0,6,0' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
            <Button x:Name='BtnExtScript' Content='{14}' Padding='8,2' Margin='0,0,6,0' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
            <Button x:Name='BtnExtDoc' Content='{15}' Padding='8,2' Margin='0,0,6,0' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
            <Button x:Name='BtnExtClear' Content='{16}' Padding='8,2' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
        </StackPanel>
        <Grid Grid.Row='4' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='135'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='{17}' VerticalAlignment='Center'/>
            <ComboBox x:Name='CmbKeyMod' Grid.Column='1'>
                <ComboBoxItem Tag='none' Content='{18}' IsSelected='True'/>
                <ComboBoxItem Tag='shift' Content='{19}'/>
                <ComboBoxItem Tag='ctrl' Content='{20}'/>
                <ComboBoxItem Tag='alt' Content='{21}'/>
            </ComboBox>
        </Grid>
        <Grid Grid.Row='5' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='135'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
            <TextBlock Text='{22}' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtCmd' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
            <Button x:Name='BtnBrowse' Grid.Column='2' Content='{23}' Margin='6,0,0,0' Padding='10,4' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </Grid>
        <Grid Grid.Row='6' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='135'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='{24}' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtArgs' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
        </Grid>
        <StackPanel Grid.Row='7' Margin='135,2,0,0'>
            <CheckBox x:Name='ChkAdmin' Content='{25}' Foreground='#EAEAEA' Margin='0,0,0,8'/>
            <Grid>
                <Grid.ColumnDefinitions><ColumnDefinition Width='95'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                <TextBlock Text='{26}' Foreground='#B5B5C3' VerticalAlignment='Center'/>
                <TextBox x:Name='TxtImage' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,3' ToolTip='{27}'/>
            </Grid>
        </StackPanel>
        <StackPanel Grid.Row='8' Orientation='Horizontal' HorizontalAlignment='Right'>
            <Button x:Name='BtnOk' Content='{28}' Width='96' Padding='8,6' Background='#2D6CDF' Foreground='#FFF' BorderBrush='#3B7DF2' Margin='0,0,8,0'/>
            <Button x:Name='BtnCancel' Content='{29}' Width='82' Padding='8,6' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </StackPanel>
    </Grid>
</Window>",
                Esc(I18n.T("dlg.dyn.title")),
                Esc(I18n.T("dlg.dyn.name")),
                Esc(I18n.T("dlg.dyn.where")),
                Esc(I18n.T("dlg.dyn.where_all")),
                Esc(I18n.T("dlg.dyn.where_file")),
                Esc(I18n.T("dlg.dyn.where_dir")),
                Esc(I18n.T("dlg.dyn.where_back")),
                Esc(I18n.T("dlg.dyn.where_dirback")),
                Esc(I18n.T("dlg.dyn.where_desktop")),
                Esc(I18n.T("dlg.dyn.where_taskbar")),
                Esc(I18n.T("dlg.dyn.ext")),
                Esc(I18n.T("dlg.dyn.ext_tip")),
                Esc(I18n.T("dlg.dyn.ext_zip")),
                Esc(I18n.T("dlg.dyn.ext_img")),
                Esc(I18n.T("dlg.dyn.ext_script")),
                Esc(I18n.T("dlg.dyn.ext_doc")),
                Esc(I18n.T("dlg.dyn.ext_clear")),
                Esc(I18n.T("dlg.dyn.keys")),
                Esc(I18n.T("dlg.dyn.keys_none")),
                Esc(I18n.T("dlg.dyn.keys_shift")),
                Esc(I18n.T("dlg.dyn.keys_ctrl")),
                Esc(I18n.T("dlg.dyn.keys_alt")),
                Esc(I18n.T("dlg.dyn.cmd")),
                Esc(I18n.T("dlg.new_item.browse")),
                Esc(I18n.T("dlg.dyn.args")),
                Esc(I18n.T("dlg.dyn.admin")),
                Esc(I18n.T("dlg.dyn.icon")),
                Esc(I18n.T("dlg.dyn.icon_tip")),
                Esc(I18n.T("dlg.ok")),
                Esc(I18n.T("dlg.cancel")));

            Window dlg = LoadXamlWindow(xaml, owner);
            TextBox txtTitle = (TextBox)dlg.FindName("TxtTitle");
            ComboBox cmbType = (ComboBox)dlg.FindName("CmbType");
            TextBox txtExts = (TextBox)dlg.FindName("TxtExts");
            ComboBox cmbKeyMod = (ComboBox)dlg.FindName("CmbKeyMod");
            TextBox txtCmd = (TextBox)dlg.FindName("TxtCmd");
            TextBox txtArgs = (TextBox)dlg.FindName("TxtArgs");
            CheckBox chkAdmin = (CheckBox)dlg.FindName("ChkAdmin");
            TextBox txtImage = (TextBox)dlg.FindName("TxtImage");
            Button btnBrowse = (Button)dlg.FindName("BtnBrowse");
            Button btnOk = (Button)dlg.FindName("BtnOk");
            Button btnCancel = (Button)dlg.FindName("BtnCancel");

            txtArgs.Text = "\"@sel.path\"";
            ((Button)dlg.FindName("BtnExtZip")).Click += (s, e) => { txtExts.Text = ".zip,.7z,.rar"; };
            ((Button)dlg.FindName("BtnExtImg")).Click += (s, e) => { txtExts.Text = ".png,.jpg,.jpeg,.webp"; };
            ((Button)dlg.FindName("BtnExtScript")).Click += (s, e) => { txtExts.Text = ".py,.ps1,.bat"; };
            ((Button)dlg.FindName("BtnExtDoc")).Click += (s, e) => { txtExts.Text = ".md,.txt,.json"; };
            ((Button)dlg.FindName("BtnExtClear")).Click += (s, e) => { txtExts.Text = ""; };

            btnBrowse.Click += (s, e) =>
            {
                using (System.Windows.Forms.OpenFileDialog ofd = new System.Windows.Forms.OpenFileDialog())
                {
                    ofd.Filter = I18n.T("dlg.exe_filter");
                    if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        txtCmd.Text = ofd.FileName;
                        if (string.IsNullOrWhiteSpace(txtTitle.Text))
                            txtTitle.Text = Path.GetFileNameWithoutExtension(ofd.FileName);
                    }
                }
            };

            DynamicItemRule result = null;
            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtCmd.Text))
                {
                    MessageBox.Show(dlg, I18n.T("dlg.err.empty_fields"), I18n.T("msg.info"));
                    return;
                }
                result = new DynamicItemRule
                {
                    Title = txtTitle.Text.Trim(),
                    Cmd = txtCmd.Text.Trim(),
                    Args = txtArgs.Text.Trim(),
                    Type = (string)((ComboBoxItem)cmbType.SelectedItem).Tag,
                    Exts = txtExts.Text.Trim(),
                    KeyMod = (string)((ComboBoxItem)cmbKeyMod.SelectedItem).Tag,
                    Admin = (chkAdmin.IsChecked == true),
                    Image = txtImage.Text.Trim()
                };
                dlg.DialogResult = true;
                dlg.Close();
            };
            btnCancel.Click += (s, e) => { dlg.Close(); };

            if (dlg.ShowDialog() == true) return result;
            return null;
        }
    }
}
