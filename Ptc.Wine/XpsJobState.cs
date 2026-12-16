using System;
using System.IO;
using Ptc.Core;

namespace Ptc.Wine;

/// <summary>
/// One print job: captures everything written to the document stream, then
/// converts the XPS to PDF on Close and signals the completion event. Shared by
/// the IXpsPrintJob and IXpsPrintJobStream COM objects; cleaned up when both
/// have been released.
/// </summary>
internal sealed class XpsJobState
{
	private readonly object _sync = new object();

	private readonly MemoryStream _buffer = new MemoryStream();

	private readonly string _outputFileName;

	private readonly IntPtr _completionEvent;

	private readonly bool _ownsEvent;

	private readonly int _dpi;

	private uint _jobId;

	private int _currentDocument;

	private int _currentPage;

	private int _currentPageTotal;

	private int _completion;

	private int _jobStatus;

	private bool _closed;

	private bool _cancelled;

	private bool _signaled;

	private bool _faulted;

	private int _refs = 2;

	internal IntPtr JobPtr;

	internal IntPtr StreamPtr;

	internal XpsJobState(string outputFileName, IntPtr completionEvent, int dpi)
	{
		_outputFileName = outputFileName;
		_dpi = dpi;
		_jobId = (uint)(Environment.TickCount & 0x7FFFFFFF);
		_completion = XpsPrintConstants.XpsJobInProgress;
		if (completionEvent != IntPtr.Zero)
		{
			if (NativeMethods.DuplicateHandle(NativeMethods.GetCurrentProcess(), completionEvent, NativeMethods.GetCurrentProcess(), out IntPtr duplicate, 0u, inheritHandle: false, NativeMethods.DUPLICATE_SAME_ACCESS))
			{
				_completionEvent = duplicate;
				_ownsEvent = true;
			}
			else
			{
				// Duplication is best effort; the caller's handle stays valid
				// until it wakes up on it.
				_completionEvent = completionEvent;
			}
		}
	}

	internal int Write(IntPtr source, uint count, out uint written)
	{
		written = 0u;
		if (source == IntPtr.Zero && count != 0)
		{
			return XpsPrintConstants.STG_E_WRITEFAULT;
		}
		byte[] chunk = new byte[count];
		if (count != 0)
		{
			System.Runtime.InteropServices.Marshal.Copy(source, chunk, 0, (int)count);
		}
		lock (_sync)
		{
			if (_closed || _faulted)
			{
				return XpsPrintConstants.STG_E_WRITEFAULT;
			}
			if (_buffer.Length + count > XpsPrintConstants.MaxCaptureBytes)
			{
				_faulted = true;
				return XpsPrintConstants.E_OUTOFMEMORY;
			}
			_buffer.Write(chunk, 0, chunk.Length);
			written = count;
		}
		return XpsPrintConstants.S_OK;
	}

	internal void Cancel()
	{
		lock (_sync)
		{
			if (_closed)
			{
				return;
			}
			_cancelled = true;
		}
	}

	internal void CloseStream()
	{
		byte[] xps;
		lock (_sync)
		{
			if (_closed)
			{
				return;
			}
			_closed = true;
			if (_cancelled)
			{
				_completion = XpsPrintConstants.XpsJobCancelled;
				_jobStatus = XpsPrintConstants.E_ABORT;
				_currentDocument = 1;
				XpsPreviewCapture.Claim()?.Complete("print job cancelled");
				SignalLocked();
				return;
			}
			if (_faulted)
			{
				_completion = XpsPrintConstants.XpsJobFailed;
				_jobStatus = XpsPrintConstants.E_FAIL;
				_currentDocument = 1;
				XpsPreviewCapture.Claim()?.Complete("print job failed (xps capture fault)");
				SignalLocked();
				return;
			}
			_currentDocument = 1;
			xps = _buffer.ToArray();
		}

		// Null unless mathcad_print_preview armed a capture: then PNG pages are written too.
		XpsPreviewCapture.Session capture = XpsPreviewCapture.Claim();
		int hr = XpsPrintConstants.E_FAIL;
		string error = null;
		try
		{
			hr = XpsToPdf.ConvertToFile(xps, _outputFileName, _dpi, ReportProgress, IsCancelled, capture, out error);
		}
		finally
		{
			capture?.Complete(hr >= 0 ? null : "pdf conversion failed: " + (error ?? (hr == XpsPrintConstants.E_ABORT ? "cancelled" : "unknown")));
		}
		lock (_sync)
		{
			if (hr == XpsPrintConstants.E_ABORT || _cancelled)
			{
				_completion = XpsPrintConstants.XpsJobCancelled;
				_jobStatus = XpsPrintConstants.E_ABORT;
				CoreLogger.Write("wine", "xps job " + _jobId + " cancelled -> " + _outputFileName);
			}
			else if (hr >= 0)
			{
				_completion = XpsPrintConstants.XpsJobCompleted;
				_jobStatus = XpsPrintConstants.S_OK;
				if (_currentPageTotal > 0)
				{
					_currentPage = _currentPageTotal;
				}
				CoreLogger.Write("wine", "xps job " + _jobId + " -> pdf ok, pages=" + _currentPageTotal + ", " + _outputFileName + " (" + xps.Length + " bytes xps)");
			}
			else
			{
				_completion = XpsPrintConstants.XpsJobFailed;
				_jobStatus = XpsPrintConstants.E_FAIL;
				CoreLogger.Write("wine", "xps job " + _jobId + " -> pdf failed: " + (error ?? "unknown") + " (" + _outputFileName + ")");
			}
			SignalLocked();
		}
	}

	private bool IsCancelled()
	{
		lock (_sync)
		{
			return _cancelled;
		}
	}

	private void ReportProgress(int page, int total)
	{
		lock (_sync)
		{
			_currentPage = page;
			_currentPageTotal = total;
		}
	}

	internal XpsJobStatus Snapshot()
	{
		lock (_sync)
		{
			return new XpsJobStatus
			{
				JobId = _jobId,
				CurrentDocument = _currentDocument,
				CurrentPage = _currentPage,
				CurrentPageTotal = _currentPageTotal,
				Completion = _completion,
				JobStatus = _jobStatus
			};
		}
	}

	private void SignalLocked()
	{
		if (_signaled)
		{
			return;
		}
		_signaled = true;
		if (_completionEvent != IntPtr.Zero)
		{
			NativeMethods.SetEvent(_completionEvent);
		}
	}

	internal void Release()
	{
		lock (_sync)
		{
			_refs--;
			if (_refs > 0)
			{
				return;
			}
			_buffer.Dispose();
			if (_ownsEvent && _completionEvent != IntPtr.Zero)
			{
				NativeMethods.CloseHandle(_completionEvent);
			}
		}
	}
}
