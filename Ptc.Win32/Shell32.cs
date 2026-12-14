using System;
using System.Runtime.InteropServices;

namespace Ptc.Win32;

public static class Shell32
{
	[DllImport("shell32.dll", ExactSpelling = true)]
	internal static extern void ILFree(nint pidlList);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	internal static extern nint ILCreateFromPathW(string pszPath);

	[DllImport("shell32.dll", ExactSpelling = true)]
	internal static extern int SHOpenFolderAndSelectItems(nint pidlList, uint cild, nint children, uint dwFlags);

	public static bool OpenContainingFolderAndSelectFile(string filePath)
	{
		nint num = ILCreateFromPathW(filePath);
		int num2 = 0;
		if (num != IntPtr.Zero)
		{
			num2 = SHOpenFolderAndSelectItems(num, 0u, IntPtr.Zero, 0u);
			ILFree(num);
		}
		return num2 >= 0;
	}
}
