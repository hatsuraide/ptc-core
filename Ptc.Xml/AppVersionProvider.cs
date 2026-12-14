using System;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace Ptc.Xml;

public static class AppVersionProvider
{
	private static AppVersionData _versionData;

	private static readonly object Lock = new object();

	private const string ResourceName = "Ptc.Core.AppVersion.json";

	public static AppVersionData VersionData
	{
		get
		{
			if (_versionData != null)
			{
				return _versionData;
			}
			lock (Lock)
			{
				if (_versionData == null)
				{
					_versionData = LoadVersionData();
				}
			}
			return _versionData;
		}
	}

	public static Version CurrentAppVersion => new Version(VersionData.CurrentAppVersion);

	public static Version CurrentFormatVersion => new Version(VersionData.CurrentFormatVersion);

	public static Version CurrentEngNbVersion => new Version(VersionData.CurrentEngNbVersion);

	private static AppVersionData LoadVersionData()
	{
		try
		{
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Ptc.Core.AppVersion.json");
			if (stream == null)
			{
				throw new InvalidOperationException("Could not find embedded resource: Ptc.Core.AppVersion.json");
			}
			using StreamReader streamReader = new StreamReader(stream);
			return JsonSerializer.Deserialize<AppVersionData>(streamReader.ReadToEnd(), new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			}) ?? throw new InvalidOperationException();
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("Failed to load application version data from embedded JSON: " + ex.Message, ex);
		}
	}
}
