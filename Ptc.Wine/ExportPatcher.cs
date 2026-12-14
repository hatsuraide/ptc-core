using System;
using System.Runtime.InteropServices;

namespace Ptc.Wine;

/// <summary>
/// Rewrites the first 12 bytes of a native function to
/// <c>mov rax, replacement ; jmp rax</c> (x64). The page is made writable for
/// the copy and restored to its previous protection afterwards.
/// </summary>
internal static class ExportPatcher
{
	private const int StubSize = 12;

	public static bool Patch(IntPtr target, IntPtr replacement)
	{
		if (target == IntPtr.Zero || replacement == IntPtr.Zero)
		{
			return false;
		}

		byte[] code = new byte[StubSize];
		code[0] = 0x48;
		code[1] = 0xB8;
		long address = replacement.ToInt64();
		for (int i = 0; i < 8; i++)
		{
			code[2 + i] = (byte)(address >> (8 * i));
		}
		code[10] = 0xFF;
		code[11] = 0xE0;

		if (!NativeMethods.VirtualProtect(target, (UIntPtr)StubSize, NativeMethods.PAGE_EXECUTE_READWRITE, out uint oldProtect))
		{
			return false;
		}
		try
		{
			Marshal.Copy(code, 0, target, StubSize);
		}
		finally
		{
			NativeMethods.VirtualProtect(target, (UIntPtr)StubSize, oldProtect, out uint _);
		}
		NativeMethods.FlushInstructionCache(NativeMethods.GetCurrentProcess(), target, (UIntPtr)StubSize);
		return true;
	}
}
