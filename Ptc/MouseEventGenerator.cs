using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using Ptc.Win32;
using Ptc.Wpf;

namespace Ptc;

public class MouseEventGenerator
{
	private const SendMouseInputFlags _moveFlags = SendMouseInputFlags.Move | SendMouseInputFlags.Absolute | SendMouseInputFlags.VirtualDesk;

	private const SendMouseInputFlags _moveRelativeFlags = SendMouseInputFlags.Move | SendMouseInputFlags.VirtualDesk;

	private const SendMouseInputFlags _downHereFlags = SendMouseInputFlags.LeftDown | SendMouseInputFlags.VirtualDesk;

	private const SendMouseInputFlags _upHereFlags = SendMouseInputFlags.LeftUp | SendMouseInputFlags.VirtualDesk;

	private const SendMouseInputFlags _downFlags = SendMouseInputFlags.LeftDown | SendMouseInputFlags.Absolute | SendMouseInputFlags.VirtualDesk;

	private const SendMouseInputFlags _upFlags = SendMouseInputFlags.LeftUp | SendMouseInputFlags.Absolute | SendMouseInputFlags.VirtualDesk;

	public static void GenerateMouseClick(Point wpfScreenPoint, int clickCount)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		NormalizeCoordinates(wpfScreenPoint, out var x, out var y);
		for (int i = 0; i < clickCount; i++)
		{
			MouseClickFromNormalizedCoordinates(x, y);
		}
		WpfUtils.DoEvents();
		Thread.Sleep((int)(User32.GetDoubleClickTime() + 1));
	}

	public static void GenerateMouseMove(Point point)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		NormalizeCoordinates(point, out var x, out var y);
		User32.POINT pt = default;
		User32.GetCursorPos(ref pt);
		NormalizeCoordinates(new Point((double)pt.x, (double)pt.y), out var x2, out var y2);
		int num = Math.Max(Math.Abs(x - x2), Math.Abs(y - y2));
		int num2 = 1;
		if (num > 50)
		{
			num2 = Math.Min(100, num / 50);
		}
		int num3 = num / num2 - 1;
		double num4 = (double)(x - x2) / (double)num3;
		double num5 = (double)(y - y2) / (double)num3;
		for (int i = 0; i < num3; i++)
		{
			int x3 = x2 + (int)((double)i * num4);
			int y3 = y2 + (int)((double)i * num5);
			SendMouseInput(x3, y3, SendMouseInputFlags.Move | SendMouseInputFlags.Absolute | SendMouseInputFlags.VirtualDesk);
			WpfUtils.DoEvents();
		}
		SendMouseInput(x, y, SendMouseInputFlags.Move | SendMouseInputFlags.Absolute | SendMouseInputFlags.VirtualDesk);
		WpfUtils.DoEvents();
	}

	public static void GenerateMouseUp()
	{
		SendMouseInput(0, 0, SendMouseInputFlags.LeftUp | SendMouseInputFlags.VirtualDesk);
	}

	public static void GenerateMouseDown()
	{
		SendMouseInput(0, 0, SendMouseInputFlags.LeftDown | SendMouseInputFlags.VirtualDesk);
	}

	public static void GenerateMouseClick(double screenX, double screenY, int repeatCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GenerateMouseClick(new Point(screenX, screenY), repeatCount);
	}

	public static void GenerateMouseClick(double screenX, double screenY)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GenerateMouseClick(new Point(screenX, screenY), 1);
	}

	public static void GenerateMouseClick(Point screenPoint)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		GenerateMouseClick(screenPoint, 1);
	}

	public static void GenerateMouseDrag(Point startScreenPoint, Point endScreenPoint)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GenerateMouseMove(startScreenPoint);
		GenerateMouseDown();
		GenerateMouseMove(endScreenPoint);
		GenerateMouseUp();
	}

	private static void MouseClickFromNormalizedCoordinates(int x, int y)
	{
		SendMouseInput(x, y, SendMouseInputFlags.Move | SendMouseInputFlags.Absolute | SendMouseInputFlags.VirtualDesk);
		SendMouseInput(0, 0, SendMouseInputFlags.LeftDown | SendMouseInputFlags.VirtualDesk);
		SendMouseInput(0, 0, SendMouseInputFlags.LeftUp | SendMouseInputFlags.VirtualDesk);
	}

	private static void SendMouseInput(int x, int y, SendMouseInputFlags flags)
	{
		User32.INPUT mi = new User32.INPUT
		{
			type = 0,
			union = 
			{
				mouseInput = 
				{
					dx = x,
					dy = y,
					mouseData = 0,
					dwFlags = (int)flags,
					time = 0,
					dwExtraInfo = new IntPtr(0)
				}
			}
		};
		if (User32.SendInput(1, ref mi, Marshal.SizeOf(mi)) == 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
	}

	private static void NormalizeCoordinates(Point rawPoint, out int x, out int y)
	{
		int systemMetrics = User32.GetSystemMetrics(78);
		int systemMetrics2 = User32.GetSystemMetrics(79);
		int systemMetrics3 = User32.GetSystemMetrics(76);
		int systemMetrics4 = User32.GetSystemMetrics(77);
		double num = (rawPoint.X - (double)systemMetrics3) * 65536.0 / (double)systemMetrics + (double)(65536 / (systemMetrics * 2));
		double num2 = (rawPoint.Y - (double)systemMetrics4) * 65536.0 / (double)systemMetrics2 + (double)(65536 / (systemMetrics2 * 2));
		x = (int)num;
		y = (int)num2;
	}
}
