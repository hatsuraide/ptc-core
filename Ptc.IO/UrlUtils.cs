using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace Ptc.IO;

public static class UrlUtils
{
	private static class RegConstants
	{
		public const string OpenCommand = "\\shell\\open\\command";

		public const string DefaultBrowser = "Software\\Microsoft\\Windows\\Shell\\Associations\\UrlAssociations\\http\\UserChoice";

		public const string HttpRegKey = "Software\\Classes\\http";

		public const string ProgId = "ProgId";
	}

	private static class UriProtocols
	{
		private static readonly HashSet<string> Protocols = new HashSet<string>
		{
			"about", "blob", "callto", "ed2k", "file", "ftp", "git", "http", "https", "mailto",
			"ms-help", "news", "nntp", "res", "sftp", "sip", "sips", "skype", "snmp", "spotify",
			"ssh", "svn", "tag", "tel", "telnet", "tftp", "urn"
		};

		public static bool Contains(string element)
		{
			return Protocols.Contains(element);
		}
	}

	private struct UriProtocolCreationData(string schemeWithDelimiter, Regex matchPattern)
	{
		public Regex MatchPattern { get; } = matchPattern;

		public string SchemeWithDelimiter { get; } = schemeWithDelimiter;
	}

	private static readonly string mathcad15Extenstion = ".xmcd";

	private const string TemplatePrimeExtenstion = ".mctx";

	private const string InternalLinkPrefix = "#";

	private const string PrimeExtenstion = ".mcdx";

	private static readonly List<UriProtocolCreationData> _schemeDetectionList = new List<UriProtocolCreationData>
	{
		new UriProtocolCreationData(Uri.UriSchemeMailto + ":", new Regex("^(\\S+)@(\\S+)\\.(\\S+)", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(10.0))),
		new UriProtocolCreationData(Uri.UriSchemeHttp + Uri.SchemeDelimiter, new Regex("^www\\.(\\S+)", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(10.0)))
	};

	public static string GetStringAddressFromUri(this Uri uri)
	{
		if (uri == null)
		{
			return null;
		}
		try
		{
			return uri.OriginalString;
		}
		catch (InvalidOperationException)
		{
			return uri.ToString();
		}
	}

	private static int FindTagIndex(string url)
	{
		Match match = Regex.Match(url, "\\.[a-zA-Z]+#");
		if (match.Success)
		{
			return match.Index + match.Length - 1;
		}
		return -1;
	}

	public static bool HasTag(string url, out string filePathWithoutTag, out string tagName)
	{
		filePathWithoutTag = (tagName = string.Empty);
		if (url.IsNullOrEmpty())
		{
			return false;
		}
		int num = FindTagIndex(url);
		if (num != -1)
		{
			tagName = url.Substring(num);
		}
		if (tagName.IsNullOrEmpty())
		{
			return false;
		}
		filePathWithoutTag = url.Substring(0, num);
		tagName = tagName.Substring("#".Length);
		if (!filePathWithoutTag.Contains(".mcdx") && !filePathWithoutTag.Contains(".mctx"))
		{
			tagName = string.Empty;
			return false;
		}
		return true;
	}

	public static bool TryOpenUrl(string url, bool useBrowser, bool assert = true)
	{
		Exception ex = null;
		bool flag = false;
		try
		{
			if (!useBrowser)
			{
				string fileName = makeValidExtension(url);
				Process.Start(new ProcessStartInfo
				{
					FileName = fileName,
					UseShellExecute = true
				});
				return true;
			}
			string standardBrowserPath = GetStandardBrowserPath();
			if (standardBrowserPath != null)
			{
				Process.Start(standardBrowserPath, url);
				return true;
			}
		}
		catch (FileNotFoundException ex2)
		{
			flag = assert;
			ex = ex2;
		}
		catch (Win32Exception ex3)
		{
			flag = assert;
			ex = ex3;
		}
		catch (ObjectDisposedException ex4)
		{
			flag = true;
			ex = ex4;
		}
		catch (InvalidOperationException ex5)
		{
			flag = true;
			ex = ex5;
		}
		catch (Exception ex6)
		{
			flag = true;
			ex = ex6;
		}
		if ((ex != null) & flag)
		{
			DebugTools.FailAssertion(ex);
		}
		return false;
	}

