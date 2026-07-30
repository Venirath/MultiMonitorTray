using System;

namespace MultiMonitorTray
{
    /// <summary>
    /// Birincil ekrandaki gerçek görev çubuğunun içinden bildirim alanını
    /// (sistem tepsisi simgeleri) bulur. Explorer her yeniden başladığında
    /// pencere tutamaçları (handle) değişebileceği için bu arama periyodik
    /// olarak tekrarlanmalıdır.
    /// </summary>
    internal static class TrayLocator
    {
        public static IntPtr FindNotificationArea()
        {
            IntPtr shellTray = NativeMethods.FindWindow("Shell_TrayWnd", null);
            if (shellTray == IntPtr.Zero) return IntPtr.Zero;

            IntPtr trayNotify = NativeMethods.FindWindowEx(shellTray, IntPtr.Zero, "TrayNotifyWnd", null);
            if (trayNotify == IntPtr.Zero) return IntPtr.Zero;

            IntPtr sysPager = NativeMethods.FindWindowEx(trayNotify, IntPtr.Zero, "SysPager", null);
            if (sysPager == IntPtr.Zero) return trayNotify; // en azından saat+tepsi bloğunun tamamı

            IntPtr toolbar = NativeMethods.FindWindowEx(sysPager, IntPtr.Zero, "ToolbarWindow32", null);
            return toolbar != IntPtr.Zero ? toolbar : trayNotify;
        }
    }
}
