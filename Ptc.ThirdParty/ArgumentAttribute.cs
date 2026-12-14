using System;

namespace Ptc.ThirdParty;

[AttributeUsage(AttributeTargets.Field)]
public class ArgumentAttribute : Attribute
{
	private string shortName;

	private string longName;

	private string helpText;

	private object defaultValue;

	private string validValues = "";

	private ArgumentType type;

	public ArgumentType Type => type;

	public bool DefaultShortName => shortName == null;

	public string ShortName
	{
		get
		{
			return shortName;
		}
		set
		{
			shortName = value;
		}
	}

	public bool DefaultLongName => longName == null;

	public string LongName
	{
		get
		{
			return longName;
		}
		set
		{
			longName = value;
		}
	}

	public object DefaultValue
	{
		get
		{
			return defaultValue;
		}
		set
		{
			defaultValue = value;
		}
	}

	public bool HasDefaultValue => defaultValue != null;

	public bool HasHelpText => helpText != null;

	public string HelpText
	{
		get
		{
			return helpText;
		}
		set
		{
			helpText = value;
		}
	}

	public string ValidValues
	{
		get
		{
			return validValues;
		}
		set
		{
			validValues = value;
		}
	}

	public ArgumentAttribute(ArgumentType type)
	{
		this.type = type;
	}
}
