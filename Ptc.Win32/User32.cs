using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Ptc.Win32;

public static class User32
{
	public struct INPUT
	{
		public int type;

		public INPUTUNION union;
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct INPUTUNION
	{
		[FieldOffset(0)]
		public MOUSEINPUT mouseInput;

		[FieldOffset(0)]
		public KEYBDINPUT keyboardInput;
	}

	public struct MOUSEINPUT
	{
		public int dx;

		public int dy;

		public int mouseData;

		public int dwFlags;

		public int time;

		public nint dwExtraInfo;
	}

	public struct POINT
	{
		public int x;

		public int y;
	}

	public struct KEYBDINPUT
	{
		public short wVk;

		public short wScan;

		public int dwFlags;

		public int time;

		public nint dwExtraInfo;
	}

	public struct HWND
	{
		private nint _value;

		public static HWND NULL => new HWND
		{
			_value = IntPtr.Zero
		};

		public static HWND Cast(nint hwnd)
		{
			return new HWND
			{
				_value = hwnd
			};
		}

		public static implicit operator nint(HWND hwnd)
		{
			return hwnd._value;
		}

		public static bool operator ==(HWND lhs, HWND rhs)
		{
			return lhs._value == rhs._value;
		}

		public static bool operator !=(HWND lhs, HWND rhs)
		{
			return lhs._value != rhs._value;
		}

		public override bool Equals(object oCompare)
		{
			HWND hWND = Cast((nint)(HWND)oCompare);
			return _value == hWND._value;
		}

		public override int GetHashCode()
		{
			return (int)_value;
		}
	}

	public static readonly nint INVALID_HANDLE_VALUE = new IntPtr(-1);

	public const int VK_SHIFT = 16;

	public const int VK_CONTROL = 17;

	public const int VK_MENU = 18;

	public const int KEYEVENTF_EXTENDEDKEY = 1;

	public const int KEYEVENTF_KEYUP = 2;

	public const int KEYEVENTF_UNICODE = 4;

	public const int KEYEVENTF_SCANCODE = 8;

	public const int MOUSEEVENTF_VIRTUALDESK = 16384;

	public const int EM_SETSEL = 177;

	public const int EM_GETLINECOUNT = 186;

	public const int EM_LINEFROMCHAR = 201;

	public const int SM_CXMAXTRACK = 59;

	public const int SM_CYMAXTRACK = 60;

	public const int SM_XVIRTUALSCREEN = 76;

	public const int SM_YVIRTUALSCREEN = 77;

	public const int SM_CXVIRTUALSCREEN = 78;

	public const int SM_CYVIRTUALSCREEN = 79;

	public const int SM_SWAPBUTTON = 23;

	public const int GWL_STYLE = -16;

	public const int GWL_EXSTYLE = -20;

	public const int WS_VSCROLL = 2097152;

	public const int WS_HSCROLL = 1048576;

	public const int ES_MULTILINE = 4;

	public const int ES_AUTOVSCROLL = 64;

	public const int ES_AUTOHSCROLL = 128;

	public const int INPUT_MOUSE = 0;

	public const int INPUT_KEYBOARD = 1;

	public const uint MF_BYCOMMAND = 0u;

	public const uint SC_RESTORE = 61728u;

	public const uint SC_MINIMIZE = 61472u;

	public const uint SC_MAXIMIZE = 61488u;

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int SendInput(int nInputs, ref INPUT mi, int cbSize);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool GetCursorPos(ref POINT pt);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int MapVirtualKey(int nVirtKey, int nMapType);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int GetAsyncKeyState(int nVirtKey);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int GetKeyState(int nVirtKey);

	[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
	internal static extern int GetKeyboardState(byte[] keystate);

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "keybd_event", ExactSpelling = true)]
	internal static extern void Keybd_event(byte vk, byte scan, int flags, int extrainfo);

	[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
	internal static extern int SetKeyboardState(byte[] keystate);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern nint SendMessage(HWND hWnd, int nMsg, nint wParam, nint lParam);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern nint SendMessage(HWND hWnd, int nMsg, nint wParam, StringBuilder lParam);

	[DllImport("user32.dll")]
	public static extern int GetSystemMetrics(int metric);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int GetWindowLong(HWND hWnd, int nIndex);

	[DllImport("user32.dll")]
	public static extern uint GetDoubleClickTime();

	[DllImport("user32.dll")]
	public static extern nint GetSystemMenu(nint hWnd, bool bRevert);

	[DllImport("user32.dll")]
	public static extern bool DeleteMenu(nint hMenu, uint uPosition, uint uFlags);
}
