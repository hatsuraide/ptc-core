using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using Ptc.IO;
using Ptc.License;

namespace Ptc.Properties;

public static class SettingsHelper
{
	public static readonly string LicenseSettingsNamespace = typeof(Settings).FullName;

	public const string LicenseType = "LicenseType";

	public const string LicensePathForm = "LicensePathForm";

	public const string LicensePath = "LicensePath";

	private static string MathcadPrimeConfigFilePath => Path.Combine(FileUtils.GetAssemblyFolder(Assembly.GetExecutingAssembly()), "MathcadPrime.dll.config");

	public static bool GetMathcadPrimeLicenseUriTypeAndPath(out LicenseUriType licenseUriType, out string licensePath)
	{
		IDictionary<string, string> mathcadPrimeLicenseConfigValues = GetMathcadPrimeLicenseConfigValues("LicensePath", "LicensePathForm");
		if (DebugTools.AssertNotNull(mathcadPrimeLicenseConfigValues, null).Failed)
		{
			licenseUriType = LicenseUriType.None;
			licensePath = null;
			return false;
		}
		licensePath = mathcadPrimeLicenseConfigValues["LicensePath"];
		if (Enum.TryParse<LicenseUriType>(mathcadPrimeLicenseConfigValues["LicensePathForm"], out licenseUriType))
		{
			if (licenseUriType != LicenseUriType.None && licenseUriType != LicenseUriType.Unset)
			{
				return licensePath.IsNotEmpty();
			}
			return true;
		}
		return false;
	}

	private static IDictionary<string, string> GetMathcadPrimeLicenseConfigValues(params string[] keys)
	{
		try
		{
			ConfigurationSectionGroup sectionGroup = ConfigurationManager.OpenMappedExeConfiguration(new ExeConfigurationFileMap
			{
				ExeConfigFilename = (GetAllUsersMathcadPrimeConfigFile(copyIfNeeded: false) ?? MathcadPrimeConfigFilePath)
			}, ConfigurationUserLevel.None).GetSectionGroup("userSettings");
			ClientSettingsSection ptcProperties = (ClientSettingsSection)sectionGroup.Sections[LicenseSettingsNamespace];
			return keys.ToDictionary((string key) => key, (string key) => ptcProperties.Settings.Get(key).Value.ValueXml.InnerText);
		}
		catch
		{
			return null;
		}
	}

	public static string GetPerUserMathcadPrimeConfigFile(bool copyIfNeeded)
	{
		string text = Path.Combine(UserSettingsProvider.LocalConfigFolderName, UserSettingsProvider.ConfigFilenameFromApplicationConfigPath(MathcadPrimeConfigFilePath));
		if (!File.Exists(text))
		{
			if (copyIfNeeded)
			{
				File.Copy(MathcadPrimeConfigFilePath, text);
			}
			else
			{
				text = null;
			}
		}
		return text;
	}

	public static string GetAllUsersMathcadPrimeConfigFile(bool copyIfNeeded)
	{
		string text = Path.Combine(UserSettingsProvider.CommonConfigFolderName, UserSettingsProvider.ConfigFilenameFromApplicationConfigPath(MathcadPrimeConfigFilePath));
		if (!File.Exists(text))
		{
			if (copyIfNeeded)
			{
				File.Copy(MathcadPrimeConfigFilePath, text);
			}
			else
			{
				text = null;
			}
		}
		return text;
	}
}
