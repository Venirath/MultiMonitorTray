using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiMonitorTray
{
    public class TrayMirrorForm : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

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
                cp.ExStyle |= 0x00000008; // WS_EX_TOPMOST
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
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
            refreshTimer.Interval = 200; // Ekran tazeleme süresi
            refreshTimer.Tick += (s, e) => 
            {
                SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
                this.Invalidate();
            };
            refreshTimer.Start();
        }

        public TrayMirrorForm() : this(1) { }

        private bool IsFullScreenMode()
        {
            if (NativeMethods.SHQueryUserNotificationState(out NativeMethods.QUERY_USER_NOTIFICATION_STATE state) == 0)
            {
                return state == NativeMethods.QUERY_USER_NOTIFICATION_STATE.QUNS_BUSY ||
                       state == NativeMethods.QUERY_USER_NOTIFICATION_STATE.QUNS_RUNNING_D3D_FULL_SCREEN ||
                       state == NativeMethods.QUERY_USER_NOTIFICATION_STATE.QUNS_PRESENTATION_MODE;
            }
            return false;
        }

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
            // SHIFT + Sol Tık ile pencereyi taşıma
            if (e.Button == MouseButtons.Left && Control.ModifierKeys == Keys.Shift)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private async void TrayMirrorForm_MouseClick(object? sender, MouseEventArgs e)
        {
            // Taşıma modunda değilsek VE sistem tam ekranda değilse tıklamayı işle
            if (Control.ModifierKeys != Keys.Shift && lastTrayHandle != IntPtr.Zero)
            {
                // Sistem tam ekran modundaysa tıklamayı yut, işlem yapma
                if (IsFullScreenMode())
                {
                    return;
                }

                try
                {
                    bool isRight = (e.Button == MouseButtons.Right);

                    // 1. Mevcut fare konumunu sakla
                    NativeMethods.GetCursorPos(out NativeMethods.POINT originalPos);

                    // 2. Ana tepsideki hedef koordinatı hesapla
                    int targetX = lastTrayRect.Left + e.X;
                    int targetY = lastTrayRect.Top + e.Y;

                    // 3. Tepsi penceresine odak ver ve imleci hedefe götür
                    NativeMethods.SetForegroundWindow(lastTrayHandle);
                    NativeMethods.SetCursorPos(targetX, targetY);

                    await Task.Delay(15);

                    // 4. Tıklamayı gerçekleştir
                    uint downFlag = isRight ? NativeMethods.MOUSEEVENTF_RIGHTDOWN : NativeMethods.MOUSEEVENTF_LEFTDOWN;
                    uint upFlag = isRight ? NativeMethods.MOUSEEVENTF_RIGHTUP : NativeMethods.MOUSEEVENTF_LEFTUP;

                    NativeMethods.INPUT[] inputs = new NativeMethods.INPUT[2];
                    inputs[0].type = NativeMethods.INPUT_MOUSE;
                    inputs[0].mi.dwFlags = downFlag;

                    inputs[1].type = NativeMethods.INPUT_MOUSE;
                    inputs[1].mi.dwFlags = upFlag;

                    NativeMethods.SendInput(2, inputs, Marshal.SizeOf(typeof(NativeMethods.INPUT)));

                    await Task.Delay(25);

                    // 5. İmleci eski konumuna geri getir
                    NativeMethods.SetCursorPos(originalPos.X, originalPos.Y);
                }
                catch { }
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

                        NativeMethods.RedrawWindow(lastTrayHandle, IntPtr.Zero, IntPtr.Zero, NativeMethods.RDW_INVALIDATE | NativeMethods.RDW_UPDATENOW);

                        IntPtr hdc = e.Graphics.GetHdc();
                        bool success = NativeMethods.PrintWindow(lastTrayHandle, hdc, NativeMethods.PW_RENDERFULLCONTENT);
                        e.Graphics.ReleaseHdc(hdc);

                        if (!success)
                        {
                            e.Graphics.CopyFromScreen(lastTrayRect.Left, lastTrayRect.Top, 0, 0, new Size(width, height));
                        }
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
