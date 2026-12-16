using System;
using System.Collections.Generic;
using System.Threading;

namespace Ptc.Wine;

/// <summary>
/// Optional PNG page capture for the next XPS -> PDF conversion (mathcad_print_preview).
/// The MCP tool calls <see cref="Begin"/> before triggering Mathcad's PDF export; the
/// print job claims the active capture on Close, writes one PNG per rendered page to
/// <c>&lt;base&gt;-&lt;n&gt;.png</c> and marks it completed.  The tool then waits with
/// <see cref="WaitForCompletion"/> and collects the result with <see cref="End"/>.
/// Without an active capture the conversion path is untouched.
/// </summary>
internal static class XpsPreviewCapture
{
	private static readonly object _sync = new object();

	private static Session _active;

	/// <summary>Capture result: PNG pages written, page count, first error and completion flag.</summary>
	internal sealed class Result
	{
		internal List<(string Path, int Width, int Height)> Images = new List<(string Path, int Width, int Height)>();

		internal int PageCount;

		internal string Error;

		internal bool Completed;

		internal bool Claimed;

		internal int Dpi;

		internal Result Clone()
		{
			return new Result
			{
				Images = new List<(string Path, int Width, int Height)>(Images),
				PageCount = PageCount,
				Error = Error,
				Completed = Completed,
				Claimed = Claimed,
				Dpi = Dpi
			};
		}
	}

	/// <summary>One capture request; all state changes go through the shared lock.</summary>
	internal sealed class Session
	{
		internal readonly string PngBasePath;

		internal readonly Result Data = new Result();

		internal Session(string pngBasePath)
		{
			PngBasePath = pngBasePath;
		}

		internal string PagePath(int pageNumber)
		{
			return PngBasePath + "-" + pageNumber + ".png";
		}

		internal void SetPageCount(int pageCount, int dpi)
		{
			lock (_sync)
			{
				Data.PageCount = pageCount;
				Data.Dpi = dpi;
			}
		}

		internal void AddImage(string path, int width, int height)
		{
			lock (_sync)
			{
				Data.Images.Add((path, width, height));
			}
		}

		internal void RecordError(string error)
		{
			lock (_sync)
			{
				if (string.IsNullOrEmpty(Data.Error))
				{
					Data.Error = error;
				}
			}
		}

		/// <summary>Marks the capture finished (success or failure) and wakes waiters.</summary>
		internal void Complete(string error)
		{
			lock (_sync)
			{
				if (!string.IsNullOrEmpty(error) && string.IsNullOrEmpty(Data.Error))
				{
					Data.Error = error;
				}
				Data.Completed = true;
				Monitor.PulseAll(_sync);
			}
		}
	}

	/// <summary>Starts a capture for the next conversion; replaces (and abandons) any previous one.</summary>
	internal static void Begin(string pngBasePath)
	{
		if (string.IsNullOrEmpty(pngBasePath))
		{
			throw new ArgumentException("pngBasePath is required", nameof(pngBasePath));
		}
		lock (_sync)
		{
			_active = new Session(pngBasePath);
			Monitor.PulseAll(_sync);
		}
	}

	/// <summary>Snapshot of the active capture result, or null when none is active.</summary>
	internal static Result Current
	{
		get
		{
			lock (_sync)
			{
				return _active?.Data.Clone();
			}
		}
	}

	/// <summary>
	/// Called by a print job when it starts converting: returns the active capture if no other
	/// job has claimed it yet, else null (no PNG capture for this job).
	/// </summary>
	internal static Session Claim()
	{
		lock (_sync)
		{
			if (_active == null || _active.Data.Claimed)
			{
				return null;
			}
			_active.Data.Claimed = true;
			return _active;
		}
	}

	/// <summary>Waits up to <paramref name="ms"/> for the active capture to complete; true when completed.</summary>
	internal static bool WaitForCompletion(int ms)
	{
		int deadline = Environment.TickCount + Math.Max(0, ms);
		lock (_sync)
		{
			while (_active != null && !_active.Data.Completed)
			{
				int remaining = deadline - Environment.TickCount;
				if (remaining <= 0)
				{
					return false;
				}
				Monitor.Wait(_sync, remaining);
			}
			return _active == null || _active.Data.Completed;
		}
	}

	/// <summary>Ends the active capture and returns its result (null when none was active).</summary>
	internal static Result End()
	{
		lock (_sync)
		{
			Session session = _active;
			_active = null;
			Monitor.PulseAll(_sync);
			return session?.Data.Clone();
		}
	}
}
