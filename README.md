Framework: .NET 8.0 (Windows Forms)

API Invocations: Win32 API (user32.dll - GetWindowRect, SetCursorPos, SendInput, PrintWindow)

OS: Windows 10 / Windows 11 (Multi-monitor support)

👨‍💻 CREDITS & ACKNOWLEDGMENTS
====================================================================
                    DEVELOPED BY Venirath
           Multi-Monitor Productivity Tools & Scripts
====================================================================
DEVELOPED & DESIGNED BY: Venirath

LICENSE: MIT License — Feel free to use, modify, and distribute.



# 🖥️ MultiMonitorTray

**MultiMonitorTray** is a lightweight and practical tool that dynamically mirrors the Windows Notification Area (System Tray) to **all your secondary monitors**, excluding the primary display.

It is specially developed for multi-monitor users who want to control background applications and system icons from their other screens without switching back to the main display.

---

## ✨ Features

* 🔄 **Dynamic Live Tray Mirroring:** Detects the total number of connected monitors and automatically opens a separate tray mirror on all secondary screens (2, 3, 4, 5...).
* 🖱️ **Fully Interactive:** Click on icons in the mirrored windows and directly use their right-click context menus during desktop or windowed usage.
* 📍 **Monitor-Based Position Memory:** Drag and drop the windows anywhere you like on any screen using `Shift + Left Click`. Positions are automatically saved individually for each screen (`position_monitor_X.txt`).
* 🚀 **One-Click Auto-Start (Zero-Config):** No installation required. On its first run, the `.exe` registers itself into the Windows Registry as a **single entry**, ensuring it won't clutter your startup list even if launched multiple times.
* 👻 **Background Mode (Taskbar-Free):** Hidden from the taskbar and `Alt + Tab` menu. Runs quietly in the background with minimal resource usage.

---

## 🛠️ Installation & Usage

### 1️⃣ Quick Start (For Users)
1. Extract the `MultiMonitorTray.exe` file to any location on your computer.
2. **Double-click** the **`MultiMonitorTray.exe`** file once.
3. That's it! The application runs in the background, positions the mirrors according to the connected secondary monitors, and automatically adds itself to startup.

### 2️⃣ Controls
* **Moving:** Hold down the `Shift` key on your keyboard and drag the window with your mouse to your desired location.
* **Clicking:** Left-click or right-click directly to use your system tray items.

---

## ⚠️ Known Limitations & Behavior in Fullscreen Modes

Due to the architectural design of the Windows Desktop Window Manager (DWM) and Windows UIPI (User Interface Privilege Isolation):

* **Exclusive Fullscreen Games & Media (YouTube Fullscreen):** When a video or game goes into **Exclusive Fullscreen Mode**, Windows detaches the primary Taskbar/System Tray from active message routing and gives exclusive mouse focus to the active media window.
* **Safety Click Bypass:** To prevent games/videos from unexpectedly losing focus or crashing, clicks on the mirrored tray are **automatically suppressed during true fullscreen mode**. 
* **Visual Continuity:** The tray mirror continues to render and show real-time icon updates on secondary screens even when a media/game is full screen. Full click functionality seamlessly resumes as soon as you exit full screen or use Windowed/Borderless Windowed modes.

---

## 🏗️ Developers & Building

If you want to compile the project from scratch or build a standalone `.exe`:

```bash
# Self-contained compressed single-file publish (runs even if .NET is not installed on the target machine):
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true
