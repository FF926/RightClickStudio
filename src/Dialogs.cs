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
        private static Window LoadXamlWindow(string xaml, Window owner)
        {
            using (StringReader sr = new StringReader(xaml))
            using (XmlReader xr = XmlReader.Create(sr))
            {
                Window w = (Window)XamlReader.Load(xr);
                if (owner != null) w.Owner = owner;
                return w;
            }
        }

        public static PendingNewItem ShowNewMenuItemDialog(Window owner, string scopeLabel, string scopePath)
        {
            string xaml = string.Format(@"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='新建右键菜单项 - {0}' Width='480' Height='270'
        WindowStartupLocation='CenterOwner' ResizeMode='NoResize'
        Background='#1E1E24' Foreground='#EAEAEA' FontFamily='Microsoft YaHei UI'>
    <Grid Margin='18'>
        <Grid.RowDefinitions>
            <RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='*'/><RowDefinition Height='Auto'/>
        </Grid.RowDefinitions>
        <Grid Grid.Row='0' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='90'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='显示名称' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtTitle' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
        </Grid>
        <Grid Grid.Row='1' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='90'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
            <TextBlock Text='程序路径' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtExe' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
            <Button x:Name='BtnBrowse' Grid.Column='2' Content='浏览...' Margin='6,0,0,0' Padding='10,4' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </Grid>
        <Grid Grid.Row='2' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='90'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='启动参数' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtArgs' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
        </Grid>
        <TextBlock Grid.Row='3' Text='提示：%1 表示选中的文件/文件夹，%V 表示当前背景目录' Foreground='#8E8E9E' VerticalAlignment='Top'/>
        <StackPanel Grid.Row='4' Orientation='Horizontal' HorizontalAlignment='Right'>
            <Button x:Name='BtnOk' Content='确定添加' Width='90' Padding='8,6' Background='#2D6CDF' Foreground='#FFF' BorderBrush='#3B7DF2' Margin='0,0,8,0'/>
            <Button x:Name='BtnCancel' Content='取消' Width='76' Padding='8,6' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </StackPanel>
    </Grid>
</Window>", System.Security.SecurityElement.Escape(scopeLabel));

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
                    ofd.Filter = "可执行文件 (*.exe;*.bat;*.cmd)|*.exe;*.bat;*.cmd|所有文件 (*.*)|*.*";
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
                    MessageBox.Show(dlg, "请填写显示名称和程序路径。", "提示");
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
            <Button x:Name='BtnOk' Content='确定添加' Width='90' Padding='8,6' Background='#2D6CDF' Foreground='#FFF' BorderBrush='#3B7DF2' Margin='0,0,8,0'/>
            <Button x:Name='BtnCancel' Content='取消' Width='76' Padding='8,6' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </StackPanel>
    </Grid>
</Window>", System.Security.SecurityElement.Escape(title), System.Security.SecurityElement.Escape(prompt));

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
            string xaml = @"
<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        Title='条件动态菜单向导' Width='560' Height='450'
        WindowStartupLocation='CenterOwner' ResizeMode='NoResize'
        Background='#1E1E24' Foreground='#EAEAEA' FontFamily='Microsoft YaHei UI'>
    <Grid Margin='18'>
        <Grid.RowDefinitions>
            <RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/>
            <RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/>
            <RowDefinition Height='Auto'/><RowDefinition Height='*'/><RowDefinition Height='Auto'/>
        </Grid.RowDefinitions>
        <Grid Grid.Row='0' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='115'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='1. 菜单显示名称' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtTitle' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
        </Grid>
        <Grid Grid.Row='1' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='115'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='2. 在哪出现' VerticalAlignment='Center'/>
            <ComboBox x:Name='CmbType' Grid.Column='1'>
                <ComboBoxItem Tag='*' Content='所有位置 (*)' IsSelected='True'/>
                <ComboBoxItem Tag='file' Content='仅点击文件时'/>
                <ComboBoxItem Tag='dir' Content='仅点击文件夹时'/>
                <ComboBoxItem Tag='back' Content='仅点击空白背景时'/>
                <ComboBoxItem Tag='dir|back' Content='文件夹或空白背景'/>
                <ComboBoxItem Tag='desktop' Content='仅桌面'/>
                <ComboBoxItem Tag='taskbar' Content='仅任务栏'/>
            </ComboBox>
        </Grid>
        <Grid Grid.Row='2' Margin='0,0,0,6'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='115'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='3. 限定文件后缀' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtExts' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4' ToolTip='留空表示不限'/>
        </Grid>
        <StackPanel Grid.Row='3' Orientation='Horizontal' Margin='115,0,0,10'>
            <Button x:Name='BtnExtZip' Content='压缩包' Padding='8,2' Margin='0,0,6,0' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
            <Button x:Name='BtnExtImg' Content='图片' Padding='8,2' Margin='0,0,6,0' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
            <Button x:Name='BtnExtScript' Content='脚本 (.py/.ps1)' Padding='8,2' Margin='0,0,6,0' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
            <Button x:Name='BtnExtDoc' Content='文档 (.md/.txt)' Padding='8,2' Margin='0,0,6,0' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
            <Button x:Name='BtnExtClear' Content='不限' Padding='8,2' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A' FontSize='11'/>
        </StackPanel>
        <Grid Grid.Row='4' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='115'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='4. 按键触发条件' VerticalAlignment='Center'/>
            <ComboBox x:Name='CmbKeyMod' Grid.Column='1'>
                <ComboBoxItem Tag='none' Content='普通右键直接显示' IsSelected='True'/>
                <ComboBoxItem Tag='shift' Content='按住 Shift + 右键才显示'/>
                <ComboBoxItem Tag='ctrl' Content='按住 Ctrl + 右键才显示'/>
                <ComboBoxItem Tag='alt' Content='按住 Alt + 右键才显示'/>
            </ComboBox>
        </Grid>
        <Grid Grid.Row='5' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='115'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
            <TextBlock Text='5. 执行程序/命令' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtCmd' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
            <Button x:Name='BtnBrowse' Grid.Column='2' Content='浏览...' Margin='6,0,0,0' Padding='10,4' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </Grid>
        <Grid Grid.Row='6' Margin='0,0,0,10'>
            <Grid.ColumnDefinitions><ColumnDefinition Width='115'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
            <TextBlock Text='6. 启动参数 (可选)' VerticalAlignment='Center'/>
            <TextBox x:Name='TxtArgs' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,4'/>
        </Grid>
        <StackPanel Grid.Row='7' Margin='115,2,0,0'>
            <CheckBox x:Name='ChkAdmin' Content='以管理员身份运行 (admin=true)' Foreground='#EAEAEA' Margin='0,0,0,8'/>
            <Grid>
                <Grid.ColumnDefinitions><ColumnDefinition Width='85'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
                <TextBlock Text='图标 (可选)' Foreground='#B5B5C3'/>
                <TextBox x:Name='TxtImage' Grid.Column='1' Background='#2B2B33' Foreground='#FFF' BorderBrush='#444452' Padding='6,3' ToolTip='留空默认继承程序图标'/>
            </Grid>
        </StackPanel>
        <StackPanel Grid.Row='8' Orientation='Horizontal' HorizontalAlignment='Right'>
            <Button x:Name='BtnOk' Content='确定添加' Width='90' Padding='8,6' Background='#2D6CDF' Foreground='#FFF' BorderBrush='#3B7DF2' Margin='0,0,8,0'/>
            <Button x:Name='BtnCancel' Content='取消' Width='76' Padding='8,6' Background='#32323D' Foreground='#FFF' BorderBrush='#4A4A5A'/>
        </StackPanel>
    </Grid>
</Window>";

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
                    ofd.Filter = "可执行文件 (*.exe;*.bat;*.cmd)|*.exe;*.bat;*.cmd|所有文件 (*.*)|*.*";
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
                    MessageBox.Show(dlg, "请填写显示名称和程序路径。", "提示");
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
