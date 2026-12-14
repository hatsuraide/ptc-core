using System;
using System.IO;
using System.Text;

namespace Ptc.Core;

/// <summary>
/// Optional one-line-per-event log, enabled with [debug] log = &lt;path&gt; in the ini.
/// Everything is best-effort: a broken log path must never disturb the app.
/// </summary>
internal static class CoreLogger
{
	private static readonly object Sync = new object();

	public static string Path
	{
		get
		{
			try
			{
				return CoreIni.Get("debug", "log");
			}
			catch (Exception)
			{
				return null;
			}
		}
	}

	public static void Write(string category, string message)
	{
		try
		{
			string path = Path;
			if (string.IsNullOrEmpty(path))
			{
				return;
			}
			string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + category + "] " + message + Environment.NewLine;
			lock (Sync)
			{
				File.AppendAllText(path, line, Encoding.UTF8);
			}
		}
		catch (Exception)
		{
		}
	}
}
