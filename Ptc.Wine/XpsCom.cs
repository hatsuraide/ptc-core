using System;
using System.Runtime.InteropServices;

namespace Ptc.Wine;

/// <summary>
/// Hand-built COM objects for IXpsPrintJob (Cancel, GetJobStatus) and
/// IXpsPrintJobStream (Read, Write, Close). Each object is a plain native
/// [vtable, GCHandle to XpsJobState, refcount] block, so the managed side owns
/// the vtable, the IID checks and the lifetime without relying on the CLR's
/// COM wrapper machinery.
/// </summary>
internal static class XpsCom
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int QueryInterfaceDelegate(IntPtr self, ref Guid iid, out IntPtr ppv);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate uint AddRefDelegate(IntPtr self);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate uint ReleaseDelegate(IntPtr self);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int JobCancelDelegate(IntPtr self);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int JobGetStatusDelegate(IntPtr self, IntPtr status);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int StreamReadDelegate(IntPtr self, IntPtr buffer, uint count, IntPtr readOut);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int StreamWriteDelegate(IntPtr self, IntPtr buffer, uint count, IntPtr writtenOut);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int StreamCloseDelegate(IntPtr self);

	private const int OffsetVtable = 0;

	private const int OffsetHandle = 8;

	private const int OffsetRefCount = 16;

	private const int ObjectSize = 24;

	private static readonly object ReleaseSync = new object();

	// Rooted for the life of the process: the native vtables point at them.
	private static readonly QueryInterfaceDelegate QueryInterfaceRef = QueryInterface;

	private static readonly AddRefDelegate AddRefRef = AddRef;

	private static readonly ReleaseDelegate ReleaseRef = Release;

	private static readonly JobCancelDelegate CancelRef = JobCancel;

	private static readonly JobGetStatusDelegate GetStatusRef = GetStatus;

	private static readonly StreamReadDelegate ReadRef = Read;

	private static readonly StreamWriteDelegate WriteRef = Write;

	private static readonly StreamCloseDelegate CloseRef = Close;

	private static readonly IntPtr JobVtable = BuildVtable(QueryInterfaceRef, AddRefRef, ReleaseRef, CancelRef, GetStatusRef);

	private static readonly IntPtr StreamVtable = BuildVtable(QueryInterfaceRef, AddRefRef, ReleaseRef, ReadRef, WriteRef, CloseRef);

	private static IntPtr BuildVtable(params Delegate[] entries)
	{
		IntPtr memory = Marshal.AllocHGlobal(IntPtr.Size * entries.Length);
		for (int i = 0; i < entries.Length; i++)
		{
			Marshal.WriteIntPtr(memory, i * IntPtr.Size, Marshal.GetFunctionPointerForDelegate(entries[i]));
		}
		return memory;
	}

	/// <summary>
	/// Creates the paired job/stream objects. On success both pointers carry
	/// one reference each; the caller releases them when done.
	/// </summary>
	internal static int CreateJob(string outputFileName, IntPtr completionEvent, int dpi, out IntPtr job, out IntPtr stream)
	{
		job = IntPtr.Zero;
		stream = IntPtr.Zero;
		try
		{
			XpsJobState state = new XpsJobState(outputFileName, completionEvent, dpi);
			job = AllocateObject(JobVtable, state);
			stream = AllocateObject(StreamVtable, state);
			state.JobPtr = job;
			state.StreamPtr = stream;
			return XpsPrintConstants.S_OK;
		}
		catch (Exception)
		{
			FreeObject(job);
			FreeObject(stream);
			job = IntPtr.Zero;
			stream = IntPtr.Zero;
			return XpsPrintConstants.E_OUTOFMEMORY;
		}
	}

	private static IntPtr AllocateObject(IntPtr vtable, XpsJobState state)
	{
		IntPtr memory = Marshal.AllocHGlobal(ObjectSize);
		GCHandle handle = GCHandle.Alloc(state);
		Marshal.WriteIntPtr(memory, OffsetVtable, vtable);
		Marshal.WriteIntPtr(memory, OffsetHandle, GCHandle.ToIntPtr(handle));
		Marshal.WriteInt32(memory, OffsetRefCount, 1);
		return memory;
	}

	private static void FreeObject(IntPtr self)
	{
		if (self == IntPtr.Zero)
		{
			return;
		}
		IntPtr handlePtr = Marshal.ReadIntPtr(self, OffsetHandle);
		if (handlePtr != IntPtr.Zero)
		{
			GCHandle.FromIntPtr(handlePtr).Free();
		}
		Marshal.FreeHGlobal(self);
	}

	private static XpsJobState StateOf(IntPtr self)
	{
		IntPtr handlePtr = Marshal.ReadIntPtr(self, OffsetHandle);
		return (XpsJobState)GCHandle.FromIntPtr(handlePtr).Target;
	}

	private static bool IsJobObject(XpsJobState state, IntPtr self)
	{
		return state.JobPtr == self;
	}

	private static int QueryInterface(IntPtr self, ref Guid iid, out IntPtr ppv)
	{
		ppv = IntPtr.Zero;
		try
		{
			XpsJobState state = StateOf(self);
			bool isJob = IsJobObject(state, self);
			if (iid == XpsPrintConstants.IidIUnknown || iid == (isJob ? XpsPrintConstants.IidIXpsPrintJob : XpsPrintConstants.IidIXpsPrintJobStream) || (!isJob && iid == XpsPrintConstants.IidISequentialStream))
			{
				AddRefCore(self);
				ppv = self;
				return XpsPrintConstants.S_OK;
			}
			return XpsPrintConstants.E_NOINTERFACE;
		}
		catch (Exception)
		{
			ppv = IntPtr.Zero;
			return XpsPrintConstants.E_NOINTERFACE;
		}
	}

	private static uint AddRef(IntPtr self)
	{
		try
		{
			return AddRefCore(self);
		}
		catch (Exception)
		{
			return 0u;
		}
	}

	private static uint AddRefCore(IntPtr self)
	{
		lock (ReleaseSync)
		{
			int count = Marshal.ReadInt32(self, OffsetRefCount) + 1;
			Marshal.WriteInt32(self, OffsetRefCount, count);
			return (uint)count;
		}
	}

	private static uint Release(IntPtr self)
	{
		try
		{
			XpsJobState state;
			bool isJob;
			lock (ReleaseSync)
			{
				int count = Marshal.ReadInt32(self, OffsetRefCount) - 1;
				Marshal.WriteInt32(self, OffsetRefCount, count);
				if (count > 0)
				{
					return (uint)count;
				}
				state = StateOf(self);
				isJob = IsJobObject(state, self);
				if (isJob)
				{
					state.JobPtr = IntPtr.Zero;
				}
				else
				{
					state.StreamPtr = IntPtr.Zero;
				}
				FreeObject(self);
			}
			state.Release();
			return 0u;
		}
		catch (Exception)
		{
			return 0u;
		}
	}

	private static int JobCancel(IntPtr self)
	{
		try
		{
			StateOf(self).Cancel();
		}
		catch (Exception)
		{
		}
		return XpsPrintConstants.S_OK;
	}

	private static int GetStatus(IntPtr self, IntPtr status)
	{
		if (status == IntPtr.Zero)
		{
			return XpsPrintConstants.E_INVALIDARG;
		}
		try
		{
			XpsJobStatus snapshot = StateOf(self).Snapshot();
			Marshal.WriteInt32(status, 0, unchecked((int)snapshot.JobId));
			Marshal.WriteInt32(status, 4, snapshot.CurrentDocument);
			Marshal.WriteInt32(status, 8, snapshot.CurrentPage);
			Marshal.WriteInt32(status, 12, snapshot.CurrentPageTotal);
			Marshal.WriteInt32(status, 16, snapshot.Completion);
			Marshal.WriteInt32(status, 20, snapshot.JobStatus);
			return XpsPrintConstants.S_OK;
		}
		catch (Exception)
		{
			return XpsPrintConstants.E_FAIL;
		}
	}

	private static int Read(IntPtr self, IntPtr buffer, uint count, IntPtr readOut)
	{
		if (readOut != IntPtr.Zero)
		{
			Marshal.WriteInt32(readOut, 0);
		}
		return XpsPrintConstants.E_NOTIMPL;
	}

	private static int Write(IntPtr self, IntPtr buffer, uint count, IntPtr writtenOut)
	{
		uint written = 0u;
		int hr;
		try
		{
			hr = StateOf(self).Write(buffer, count, out written);
		}
		catch (Exception)
		{
			hr = XpsPrintConstants.STG_E_WRITEFAULT;
		}
		if (writtenOut != IntPtr.Zero)
		{
			Marshal.WriteInt32(writtenOut, unchecked((int)written));
		}
		return hr;
	}

	private static int Close(IntPtr self)
	{
		try
		{
			StateOf(self).CloseStream();
		}
		catch (Exception)
		{
		}
		return XpsPrintConstants.S_OK;
	}
}
