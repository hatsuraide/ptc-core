using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class ProtectionDataType
{
	private byte[] passwordField;

	private bool showTimestampField;

	private DateTime timestampField;

	private bool timestampFieldSpecified;

	private ProtectionLevelType[] protectionLevelField;

	[XmlAttribute(DataType = "base64Binary")]
	public byte[] Password
	{
		get
		{
			return passwordField;
		}
		set
		{
			passwordField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(false)]
	public bool ShowTimestamp
	{
		get
		{
			return showTimestampField;
		}
		set
		{
			showTimestampField = value;
		}
	}

	[XmlAttribute]
	public DateTime Timestamp
	{
		get
		{
			return timestampField;
		}
		set
		{
			timestampField = value;
		}
	}

	[XmlIgnore]
	public bool TimestampSpecified
	{
		get
		{
			return timestampFieldSpecified;
		}
		set
		{
			timestampFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public ProtectionLevelType[] ProtectionLevel
	{
		get
		{
			return protectionLevelField;
		}
		set
		{
			protectionLevelField = value;
		}
	}

	[XmlIgnore]
	public DateTime? TimestampWrapper
	{
		get
		{
			if (!TimestampSpecified)
			{
				return null;
			}
			return Timestamp;
		}
		set
		{
			if (value.HasValue)
			{
				Timestamp = DateTime.SpecifyKind(value.Value, DateTimeKind.Unspecified);
				TimestampSpecified = true;
			}
			else
			{
				TimestampSpecified = false;
			}
		}
	}

	[XmlIgnore]
	public ProtectionLevel ProtectionLevelWrapper
	{
		get
		{
			EnumHelper.EnumHelperSettings settings = new EnumHelper.EnumHelperSettings
			{
				IgnoreCase = true,
				AssertOnParseFailure = true
			};
			EnumHelper.TryParse<ProtectionLevel>(string.Join(", ", ProtectionLevel), out var enumValue, settings);
			return enumValue;
		}
		set
		{
			EnumHelper.EnumHelperSettings enumSettings = new EnumHelper.EnumHelperSettings
			{
				IgnoreCase = true,
				AssertOnParseFailure = true
			};
			ProtectionLevel = EnumHelper.TryConvertFlagsToList<ProtectionLevel, ProtectionLevelType>(value, enumSettings) ?? new ProtectionLevelType[1];
		}
	}

	public ProtectionDataType()
	{
		showTimestampField = false;
	}
}
