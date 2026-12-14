using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Ptc.Core;

namespace Ptc.Wine;

/// <summary>
/// Gives Mathcad's borderless WPF main window (WindowStyle=None) a real
/// server-side frame under Wine, replacing the KWin window rule and the
/// xdotool nudge in the launcher.
///
/// Active only when [wine] titlebar is enabled (default true) and the process
/// is running under Wine (ntdll!wine_get_version exists). A background thread
/// waits for the main window, adds the caption/menu/resize style bits with
/// SetWindowLongPtr + SetWindowPos(SWP_FRAMECHANGED), nudges the window down
/// when the frame would sit above the top of the screen, and watches for WPF
/// resetting the style.
/// </summary>
internal static class TitlebarPatch
{
	private const int GWL_STYLE = -16;

	private const int GWLP_WNDPROC = -4;

	private const uint WM_NCCALCSIZE = 0x0083;

	private const long WS_CAPTION = 0x00C00000L;

	private const long WS_SYSMENU = 0x00080000L;

	private const long WS_MINIMIZEBOX = 0x00020000L;

	private const long WS_MAXIMIZEBOX = 0x00010000L;

	private const long WS_THICKFRAME = 0x00040000L;

	private const long WS_CLIPSIBLINGS = 0x04000000L;

	private const long WantedStyle = WS_CAPTION | WS_SYSMENU | WS_MINIMIZEBOX | WS_MAXIMIZEBOX | WS_THICKFRAME | WS_CLIPSIBLINGS;

	private const uint SWP_NOSIZE = 0x0001;

	private const uint SWP_NOMOVE = 0x0002;

	private const uint SWP_NOZORDER = 0x0004;

	private const uint SWP_NOACTIVATE = 0x0010;

	private const uint SWP_FRAMECHANGED = 0x0020;

	private const int SM_CYCAPTION = 4;

	private const int SM_CYSIZEFRAME = 33;

	private const int SM_CXPADDEDBORDER = 92;

	private const int MinFrameHeight = 30;

	private const int WaitPollMs = 500;

	private const int WindowWaitMs = 300000;

	private const int FastPhaseMs = 60000;

	private const int FastIntervalMs = 2000;

	private const int SlowIntervalMs = 10000;

	private const int MonitorTotalMs = 180000;

	private const int MaxReapplications = 10;

	private static int _started;

	private static Thread _thread;

	// Kept rooted for the life of the process: the window procedure runs on the
	// WPF UI thread after the worker thread has installed it.
	private static EnumWindowsProc _enumWindows;

	private static WndProcDelegate _subclassProc;

	private static IntPtr _oldWndProc;

	private static IntPtr _subclassedHwnd;

	[ModuleInitializer]
	internal static void ModuleInit()
	{
		try
		{
			if (!IsWine())
			{
				return;
			}
			if (!CoreIni.GetBool("wine", "titlebar", true))
			{
				CoreLogger.Write("titlebar", "titlebar disabled in ini");
				return;
			}
			if (Interlocked.Exchange(ref _started, 1) != 0)
			{
				return;
			}
			_thread = new Thread(Run)
			{
				IsBackground = true,
				Name = "TitlebarPatch"
			};
			_thread.Start();
			CoreLogger.Write("titlebar", "module init: worker started");
		}
		catch (Exception ex)
		{
			CoreLogger.Write("titlebar", "module init failed: " + ex.Message);
		}
	}

	private static bool IsWine()
	{
		IntPtr ntdll = NativeMethods.GetModuleHandleW("ntdll.dll");
		return ntdll != IntPtr.Zero && NativeMethods.GetProcAddress(ntdll, "wine_get_version") != IntPtr.Zero;
	}

	private static void Run()
	{
		try
		{
			IntPtr hwnd = WaitForMainWindow();
			if (hwnd == IntPtr.Zero)
			{
				CoreLogger.Write("titlebar", "main window not found within " + WindowWaitMs / 1000 + "s, giving up");
				return;
			}
			CoreLogger.Write("titlebar", "main window found hwnd=0x" + hwnd.ToInt64().ToString("X") + " title='" + WindowTitle(hwnd) + "'");
			ApplyStyle(hwnd, initial: true);
			FixPositionOnce(hwnd);
			Monitor(hwnd);
		}
		catch (Exception ex)
		{
			CoreLogger.Write("titlebar", "worker failed: " + ex.GetType().Name + ": " + ex.Message);
		}
	}

	// ------------------------------------------------------------------ window lookup

	private static IntPtr WaitForMainWindow()
	{
		Stopwatch clock = Stopwatch.StartNew();
		while (clock.ElapsedMilliseconds < WindowWaitMs)
		{
			IntPtr hwnd = FindMainWindow();
			if (hwnd != IntPtr.Zero)
			{
				return hwnd;
			}
			Thread.Sleep(WaitPollMs);
		}
		return IntPtr.Zero;
	}

