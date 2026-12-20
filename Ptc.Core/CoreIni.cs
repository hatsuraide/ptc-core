using System;
using System.Collections.Generic;
using System.IO;
using Ptc.License;

namespace Ptc.Core;

/// <summary>
/// Multi-purpose settings for this build, read from a single ini file.
///
/// Lookup order (first file that exists wins):
///   1. the path in the PTC_CORE_CONFIG environment variable
///   2. Ptc.Core.ini next to MathcadPrime.exe, then next to Ptc.Core.dll,
///      then in the current directory
///
/// Sections:
///   [license]  type = Commercial        any LicenseType name
///              issue_days_ago = 7       IssueDate = today - this
///              valid_days = 365         ExpirationDate = today + this
///   [discord]  enabled = true
///              application_id = 1582098569463201885
///              details = ...
///              state = file | off | <literal text>
///              large_image = ...        optional, must exist in the app's assets
///              large_text = ...
///              socket = /run/user/1000/discord-ipc-0   optional override
///   [wine]     pdf_patch = true      in-DLL XpsPrint/winspool patches (Wine only)
///              pdf_dpi = 150         render DPI for the in-DLL XPS -> PDF path
///              titlebar = true       server-side window frame for the main window (Wine only)
///   [mcp]      enabled = false       embedded HTTP MCP endpoint (127.0.0.1 only)
///              port = 8765           loopback port for POST /mcp
///   [autosave] enabled = true        periodic snapshots of every open worksheet + crash recovery
///              dir = Z:\tmp\mathcad-autosave   snapshot folder ("/x/y" is mapped to Z:\x\y)
///              interval_seconds = 60 seconds between snapshots (5..3600)
///   [debug]    log = /path/to/file    one line per event, all subsystems
/// </summary>
internal static class CoreIni
{
	public const string FileName = "Ptc.Core.ini";

	public const string EnvVar = "PTC_CORE_CONFIG";

	private static readonly object Sync = new object();

	private static Dictionary<string, Dictionary<string, string>> _data;

	private static string _path;

	private static DateTime _writeUtc;

	private static bool _loaded;

	/// <summary>File that supplied the current values, or null when none was found.</summary>
	public static string SourceFile
	{
		get
		{
			EnsureLoaded();
			return _path;
		}
	}

	public static string Get(string section, string key)
	{
		EnsureLoaded();
		Dictionary<string, Dictionary<string, string>> data = _data;
		if (data == null)
		{
			return null;
		}
		if (data.TryGetValue(section.ToLowerInvariant(), out Dictionary<string, string> values) && values.TryGetValue(key.ToLowerInvariant(), out string value))
		{
			return value;
		}
		// Bare keys (no section header) keep working, e.g. the old "type = Commercial".
		if (data.TryGetValue("", out Dictionary<string, string> bare) && bare.TryGetValue(key.ToLowerInvariant(), out value))
		{
			return value;
		}
		return null;
	}

	public static bool GetBool(string section, string key, bool fallback)
	{
		string value = Get(section, key);
		if (string.IsNullOrEmpty(value))
		{
			return fallback;
		}
		return value.Trim().ToLowerInvariant() switch
		{
			"1" or "true" or "yes" or "on" => true,
			"0" or "false" or "no" or "off" => false,
			_ => fallback,
		};
	}

	public static int GetInt(string section, string key, int fallback)
	{
		string value = Get(section, key);
		if (int.TryParse(value, out int parsed))
		{
			return parsed;
		}
		return fallback;
	}

	public static LicenseType? GetLicenseType()
	{
		string value = Get("license", "type");
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		if (Enum.TryParse<LicenseType>(value, ignoreCase: true, out LicenseType parsed) && Enum.IsDefined(typeof(LicenseType), parsed))
		{
			return parsed;
		}
		return null;
	}

	private static void EnsureLoaded()
	{
		string path = FindFile();
		DateTime writeUtc = default;
		if (path != null)
		{
			try
			{
				writeUtc = File.GetLastWriteTimeUtc(path);
			}
			catch (Exception)
			{
			}
		}

		lock (Sync)
		{
			if (_loaded && path == _path && writeUtc == _writeUtc)
			{
				return;
			}

			_loaded = true;
			_path = path;
			_writeUtc = writeUtc;
			_data = path == null ? null : Parse(path);
		}
	}

	private static string FindFile()
	{
		string explicitPath = null;
		try
		{
			explicitPath = Environment.GetEnvironmentVariable(EnvVar);
		}
		catch (Exception)
		{
		}
		if (!string.IsNullOrEmpty(explicitPath) && File.Exists(explicitPath))
		{
			return explicitPath;
		}

		string[] directories = new string[3]
		{
			AppContext.BaseDirectory,
			SafeAssemblyDirectory(),
			Environment.CurrentDirectory
		};

		foreach (string directory in directories)
		{
			if (string.IsNullOrEmpty(directory))
			{
				continue;
			}
			try
			{
				string candidate = Path.Combine(directory, FileName);
				if (File.Exists(candidate))
				{
					return candidate;
				}
			}
			catch (Exception)
			{
			}
		}
		return null;
	}

	private static string SafeAssemblyDirectory()
	{
		try
		{
			return Path.GetDirectoryName(typeof(CoreIni).Assembly.Location);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static Dictionary<string, Dictionary<string, string>> Parse(string path)
	{
		var data = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
		string section = "";
		string[] lines;
		try
		{
			lines = File.ReadAllLines(path);
		}
		catch (Exception)
		{
			return data;
		}

		foreach (string raw in lines)
		{
			string line = raw.Trim();
			if (line.Length == 0 || line[0] == '#' || line[0] == ';')
			{
				continue;
			}
			if (line[0] == '[')
			{
				int close = line.IndexOf(']');
				section = close > 1 ? line.Substring(1, close - 1).Trim().ToLowerInvariant() : "";
				continue;
			}
			int equals = line.IndexOf('=');
			if (equals <= 0)
			{
				continue;
			}
			string key = line.Substring(0, equals).Trim().ToLowerInvariant();
			string value = line.Substring(equals + 1);
			int comment = value.IndexOfAny(new char[2] { '#', ';' });
			if (comment >= 0)
			{
				value = value.Substring(0, comment);
			}
			value = value.Trim().Trim('"');

			if (!data.TryGetValue(section, out Dictionary<string, string> values))
			{
				values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				data[section] = values;
			}
			values[key] = value;
		}

		return data;
	}
}