	private static string makeValidExtension(string url)
	{
		string extension = Path.GetExtension(url);
		if (extension != null && extension.Contains(mathcad15Extenstion))
		{
			int num = url.IndexOf(mathcad15Extenstion);
			url = url.Substring(0, num + mathcad15Extenstion.Length);
		}
		return url;
	}

	public static bool TryCreateAbsoluteUri(string basePath, string path, out Uri absoluteUri)
	{
		absoluteUri = null;
		path = path.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		if (Uri.TryCreate(path, UriKind.RelativeOrAbsolute, out Uri result))
		{
			return TryCreateAbsoluteUri(basePath, result, out absoluteUri);
		}
		return false;
	}

	public static bool TryCreateAbsoluteUri(string basePath, Uri relativeUri, out Uri absoluteUri)
	{
		absoluteUri = null;
		if (relativeUri.IsAbsoluteUri)
		{
			absoluteUri = relativeUri;
			return true;
		}
		if (basePath == null)
		{
			return false;
		}
		if (!basePath.EndsWith(Path.AltDirectorySeparatorChar.ToString()))
		{
			basePath += Path.AltDirectorySeparatorChar;
		}
		if (Uri.TryCreate(basePath, UriKind.Absolute, out Uri result))
		{
			return Uri.TryCreate(result, relativeUri, out absoluteUri);
		}
		return false;
	}

	private static string GetStandardBrowserPath()
	{
		string text = null;
		try
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\Shell\\Associations\\UrlAssociations\\http\\UserChoice", writable: false))
			{
				if (registryKey != null)
				{
					object value = registryKey.GetValue("ProgId");
					if (value != null)
					{
						text = RetriveBrowserPath(Registry.ClassesRoot, value?.ToString() + "\\shell\\open\\command");
					}
				}
			}
			if (text == null)
			{
				text = RetriveBrowserPath(Registry.CurrentUser, "Software\\Classes\\http\\shell\\open\\command") ?? RetriveBrowserPath(Registry.LocalMachine, "Software\\Classes\\http\\shell\\open\\command");
			}
		}
		catch (Exception)
		{
			DebugTools.DevAssert(false, "Failed to retrieve path to default browser from registry");
		}
		return text;
	}

	private static string RetriveBrowserPath(RegistryKey root, string regKeyPath)
	{
		if (!regKeyPath.IsNullOrEmpty())
		{
			using RegistryKey registryKey = root.OpenSubKey(regKeyPath, writable: false);
			if (registryKey != null)
			{
				string text = registryKey.GetValue(null).ToString();
				if (!text.IsNullOrEmpty() && TryParseBrowserPath(text, out var path))
				{
					return path;
				}
			}
		}
		return null;
	}

	internal static bool TryParseBrowserPath(string commandLine, out string path)
	{
		path = string.Empty;
		string[] array = commandLine.Split('"');
		string text = array[0].Trim();
		if (!text.IsNullOrEmpty())
		{
			path = text.Split()[0];
		}
		else if (array.Length > 2)
		{
			path = array[1];
		}
		return !path.IsNullOrEmpty();
	}

	public static bool TryCreateKnownUri(string text, out Uri newUri)
	{
		newUri = null;
		if (text.IsNullOrEmpty())
		{
			return false;
		}
		if (!Uri.TryCreate(text, UriKind.Absolute, out newUri))
		{
			newUri = _schemeDetectionList.Select((UriProtocolCreationData data) => CreateUriForScheme(text, data)).FirstOrDefault((Uri uri) => uri != null);
		}
		if (newUri != null && ((newUri.PathAndQuery.IsNullOrEmpty() && newUri.Authority.IsNullOrEmpty()) || !UriProtocols.Contains(newUri.Scheme)))
		{
			newUri = null;
		}
		return newUri != null;
	}

	private static Uri CreateUriForScheme(string text, UriProtocolCreationData uriCreationData)
	{
		try
		{
			Uri result;
			return (uriCreationData.MatchPattern.IsMatch(text) && Uri.TryCreate(uriCreationData.SchemeWithDelimiter + text, UriKind.Absolute, out result)) ? result : null;
		}
		catch (Exception ex)
		{
			DebugTools.FailAssertion(ex);
			return null;
		}
	}
}