	private static IntPtr FindMainWindow()
	{
		try
		{
			Process self = Process.GetCurrentProcess();
			self.Refresh();
			IntPtr main = self.MainWindowHandle;
			if (IsMainWindow(main))
			{
				return main;
			}
		}
		catch (Exception)
		{
		}

		// Process.MainWindowHandle can stay zero for a Wine/WPF window that has
		// not been promoted to the process's main window yet; enumerate and
		// match by owning process + title instead.
		IntPtr found = IntPtr.Zero;
		uint pid = (uint)Environment.ProcessId;
		EnumWindowsProc callback = delegate(IntPtr hwnd, IntPtr lParam)
		{
			GetWindowThreadProcessId(hwnd, out uint owner);
			if (owner != pid || !IsWindowVisible(hwnd))
			{
				return true;
			}
			int length = GetWindowTextLengthW(hwnd);
			if (length <= 0)
			{
				return true;
			}
			StringBuilder text = new StringBuilder(length + 1);
			GetWindowTextW(hwnd, text, text.Capacity);
			if (text.ToString().IndexOf("Mathcad", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return true;
			}
			if (!GetWindowRect(hwnd, out RECT rect) || rect.Right - rect.Left <= 0 || rect.Bottom - rect.Top <= 0)
			{
				return true;
			}
			found = hwnd;
			return false;
		};
		EnumWindows(callback, IntPtr.Zero);
		return found;
	}

	private static bool IsMainWindow(IntPtr hwnd)
	{
		if (hwnd == IntPtr.Zero || !IsWindow(hwnd) || !IsWindowVisible(hwnd))
		{
			return false;
		}
		if (GetWindowTextLengthW(hwnd) <= 0)
		{
			return false;
		}
		string title = WindowTitle(hwnd);
		return title.IndexOf("Mathcad", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static string WindowTitle(IntPtr hwnd)
	{
		int length = GetWindowTextLengthW(hwnd);
		if (length <= 0)
		{
			return "";
		}
		StringBuilder text = new StringBuilder(length + 1);
		GetWindowTextW(hwnd, text, text.Capacity);
		return text.ToString();
	}

	// ------------------------------------------------------------------ style + placement

	private static void ApplyStyle(IntPtr hwnd, bool initial)
	{
		bool subclassed = EnsureSubclass(hwnd);

		long style = GetWindowLongPtrW(hwnd, GWL_STYLE).ToInt64();
		long missing = WantedStyle & ~style;
		if (missing == 0)
		{
			if (!initial && !subclassed)
			{
				return;
			}
			// WPF's custom chrome reports a client rect that covers the caption
			// area, so Wine treats the window as client-decorated and keeps
			// _MOTIF_WM_HINTS decorations at 0 even when the style bits are
			// already there. A framed SetWindowPos after the subclass makes Wine
			// recompute the non-client area and publish decorations.
			bool framed = SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, SWP_FRAMECHANGED | SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);
			CoreLogger.Write("titlebar", "style already set (0x" + style.ToString("X8") + "), non-client area and frame change requested: " + (framed ? "ok" : "FAILED error=" + Marshal.GetLastPInvokeError()));
			return;
		}

		long updated = style | WantedStyle;
		Marshal.SetLastPInvokeError(0);
		IntPtr previous = SetWindowLongPtrW(hwnd, GWL_STYLE, new IntPtr(updated));
		int error = Marshal.GetLastPInvokeError();
		if (previous == IntPtr.Zero && error != 0)
		{
			CoreLogger.Write("titlebar", "SetWindowLongPtrW failed, error=" + error);
			return;
		}

		bool positioned = SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, SWP_FRAMECHANGED | SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);
		CoreLogger.Write("titlebar", "style applied: 0x" + style.ToString("X8") + " -> 0x" + updated.ToString("X8") + " missing=0x" + missing.ToString("X8") + " frame=" + (positioned ? "ok" : "FAILED error=" + Marshal.GetLastPInvokeError()));
	}

	private static bool EnsureSubclass(IntPtr hwnd)
	{
		if (_subclassedHwnd == hwnd)
		{
			return false;
		}
		if (_subclassedHwnd != IntPtr.Zero)
		{
			return false;
		}
		_subclassProc = SubclassProc;
		IntPtr newProc = Marshal.GetFunctionPointerForDelegate(_subclassProc);
		IntPtr oldProc = SetWindowLongPtrW(hwnd, GWLP_WNDPROC, newProc);
		int error = Marshal.GetLastPInvokeError();
		if (oldProc == IntPtr.Zero)
		{
			CoreLogger.Write("titlebar", "SetWindowLongPtrW(GWLP_WNDPROC) failed, error=" + error);
			return false;
		}
		_oldWndProc = oldProc;
		_subclassedHwnd = hwnd;
		CoreLogger.Write("titlebar", "window procedure subclassed for WM_NCCALCSIZE");
		return true;
	}

	private static IntPtr SubclassProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
	{
		if (msg == WM_NCCALCSIZE && wParam != IntPtr.Zero)
		{
			// Let Wine compute the standard non-client area for the caption and
			// frame bits we added; WPF's custom chrome otherwise covers it.
			return DefWindowProcW(hwnd, msg, wParam, lParam);
		}
		return CallWindowProcW(_oldWndProc, hwnd, msg, wParam, lParam);
	}

	private static void FixPositionOnce(IntPtr hwnd)
	{
		// The window manager applies the new frame asynchronously after the
		// motif hints change; give it a moment before measuring.
		Thread.Sleep(300);

		int frameHeight = GetSystemMetrics(SM_CYCAPTION) + GetSystemMetrics(SM_CYSIZEFRAME) + GetSystemMetrics(SM_CXPADDEDBORDER);
		if (frameHeight < MinFrameHeight)
		{
			// Wine's metrics do not include KWin's server-side titlebar; the
			// desktop default is about 30 px.
			frameHeight = MinFrameHeight;
		}

		if (!GetWindowRect(hwnd, out RECT rect))
		{
			return;
		}
		POINT client = new POINT();
		ClientToScreen(hwnd, ref client);
		if (IsZoomed(hwnd))
		{
			CoreLogger.Write("titlebar", "position skipped: maximized (top=" + rect.Top + " clientTop=" + client.Y + " frameHeight=" + frameHeight + ")");
			return;
		}
		if (rect.Top >= frameHeight && client.Y > 0)
		{
			CoreLogger.Write("titlebar", "position ok: top=" + rect.Top + " clientTop=" + client.Y + " frameHeight=" + frameHeight);
			return;
		}

		int x = rect.Left < 0 ? 0 : rect.Left;
		bool moved = SetWindowPos(hwnd, IntPtr.Zero, x, frameHeight, 0, 0, SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);
		CoreLogger.Write("titlebar", "off-screen fix: top=" + rect.Top + " clientTop=" + client.Y + " -> y=" + frameHeight + " (caption=" + GetSystemMetrics(SM_CYCAPTION) + " frame=" + GetSystemMetrics(SM_CYSIZEFRAME) + " pad=" + GetSystemMetrics(SM_CXPADDEDBORDER) + ") " + (moved ? "ok" : "FAILED error=" + Marshal.GetLastPInvokeError()));
	}

	private static void Monitor(IntPtr hwnd)
	{
		Stopwatch clock = Stopwatch.StartNew();
		int reapplied = 0;
		while (clock.ElapsedMilliseconds < MonitorTotalMs)
		{
			int interval = clock.ElapsedMilliseconds < FastPhaseMs ? FastIntervalMs : SlowIntervalMs;
			Thread.Sleep(interval);
			if (!IsWindow(hwnd) || !IsWindowVisible(hwnd))
			{
				CoreLogger.Write("titlebar", "main window gone, monitor stopped");
				return;
			}

			long style = GetWindowLongPtrW(hwnd, GWL_STYLE).ToInt64();
			long missing = WantedStyle & ~style;
			if (missing == 0)
			{
				continue;
			}

			reapplied++;
			if (reapplied > MaxReapplications)
			{
				CoreLogger.Write("titlebar", "style reset " + reapplied + " times, giving up after " + MaxReapplications + " reapplications");
				return;
			}
			CoreLogger.Write("titlebar", "style reset detected (missing=0x" + missing.ToString("X8") + "), reapplying #" + reapplied);
			ApplyStyle(hwnd, initial: false);
		}
		CoreLogger.Write("titlebar", "monitor finished after " + MonitorTotalMs / 1000 + "s, reapplications=" + reapplied);
	}

	// ------------------------------------------------------------------ Win32

	private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

	private delegate IntPtr WndProcDelegate(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

	[StructLayout(LayoutKind.Sequential)]
	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct POINT
	{
		public int X;

		public int Y;
	}

	[DllImport("user32.dll", EntryPoint = "EnumWindows", SetLastError = true)]
	private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);

	[DllImport("user32.dll")]
	private static extern bool IsWindow(IntPtr hwnd);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(IntPtr hwnd);

	[DllImport("user32.dll")]
	private static extern bool IsZoomed(IntPtr hwnd);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern int GetWindowTextW(IntPtr hwnd, StringBuilder text, int maxCount);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern int GetWindowTextLengthW(IntPtr hwnd);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
	private static extern IntPtr GetWindowLongPtrW(IntPtr hwnd, int index);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
	private static extern IntPtr SetWindowLongPtrW(IntPtr hwnd, int index, IntPtr newValue);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(IntPtr hwnd, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr DefWindowProcW(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CallWindowProcW(IntPtr previous, IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool ClientToScreen(IntPtr hwnd, ref POINT point);

	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int index);
}
