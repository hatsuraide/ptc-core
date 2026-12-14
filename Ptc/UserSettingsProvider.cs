using System;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;
using Ptc.IO;
using Ptc.Services;

namespace Ptc;

public class UserSettingsProvider : SettingsProvider, IApplicationSettingsProvider
{
	public enum GetSectionStatusEnum
	{
		NoSection,
		OriginalSection,
		ModifiedSection
	}

	internal const string ApplicationSettingsGroupName = "applicationSettings";

	internal const string UserSettingsGroupName = "userSettings";

	private const string CompanyName = "PTC";

	private const string UserConfigFileName = "user.config";

	private const string FolderNamePattern = "MathcadPrime_Url_[a-zA-Z0-9]{32}";

	private const string SettingsGroupName = "userSettings";

	private static bool _useAssemblyVersionInConfigPath;

	public static string ConfigFolderName { get; set; }

	public static bool IsConfigCopiedForMOR { get; set; }

	public static string LocalConfigFolderName => FileUtils.GetLocalConfigFolderPath(UseAssemblyVersionInConfigPath);

	public static string CommonConfigFolderName => FileUtils.GetCommonConfigFolderPath(UseAssemblyVersionInConfigPath);

	public override string ApplicationName { get; set; }

	public static bool UseAssemblyVersionInConfigPath
	{
		get
		{
			return _useAssemblyVersionInConfigPath;
		}
		set
		{
			if (_useAssemblyVersionInConfigPath != value)
			{
				_useAssemblyVersionInConfigPath = value;
				ConfigFolderName = null;
			}
		}
	}

	public override void Initialize(string name, NameValueCollection values)
	{
		if (string.IsNullOrEmpty(name))
		{
			name = GetType().Name;
		}
		base.Initialize(name, values);
	}

