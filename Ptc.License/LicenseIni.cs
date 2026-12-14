using System;
using System.Collections.Generic;
using System.IO;

namespace Ptc.License;

/// <summary>
/// Optional license.ini, which names the license type this build reports.
/// Simple "key = value" lines; only "type" is read, unknown keys are ignored.
/// </summary>
internal static class LicenseIni
{
	public const string FileName = "license.ini";

	/// <summary>
	/// License type from license.ini, or null when the file is missing, holds no
	/// type= line, or names a value that is not a LicenseType. The first
	/// directory that contains the file wins; a bad value there does not fall
	/// through to another copy.
	/// </summary>
	public static LicenseType? Read()
	{
		foreach (string dir in SearchDirectories())
		{
			string path = Path.Combine(dir, FileName);
			if (!File.Exists(path))
			{
				continue;
			}
			try
			{
				return Parse(File.ReadAllLines(path));
			}
			catch (IOException)
			{
				return null;
			}
			catch (UnauthorizedAccessException)
			{
				return null;
			}
		}
		return null;
	}

	internal static LicenseType? Parse(string[] lines)
	{
		foreach (string raw in lines)
		{
			string line = raw.Trim();
			if (line.Length == 0 || line[0] == '#' || line[0] == ';' || line[0] == '[')
			{
				continue;
			}
			int equals = line.IndexOf('=');
			if (equals <= 0)
			{
				continue;
			}
			string key = line.Substring(0, equals).Trim();
			if (!key.Equals("type", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string value = line.Substring(equals + 1);
			int comment = value.IndexOfAny(new char[2] { '#', ';' });
			if (comment >= 0)
			{
				value = value.Substring(0, comment);
			}
			value = value.Trim().Trim('"');
			if (Enum.TryParse<LicenseType>(value, ignoreCase: true, out LicenseType parsed) && Enum.IsDefined(typeof(LicenseType), parsed))
			{
				return parsed;
			}
			return null;
		}
		return null;
	}

	private static IEnumerable<string> SearchDirectories()
	{
		string[] candidates = new string[3];
		try
		{
			candidates[0] = AppContext.BaseDirectory;
		}
		catch (Exception)
		{
		}
		try
		{
			candidates[1] = Path.GetDirectoryName(typeof(LicenseIni).Assembly.Location);
		}
		catch (Exception)
		{
		}
		candidates[2] = Environment.CurrentDirectory;

		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string dir in candidates)
		{
			if (!string.IsNullOrEmpty(dir) && seen.Add(dir))
			{
				yield return dir;
			}
		}
	}
}
