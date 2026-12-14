using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Ptc.License;

namespace Ptc.Properties;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.14.0.0")]
internal sealed class Settings : ApplicationSettingsSafe
{
	private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

	public static Settings Default => defaultInstance;

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool CreateAssertionLogs
	{
		get
		{
			return (bool)this["CreateAssertionLogs"];
		}
		set
		{
			this["CreateAssertionLogs"] = value;
		}
	}

	[UserScopedSetting]
	[SettingsProvider(typeof(UserSettingsProvider))]
	[DebuggerNonUserCode]
	[DefaultSettingValue("NoLicense")]
	public LicenseType LicenseType
	{
		get
		{
			return (LicenseType)this["LicenseType"];
		}
		set
		{
			this["LicenseType"] = value;
		}
	}

	[UserScopedSetting]
	[SettingsProvider(typeof(UserSettingsProvider))]
	[DebuggerNonUserCode]
	[DefaultSettingValue("Unset")]
	public LicenseUriType LicensePathForm
	{
		get
		{
			return (LicenseUriType)this["LicensePathForm"];
		}
		set
		{
			this["LicensePathForm"] = value;
		}
	}

	[UserScopedSetting]
	[SettingsProvider(typeof(UserSettingsProvider))]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string LicensePath
	{
		get
		{
			return (string)this["LicensePath"];
		}
		set
		{
			this["LicensePath"] = value;
		}
	}
}
