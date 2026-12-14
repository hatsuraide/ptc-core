using System;
using System.IO;
using System.Printing;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace Ptc.Wpf.Printing;

public static class XpsPrintInterop
{
	private struct XPS_JOB_STATUS
	{
		public uint jobId;

		public int currentDocument;

		public int currentPage;

		public int currentPageTotal;

		public XPS_JOB_COMPLETION completion;

		public int jobStatus;
	}

	private enum XPS_JOB_COMPLETION
	{
		XPS_JOB_IN_PROGRESS,
		XPS_JOB_COMPLETED,
		XPS_JOB_CANCELLED,
		XPS_JOB_FAILED
	}

	[ComImport]
	[Guid("5ab89b06-8194-425f-ab3b-d7a96e350161")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IXpsPrintJob
	{
		void Cancel();

		XPS_JOB_STATUS GetJobStatus();
	}

	[ComImport]
	[Guid("7a77dc5f-45d6-4dff-9307-d8cb846347ca")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IXpsPrintJobStream
	{
		void Read([Out][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, uint cb, out uint pcbRead);

		void Write([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, uint cb, out uint pcbWritten);

		void Close();
	}

	[DllImport("XpsPrint.dll", CharSet = CharSet.Unicode)]
	private static extern int StartXpsPrintJob(string printerName, string jobName, string outputFileName, nint progressEvent, SafeWaitHandle completionEvent, [In][MarshalAs(UnmanagedType.LPArray)] byte[] printablePagesOn, uint printablePagesOnCount, out IXpsPrintJob xpsPrintJob, out IXpsPrintJobStream documentStream, nint printTicketStream);

	public static void XpsFileToPrinterFile(string printerName, string inputXpsFile, string outputPrinterFile, out int jobId)
	{
		using (ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: false))
		{
			Marshal.ThrowExceptionForHR(StartXpsPrintJob(printerName, null, outputPrinterFile, IntPtr.Zero, manualResetEvent.SafeWaitHandle, null, 0u, out var xpsPrintJob, out var documentStream, IntPtr.Zero));
			try
			{
				using (FileStream fileStream = new FileStream(inputXpsFile, FileMode.Open, FileAccess.Read))
				{
					byte[] array = new byte[4096];
					int cb;
					while ((cb = fileStream.Read(array, 0, array.Length)) > 0)
					{
						documentStream.Write(array, (uint)cb, out var _);
					}
				}
				documentStream.Close();
				manualResetEvent.WaitOne();
				XPS_JOB_STATUS jobStatus = xpsPrintJob.GetJobStatus();
				jobId = (int)jobStatus.jobId;
				switch (jobStatus.completion)
				{
				case XPS_JOB_COMPLETION.XPS_JOB_FAILED:
					throw Marshal.GetExceptionForHR(jobStatus.jobStatus) ?? new PrintJobException();
				case XPS_JOB_COMPLETION.XPS_JOB_CANCELLED:
					throw new PrintingCanceledException();
				case XPS_JOB_COMPLETION.XPS_JOB_IN_PROGRESS:
					throw new InvalidOperationException();
				default:
					DebugTools.FailAssertion($"{jobStatus.completion}");
					break;
				case XPS_JOB_COMPLETION.XPS_JOB_COMPLETED:
					break;
				}
			}
			finally
			{
				Marshal.ReleaseComObject(xpsPrintJob);
				Marshal.ReleaseComObject(documentStream);
			}
		}
		if (!File.Exists(outputPrinterFile))
		{
			throw new FileNotFoundException(outputPrinterFile);
		}
	}
}
