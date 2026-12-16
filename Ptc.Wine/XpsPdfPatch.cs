using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Ptc.Core;

namespace Ptc.Wine;

/// <summary>
/// Replaces the external XpsPrint.dll shim and its winspool EnumJobs
/// hot-patch. Runs from a module initializer when [wine] pdf_patch is enabled
/// and the process is running under Wine (ntdll!wine_get_version exists).
///
///   XpsPrint.dll!StartXpsPrintJob  -> managed hook that captures the XPS
///                                     stream and converts it to PDF in-process
///   winspool.drv!EnumJobsA/W       -> stub returning TRUE with zero jobs so
///                                     WPF's PrintQueue enumeration does not
///                                     throw right after the PDF is written
/// </summary>
internal static class XpsPdfPatch
{
	private const int DefaultDpi = 150;

	private const int MinDpi = 48;

	private const int MaxDpi = 600;

	private static int _installed;

	private static int _dpi = DefaultDpi;

	/// <summary>Render dpi used for PDF pages (and mathcad_print_preview PNGs): [wine] pdf_dpi, clamped.</summary>
	internal static int ConfiguredDpi => _dpi;

	// Both delegates are reachable from native code written by ExportPatcher;
	// static fields keep them rooted for the life of the process.
	private static StartXpsPrintJobDelegate _startHook;

	private static EnumJobsDelegate _enumJobsHook;

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int StartXpsPrintJobDelegate(IntPtr printerName, IntPtr jobName, IntPtr outputFileName, IntPtr progressEvent, IntPtr completionEvent, IntPtr pagesOn, uint pagesOnCount, IntPtr xpsPrintJob, IntPtr documentStream, IntPtr printTicketStream);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int EnumJobsDelegate(IntPtr printer, uint firstJob, uint numberOfJobs, uint level, IntPtr jobs, uint bufferSize, IntPtr bytesNeeded, IntPtr jobsReturned);

	[ModuleInitializer]
	internal static void ModuleInit()
	{
		try
		{
			if (!IsWine())
			{
				return;
			}
			if (!CoreIni.GetBool("wine", "pdf_patch", true))
			{
				CoreLogger.Write("wine", "pdf_patch disabled in ini");
				return;
			}
			if (Interlocked.Exchange(ref _installed, 1) != 0)
			{
				return;
			}
			Install();
		}
		catch (Exception ex)
		{
			CoreLogger.Write("wine", "patch init failed: " + ex.Message);
		}
	}

	private static bool IsWine()
	{
		IntPtr ntdll = NativeMethods.GetModuleHandleW("ntdll.dll");
		return ntdll != IntPtr.Zero && NativeMethods.GetProcAddress(ntdll, "wine_get_version") != IntPtr.Zero;
	}

	private static int ClampDpi(int requested)
	{
		if (requested < MinDpi)
		{
			return MinDpi;
		}
		if (requested > MaxDpi)
		{
			return MaxDpi;
		}
		return requested;
	}

	private static void Install()
	{
		_dpi = ClampDpi(CoreIni.GetInt("wine", "pdf_dpi", DefaultDpi));
		PatchXpsPrint();
		PatchWinspool();
	}

	private static void PatchXpsPrint()
	{
		IntPtr module = NativeMethods.LoadLibraryW("XpsPrint.dll");
		if (module == IntPtr.Zero)
		{
			CoreLogger.Write("wine", "XpsPrint.dll load failed, error=" + NativeMethods.GetLastError());
			return;
		}
		IntPtr export = NativeMethods.GetProcAddress(module, "StartXpsPrintJob");
		if (export == IntPtr.Zero)
		{
			CoreLogger.Write("wine", "XpsPrint.dll loaded but StartXpsPrintJob export was not found");
			return;
		}
		_startHook = StartXpsPrintJobHook;
		IntPtr replacement = Marshal.GetFunctionPointerForDelegate(_startHook);
		bool patched = ExportPatcher.Patch(export, replacement);
		CoreLogger.Write("wine", "XpsPrint.dll!StartXpsPrintJob patch " + (patched ? "applied" : "FAILED") + " (dpi=" + _dpi + ")");
	}