	public override void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection propvals)
	{
		GetSectionStatusEnum section = GetSection(context, out var section2, out var origConfig, out var modifiedConfig);
		if (section == GetSectionStatusEnum.NoSection)
		{
			DebugTools.FailAssertion(null, Array.Empty<object>());
			return;
		}
		foreach (SettingsPropertyValue propval in propvals)
		{
			if (!propval.IsDirty || propval.SerializedValue == null)
			{
				continue;
			}
			if (!IsUserScoped(propval.Property))
			{
				DebugTools.FailAssertion(null, Array.Empty<object>());
				continue;
			}
			foreach (SettingElement setting in section2.Settings)
			{
				if (setting.Name != propval.Name)
				{
					continue;
				}
				object propertyValue = propval.PropertyValue;
				XmlNode valueXml = setting.Value.ValueXml;
				switch (setting.SerializeAs)
				{
				case SettingsSerializeAs.String:
					valueXml.InnerText = propertyValue.ToString();
					break;
				case SettingsSerializeAs.Xml:
				{
					using (StringWriter stringWriter = new StringWriter())
					{
						new XmlSerializer(propertyValue.GetType()).Serialize(stringWriter, propertyValue);
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.LoadXml(stringWriter.GetStringBuilder().ToString());
						if (DebugTools.AssertNotNull(valueXml.OwnerDocument, null).Passed && DebugTools.AssertNotNull(xmlDocument.DocumentElement, null).Passed)
						{
							XmlNode xmlNode = valueXml.OwnerDocument.ImportNode(xmlDocument.DocumentElement, deep: true);
							XmlNode xmlNode2 = valueXml.SelectSingleNode(xmlNode.Name);
							if (DebugTools.AssertNotNull(xmlNode2, null).Passed)
							{
								valueXml.ReplaceChild(xmlNode, xmlNode2);
							}
						}
					}
					break;
				}
				default:
					DebugTools.FailAssertion(setting.SerializeAs.ToString());
					break;
				}
				setting.Value.ValueXml = null;
				setting.Value.ValueXml = valueXml;
			}
		}
		try
		{
			if (section == GetSectionStatusEnum.ModifiedSection)
			{
				modifiedConfig.Save();
			}
			else if (modifiedConfig != null)
			{
				origConfig.SaveAs(modifiedConfig.FilePath);
			}
		}
		catch (Exception ex)
		{
			if (!(ex is UnauthorizedAccessException))
			{
				DebugTools.FailAssertion(null, Array.Empty<object>());
			}
		}
	}

	public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection props)
	{
		SettingsPropertyValueCollection settingsPropertyValueCollection = new SettingsPropertyValueCollection();
		if (GetSection(context, out var section, out var _, out var _) == GetSectionStatusEnum.NoSection)
		{
			DebugTools.FailAssertion(null, Array.Empty<object>());
			return settingsPropertyValueCollection;
		}
		foreach (SettingsProperty prop in props)
		{
			if (!IsUserScoped(prop))
			{
				DebugTools.FailAssertion(null, Array.Empty<object>());
				continue;
			}
			SettingsPropertyValue settingsPropertyValue = new SettingsPropertyValue(prop);
			foreach (SettingElement setting in section.Settings)
			{
				if (!(setting.Name != prop.Name))
				{
					XmlNode valueXml = setting.Value.ValueXml;
					object serializedValue = null;
					switch (setting.SerializeAs)
					{
					case SettingsSerializeAs.String:
						serializedValue = valueXml.InnerText;
						break;
					case SettingsSerializeAs.Xml:
						serializedValue = valueXml.InnerXml;
						break;
					default:
						DebugTools.FailAssertion(setting.SerializeAs.ToString());
						break;
					}
					settingsPropertyValue.SerializedValue = serializedValue;
					break;
				}
			}
			settingsPropertyValueCollection.Add(settingsPropertyValue);
		}
		return settingsPropertyValueCollection;
	}

	private bool IsApplicationScoped(SettingsProperty prop)
	{
		return HasSettingScope(prop, typeof(ApplicationScopedSettingAttribute));
	}

	private bool IsUserScoped(SettingsProperty prop)
	{
		return HasSettingScope(prop, typeof(UserScopedSettingAttribute));
	}

	private bool HasSettingScope(SettingsProperty prop, Type attributeType)
	{
		bool result = prop.Attributes[typeof(SettingsManageabilityAttribute)] != null;
		bool flag = prop.Attributes[typeof(ApplicationScopedSettingAttribute)] != null;
		bool flag2 = prop.Attributes[typeof(UserScopedSettingAttribute)] != null;
		if (flag2 & flag)
		{
			DebugTools.FailAssertion(null, Array.Empty<object>());
		}
		else if (!flag2 && !flag)
		{
			DebugTools.FailAssertion(null, Array.Empty<object>());
		}
		if (attributeType == typeof(ApplicationScopedSettingAttribute))
		{
			return flag;
		}
		if (attributeType == typeof(UserScopedSettingAttribute))
		{
			return flag2;
		}
		if (attributeType == typeof(SettingsManageabilityAttribute))
		{
			return result;
		}
		DebugTools.FailAssertion(null, Array.Empty<object>());
		return false;
	}

	public SettingsPropertyValue GetPreviousVersion(SettingsContext context, SettingsProperty property)
	{
		throw new NotImplementedException();
	}

	public void Reset(SettingsContext context)
	{
		Configuration origConfig = null;
		Configuration modifiedConfig = null;
		ClientSettingsSection section = null;
		if (GetSection(context, out section, out origConfig, out modifiedConfig) == GetSectionStatusEnum.ModifiedSection)
		{
			new FileInfo(modifiedConfig.FilePath).Delete();
		}
	}

	public void Upgrade(SettingsContext context, SettingsPropertyCollection properties)
	{
	}

	private static string GetSectionName(string sectionGroupName, SettingsContext context)
	{
		string text = (string)context["GroupName"];
		string text2 = (string)context["SettingsKey"];
		if (!string.IsNullOrEmpty(text2))
		{
			text = text + "." + text2;
		}
		return sectionGroupName + "/" + XmlConvert.EncodeLocalName(text);
	}

	internal static string ConfigFilenameFromApplicationConfigPath(string applicationConfigPath)
	{
		return Path.GetFileNameWithoutExtension(applicationConfigPath) + ".V7" + Path.GetExtension(applicationConfigPath);
	}

	protected GetSectionStatusEnum GetSection(SettingsContext context, out ClientSettingsSection section, out Configuration origConfig, out Configuration modifiedConfig)
	{
		GetSectionStatusEnum result = GetSectionStatusEnum.NoSection;
		section = null;
		origConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
		ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
		ConfigFolderName = ((ApplicationVariant.IsEngNbPlus == true) ? LocalConfigFolderName : CommonConfigFolderName);
		exeConfigurationFileMap.ExeConfigFilename = Path.Combine(ConfigFolderName, ConfigFilenameFromApplicationConfigPath(origConfig.FilePath));
		ObtainConfigFiles(exeConfigurationFileMap, out modifiedConfig);
		string sectionName = GetSectionName("userSettings", context);
		if (modifiedConfig != null)
		{
			section = modifiedConfig.GetSection(sectionName) as ClientSettingsSection;
			result = GetSectionStatusEnum.ModifiedSection;
		}
		if (section == null)
		{
			section = origConfig.GetSection(sectionName) as ClientSettingsSection;
			result = GetSectionStatusEnum.OriginalSection;
		}
		if (section == null)
		{
			result = GetSectionStatusEnum.NoSection;
		}
		return result;
	}

	private void ObtainConfigFiles(ExeConfigurationFileMap FileMap, out Configuration modifiedConfig)
	{
		try
		{
			modifiedConfig = ConfigurationManager.OpenMappedExeConfiguration(FileMap, ConfigurationUserLevel.None);
		}
		catch (Exception ex)
		{
			if (!(ex is ConfigurationErrorsException) || !((ex as ConfigurationErrorsException).InnerException is UnauthorizedAccessException))
			{
				DebugTools.FailAssertion(ex.Message);
			}
			modifiedConfig = null;
		}
	}

	public static void CopyPrevUserConfig(Version version)
	{
		try
		{
			string pattern = $"^{version.Major}\\.\\d+\\.\\d+\\.\\d+$";
			Regex versionFolderRegex = new Regex(pattern);
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PTC");
			Regex folderNameRegex = new Regex("MathcadPrime_Url_[a-zA-Z0-9]{32}");
			if (!Directory.Exists(path))
			{
				return;
			}
			DirectoryInfo directory = new FileInfo(ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal).FilePath).Directory;
			if (directory == null || directory.Exists)
			{
				return;
			}
			FileInfo fileInfo = (from file in (from subDir in (from dir in new DirectoryInfo(path).EnumerateDirectories()
						where folderNameRegex.IsMatch(dir.Name)
						select dir).SelectMany((DirectoryInfo dir) => dir.EnumerateDirectories())
					where versionFolderRegex.IsMatch(subDir.Name)
					select subDir).SelectMany((DirectoryInfo subDir) => subDir.EnumerateFiles("user.config"))
				orderby file.LastWriteTime descending
				select file).FirstOrDefault();
			if (fileInfo != null)
			{
				string destFileName = directory.FullName + "\\" + "user.config";
				if (!directory.Exists)
				{
					Directory.CreateDirectory(directory.FullName);
				}
				File.Copy(fileInfo.FullName, destFileName, overwrite: true);
				IsConfigCopiedForMOR = true;
			}
		}
		catch (Exception)
		{
			DebugTools.FailAssertion("An error occurred while trying to upgrade your user settings for the new version. The program will continue to run, however user preferences such as screen sizes, locations etc will need to be reset");
		}
	}
}
