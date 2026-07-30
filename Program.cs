using System;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.Win32;

namespace MultiMonitorTray
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            SetStartup();

            ApplicationConfiguration.Initialize();

            // Ana ekran dışındaki tüm ikincil ekranlar için tepsi aynasını başlat
            Screen[] screens = Screen.AllScreens;

            if (screens.Length <= 1)
            {
                // Tek ekran varsa çalışmaya gerek yok
                MessageBox.Show("İkincil bir ekran algılanmadı. MultiMonitorTray yalnızca çoklu monitör kurulumlarında çalışır.", 
                                "MultiMonitorTray", 
                                MessageBoxButtons.OK, 
                                MessageBoxIcon.Information);
                return;
            }

            // İkincil ekranlar için formları oluştur
            for (int i = 0; i < screens.Length; i++)
            {
                // Birincil (Primary) ekranı atla, sadece ikincil ekranlara pencere aç
                if (!screens[i].Primary)
                {
                    TrayMirrorForm mirrorForm = new TrayMirrorForm(i);
                    mirrorForm.Show();
                }
            }

            Application.Run();
        }

        private static void SetStartup()
        {
            try
            {
                string? exePath = Environment.ProcessPath;
                if (string.IsNullOrEmpty(exePath))
                {
                    exePath = Process.GetCurrentProcess().MainModule?.FileName;
                }

                if (!string.IsNullOrEmpty(exePath))
                {
                    using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                    {
                        key?.SetValue("MultiMonitorTray", $"\"{exePath}\"");
                    }
                }
            }
            catch { }
        }
    }
}
