using System;
using System.IO;
using System.Text;
using System.Windows;

namespace RightClickStudio
{
    public static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            try
            {
                if (args != null && args.Length >= 2 && args[0] == "--apply")
                {
                    NilesoftEngine.ExecuteApplyPayload(args[1]);
                    return 0;
                }
                if (args != null && args.Length >= 2 && args[0] == "--restore")
                {
                    NilesoftEngine.ExecuteRestoreBackup(args[1], NilesoftEngine.DetectNilesoftDir());
                    return 0;
                }
                if (args != null && args.Length >= 2 && args[0] == "--capture")
                {
                    MainWindow capWin = new MainWindow();
                    capWin.CaptureScreenshots(args[1]);
                    return 0;
                }
                if (args != null && args.Length >= 1 && args[0] == "--self-test")
                {
                    MainWindow testWin = new MainWindow();
                    string report = testWin.RunSelfTest();
                    if (args.Length >= 2)
                    {
                        File.WriteAllText(args[1], report, Encoding.UTF8);
                    }
                    return 0;
                }

                MainWindow win = new MainWindow();
                win.Show();
                return 0;
            }
            catch (Exception ex)
            {
                if (args != null && args.Length >= 2 && args[0] == "--self-test")
                {
                    File.WriteAllText(args[1], "ERROR: " + ex.ToString(), Encoding.UTF8);
                    return 1;
                }
                MessageBox.Show("启动或执行异常：\n" + ex.Message, "RightClick Studio", MessageBoxButton.OK, MessageBoxImage.Error);
                return 1;
            }
        }
    }
}