	private static void PatchWinspool()
	{
		IntPtr module = NativeMethods.LoadLibraryW("winspool.drv");
		if (module == IntPtr.Zero)
		{
			CoreLogger.Write("wine", "winspool.drv load failed, error=" + NativeMethods.GetLastError());
			return;
		}
		_enumJobsHook = EnumJobsHook;
		IntPtr replacement = Marshal.GetFunctionPointerForDelegate(_enumJobsHook);
		IntPtr wide = NativeMethods.GetProcAddress(module, "EnumJobsW");
		IntPtr ansi = NativeMethods.GetProcAddress(module, "EnumJobsA");
		bool wideOk = ExportPatcher.Patch(wide, replacement);
		bool ansiOk = ExportPatcher.Patch(ansi, replacement);
		CoreLogger.Write("wine", "winspool.drv!EnumJobs patch W=" + (wide != IntPtr.Zero && wideOk ? "ok" : "FAILED") + " A=" + (ansi != IntPtr.Zero && ansiOk ? "ok" : "FAILED"));
	}

	private static int StartXpsPrintJobHook(IntPtr printerName, IntPtr jobName, IntPtr outputFileName, IntPtr progressEvent, IntPtr completionEvent, IntPtr pagesOn, uint pagesOnCount, IntPtr xpsPrintJob, IntPtr documentStream, IntPtr printTicketStream)
	{
		try
		{
			if (xpsPrintJob != IntPtr.Zero)
			{
				Marshal.WriteIntPtr(xpsPrintJob, IntPtr.Zero);
			}
			if (documentStream != IntPtr.Zero)
			{
				Marshal.WriteIntPtr(documentStream, IntPtr.Zero);
			}
			if (printTicketStream != IntPtr.Zero)
			{
				Marshal.WriteIntPtr(printTicketStream, IntPtr.Zero);
			}
			string output = outputFileName == IntPtr.Zero ? null : Marshal.PtrToStringUni(outputFileName);
			if (string.IsNullOrEmpty(output) || documentStream == IntPtr.Zero)
			{
				CoreLogger.Write("wine", "StartXpsPrintJob: E_INVALIDARG (print-to-file requires outputFileName and documentStream)");
				return XpsPrintConstants.E_INVALIDARG;
			}

			int hr = XpsCom.CreateJob(output, completionEvent, _dpi, out IntPtr job, out IntPtr stream);
			if (hr != XpsPrintConstants.S_OK)
			{
				return hr;
			}
			if (xpsPrintJob != IntPtr.Zero)
			{
				Marshal.WriteIntPtr(xpsPrintJob, job);
			}
			else
			{
				// No job object requested: the stream alone keeps the state
				// alive, so drop the reference that would have gone to the caller.
				ReleaseNative(job);
			}
			Marshal.WriteIntPtr(documentStream, stream);
			string jobText = jobName == IntPtr.Zero ? "" : Marshal.PtrToStringUni(jobName);
			CoreLogger.Write("wine", "StartXpsPrintJob: '" + jobText + "' -> " + output);
			return XpsPrintConstants.S_OK;
		}
		catch (Exception ex)
		{
			CoreLogger.Write("wine", "StartXpsPrintJob hook failed: " + ex.Message);
			return XpsPrintConstants.E_FAIL;
		}
	}

	private static void ReleaseNative(IntPtr unknown)
	{
		if (unknown == IntPtr.Zero)
		{
			return;
		}
		IntPtr vtable = Marshal.ReadIntPtr(unknown, 0);
		IntPtr releasePtr = Marshal.ReadIntPtr(vtable, 2 * IntPtr.Size);
		ReleaseDelegate release = Marshal.GetDelegateForFunctionPointer<ReleaseDelegate>(releasePtr);
		release(unknown);
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate uint ReleaseDelegate(IntPtr self);

	private static int EnumJobsHook(IntPtr printer, uint firstJob, uint numberOfJobs, uint level, IntPtr jobs, uint bufferSize, IntPtr bytesNeeded, IntPtr jobsReturned)
	{
		try
		{
			if (printer == IntPtr.Zero)
			{
				NativeMethods.SetLastError(NativeMethods.ERROR_INVALID_HANDLE);
				return 0;
			}
			if (bytesNeeded != IntPtr.Zero)
			{
				Marshal.WriteInt32(bytesNeeded, 0);
			}
			if (jobsReturned != IntPtr.Zero)
			{
				Marshal.WriteInt32(jobsReturned, 0);
			}
			return 1;
		}
		catch (Exception)
		{
			return 0;
		}
	}
}
