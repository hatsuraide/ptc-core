using System;
using System.Runtime.InteropServices;

namespace Ptc.Wine;

[StructLayout(LayoutKind.Sequential)]
internal struct XpsJobStatus
{
	public uint JobId;

	public int CurrentDocument;

	public int CurrentPage;

	public int CurrentPageTotal;

	public int Completion;

	public int JobStatus;
}

internal static class XpsPrintConstants
{
	public const int S_OK = 0;

	public const int E_FAIL = unchecked((int)0x80004005);

	public const int E_ABORT = unchecked((int)0x80004004);

	public const int E_NOINTERFACE = unchecked((int)0x80004002);

	public const int E_NOTIMPL = unchecked((int)0x80004001);

	public const int E_INVALIDARG = unchecked((int)0x80070057);

	public const int E_OUTOFMEMORY = unchecked((int)0x8007000E);

	public const int STG_E_WRITEFAULT = unchecked((int)0x8003001D);

	public const int XpsJobInProgress = 0;

	public const int XpsJobCompleted = 1;

	public const int XpsJobCancelled = 2;

	public const int XpsJobFailed = 3;

	// A corrupted or hostile stream length must not grow the capture buffer
	// without bound. XPS for a dense worksheet is a few MB at most.
	public const int MaxCaptureBytes = 512 * 1024 * 1024;

	public static readonly Guid IidIUnknown = new Guid("00000000-0000-0000-c000-000000000046");

	public static readonly Guid IidISequentialStream = new Guid("0c733a30-2a1c-11ce-ade5-00aa0044773d");

	public static readonly Guid IidIXpsPrintJob = new Guid("5ab89b06-8194-425f-ab3b-d7a96e350161");

	public static readonly Guid IidIXpsPrintJobStream = new Guid("7a77dc5f-45d6-4dff-9307-d8cb846347ca");
}
