using Microsoft.Win32;
using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MultiMonitorTray
{
    public class TrayMirrorForm : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private System.Windows.Forms.Timer refreshTimer;
        private IntPtr lastTrayHandle = IntPtr.Zero;
        private NativeMethods.RECT lastTrayRect;
        private int screenIndex;
        private string configPath;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000008; // WS_EX_TOPMOST: Sürekli en üstte
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW: Alt+Tab menüsünde görünmez
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE: Odak almaz
                return cp;
            }
        }

        protected override bool ShowWithoutActivation => true;

        public TrayMirrorForm(int monitorIndex)
        {
            this.screenIndex = monitorIndex;
            this.configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"position_monitor_{screenIndex}.txt");

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.Size = new Size(300, 48);
            this.TopMost = true;
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.ShowInTaskbar = false;

            this.SetStyle(ControlStyles.AllPaintingInWmPaint | 
                           ControlStyles.UserPaint | 
                           ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            LoadSavedPosition();

            this.MouseDown += TrayMirrorForm_MouseDown;
            this.MouseClick += TrayMirrorForm_MouseClick;
            this.LocationChanged += (s, e) => SavePosition(); 

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 500;
            refreshTimer.Tick += (s, e) => 
            {
                this.Invalidate();
                this.BringToFront();
            };
            refreshTimer.Start();
        }

        public TrayMirrorForm() : this(1) { }

        private void LoadSavedPosition()
        {
            try
            {
                if (File.Exists(configPath))
                {
                    string[] lines = File.ReadAllLines(configPath);
                    if (lines.Length >= 2 && int.TryParse(lines[0], out int x) && int.TryParse(lines[1], out int y))
                    {
                        this.Location = new Point(x, y);
                        return;
                    }
                }
            }
            catch { }

            if (screenIndex < Screen.AllScreens.Length)
            {
                var targetScreen = Screen.AllScreens[screenIndex];
                int defaultX = targetScreen.Bounds.X + targetScreen.Bounds.Width - 320;
                int defaultY = targetScreen.Bounds.Y + targetScreen.Bounds.Height - 60;
                this.Location = new Point(defaultX, defaultY);
            }
            else
            {
                this.Location = new Point(100, 100);
            }
        }

        private void SavePosition()
        {
            try
            {
                File.WriteAllLines(configPath, new string[] { this.Location.X.ToString(), this.Location.Y.ToString() });
            }
            catch { }
        }

        private void TrayMirrorForm_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && Control.ModifierKeys == Keys.Shift)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void TrayMirrorForm_MouseClick(object? sender, MouseEventArgs e)
        {
            if (Control.ModifierKeys != Keys.Shift && lastTrayHandle != IntPtr.Zero)
            {
                int targetX = lastTrayRect.Left + e.X;
                int targetY = lastTrayRect.Top + e.Y;

                NativeMethods.GetCursorPos(out NativeMethods.POINT originalPos);
                NativeMethods.SetCursorPos(targetX, targetY);

                uint downFlag = e.Button == MouseButtons.Right ? NativeMethods.MOUSEEVENTF_RIGHTDOWN : NativeMethods.MOUSEEVENTF_LEFTDOWN;
                uint upFlag = e.Button == MouseButtons.Right ? NativeMethods.MOUSEEVENTF_RIGHTUP : NativeMethods.MOUSEEVENTF_LEFTUP;

                NativeMethods.mouse_event(downFlag, 0, 0, 0, UIntPtr.Zero);
                NativeMethods.mouse_event(upFlag, 0, 0, 0, UIntPtr.Zero);

                NativeMethods.SetCursorPos(originalPos.X, originalPos.Y);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            try
            {
                lastTrayHandle = TrayLocator.FindNotificationArea();

                if (lastTrayHandle != IntPtr.Zero && NativeMethods.GetWindowRect(lastTrayHandle, out lastTrayRect))
                {
                    int width = lastTrayRect.Right - lastTrayRect.Left;
                    int height = lastTrayRect.Bottom - lastTrayRect.Top;

                    if (width > 0 && height > 0)
                    {
                        if (this.Width != width || this.Height != height)
                        {
                            this.Size = new Size(width, height);
                        }

                        e.Graphics.CopyFromScreen(lastTrayRect.Left, lastTrayRect.Top, 0, 0, new Size(width, height));
                    }
                }
                else
                {
                    using (Font font = new Font("Segoe UI", 9, FontStyle.Regular))
                    using (Brush brush = new SolidBrush(Color.DarkGray))
                    {
                        e.Graphics.DrawString("Sistem tepsisi aranıyor...", font, brush, new PointF(10, 12));
                    }
                }
            }
            catch { }
        }
    }
}