using Microsoft.Win32;
using System;
using System.Windows.Forms;

namespace MultiMonitorTray
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var mutex = new System.Threading.Mutex(true, "MultiMonitorTrayMirror_UniqueMutex", out bool createdNew))
            {
                if (!createdNew)
                {
                    return; // Zaten çalışıyorsa 2. kez açma
                }

                // Uygulama açıldığında SADECE 1 KERE çalışır
                EnsureAutoStart();

                int screenCount = Screen.AllScreens.Length;

                if (screenCount <= 1)
                {
                    return;
                }

                for (int i = 1; i < screenCount; i++)
                {
                    var form = new TrayMirrorForm(i);
                    form.Show();
                }

                Application.Run();
            }
        }

        private static void EnsureAutoStart()
        {
            try
            {
                string keyName = "MultiMonitorTray"; // Sabit anahtar ismi
                string exePath = Application.ExecutablePath;

                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key != null)
                    {
                        var currentValue = key.GetValue(keyName) as string;
                        string expectedValue = $"\"{exePath}\"";

                        if (currentValue != expectedValue)
                        {
                            key.SetValue(keyName, expectedValue);
                        }
                    }
                }
            }
            catch { }
        }
    }
}