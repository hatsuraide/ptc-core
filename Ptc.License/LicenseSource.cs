using System.IO;
using System.Windows.Forms;
using Ptc.Properties;

namespace Ptc.License;

public class LicenseSource
{
	private string _filePath;

	private string _host;

	private uint? _port;

	private string _sourceList;

	public LicenseUriType Type { get; private set; }

	public string FilePath
	{
		get
		{
			return _filePath;
		}
		set
		{
			_filePath = value;
			Type = LicenseUriType.FilePath;
		}
	}

	public string Host
	{
		get
		{
			return _host;
		}
		set
		{
			_host = value;
			Type = LicenseUriType.ServerAndPort;
		}
	}

	public uint? Port
	{
		get
		{
			return _port;
		}
		set
		{
			_port = value;
			Type = LicenseUriType.ServerAndPort;
		}
	}

	public string SourceList
	{
		get
		{
			return _sourceList;
		}
		set
		{
			_sourceList = value;
			Type = LicenseUriType.SourceList;
		}
	}

	public void Clear()
	{
		Host = null;
		FilePath = null;
		SourceList = null;
		Port = null;
		Type = LicenseUriType.None;
	}

	public void Save(LicenseType licenseType)
	{
		if (Settings.Default.LicenseType != licenseType || Settings.Default.LicensePathForm != Type || !(Settings.Default.LicensePath == ToString()))
		{
			Save(licenseType, Type, ToString());
		}
	}

	public static void Save(LicenseType licenseType, LicenseUriType licensePathForm, string licensePath)
	{
		Settings.Default.LicenseType = licenseType;
		Settings.Default.LicensePathForm = licensePathForm;
		Settings.Default.LicensePath = licensePath;
		Settings.Default.Save();
	}

	public void Load()
	{
		Settings.Default.Reload();
		Clear();
		LicenseUriType licensePathForm = Settings.Default.LicensePathForm;
		string licensePath = Settings.Default.LicensePath;
		switch (licensePathForm)
		{
		case LicenseUriType.ServerAndPort:
		{
			bool hostAndPortFromLicensePathSetting = GetHostAndPortFromLicensePathSetting(licensePath, out var licenseHost, out var licensePort);
			if (hostAndPortFromLicensePathSetting)
			{
				Host = licenseHost;
				Port = licensePort;
			}
			DebugTools.DevAssert(hostAndPortFromLicensePathSetting, "Failed to parse license path settings {0}.", licensePath);
			break;
		}
		case LicenseUriType.FilePath:
			FilePath = ((!Path.IsPathRooted(licensePath)) ? Path.Combine(Application.StartupPath, licensePath) : licensePath);
			break;
		case LicenseUriType.SourceList:
			SourceList = licensePath;
			break;
		case LicenseUriType.Unset:
		case LicenseUriType.None:
			Type = licensePathForm;
			break;
		default:
			DebugTools.FailAssertion("Unknown license type: {0}", licensePathForm);
			break;
		}
	}

	public override string ToString()
	{
		string result = "";
		switch (Type)
		{
		case LicenseUriType.FilePath:
			result = FilePath;
			break;
		case LicenseUriType.ServerAndPort:
			result = $"{Port}@{Host}";
			break;
		case LicenseUriType.SourceList:
			result = _sourceList;
			break;
		}
		return result;
	}

	private static bool GetHostAndPortFromLicensePathSetting(string licensePathSetting, out string licenseHost, out uint licensePort)
	{
		bool result = false;
		licenseHost = string.Empty;
		licensePort = 0u;
		string[] array = licensePathSetting.Split('@');
		if (array.Length == 2)
		{
			if (uint.TryParse(array[0], out var result2))
			{
				result = true;
				licensePort = result2;
			}
			licenseHost = array[1];
		}
		return result;
	}
}
