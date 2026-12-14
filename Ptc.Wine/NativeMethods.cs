using System;
using System.Runtime.InteropServices;

namespace Ptc.Wine;

/// <summary>
/// Win32 calls used by the Wine PDF patch: module/export lookup, code-page
/// patching, event signalling and handle duplication.
/// </summary>
internal static class NativeMethods
{
	public const uint PAGE_EXECUTE_READWRITE = 0x40;

	public const uint DUPLICATE_SAME_ACCESS = 2;

	public const int ERROR_INVALID_HANDLE = 6;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern IntPtr LoadLibraryW(string fileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern IntPtr GetModuleHandleW(string moduleName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true, BestFitMapping = false)]
	public static extern IntPtr GetProcAddress(IntPtr module, string procName);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool VirtualProtect(IntPtr address, UIntPtr size, uint newProtect, out uint oldProtect);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool FlushInstructionCache(IntPtr process, IntPtr baseAddress, UIntPtr size);

	[DllImport("kernel32.dll")]
	public static extern IntPtr GetCurrentProcess();

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool DuplicateHandle(IntPtr sourceProcess, IntPtr sourceHandle, IntPtr targetProcess, out IntPtr targetHandle, uint desiredAccess, bool inheritHandle, uint options);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool CloseHandle(IntPtr handle);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool SetEvent(IntPtr handle);

	[DllImport("kernel32.dll")]
	public static extern int GetLastError();

	[DllImport("kernel32.dll")]
	public static extern void SetLastError(int errorCode);
}
