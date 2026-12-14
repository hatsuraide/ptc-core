using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Reflection;

namespace Ptc;

public abstract class ApplicationSettingsSafe : ApplicationSettingsBase
{
	private static Dictionary<string, object> FallbackValues { get; } = new Dictionary<string, object>();

	public override object this[string propertyName]
	{
		get
		{
			if (FallbackValues.TryGetValue(propertyName, out var value))
			{
				return value;
			}
			try
			{
				return base[propertyName];
			}
			catch (ConfigurationErrorsException)
			{
				PropertyInfo property = GetType().GetProperty(propertyName);
				if (property != null)
				{
					string text = (property.GetCustomAttribute(typeof(DefaultSettingValueAttribute)) as DefaultSettingValueAttribute)?.Value;
					if (text != null)
					{
						TypeConverter converter = TypeDescriptor.GetConverter(property.PropertyType);
						if (converter.CanConvertFrom(text.GetType()))
						{
							value = (FallbackValues[propertyName] = converter.ConvertFrom(text));
						}
					}
				}
				return value;
			}
		}
		set
		{
			try
			{
				base[propertyName] = value;
				FallbackValues.Remove(propertyName);
			}
			catch (ConfigurationErrorsException)
			{
				FallbackValues[propertyName] = value;
			}
		}
	}

	public override void Save()
	{
		try
		{
			base.Save();
			DebugTools.DevAssert(FallbackValues.IsNullOrEmpty(), null);
		}
		catch (ConfigurationErrorsException)
		{
		}
	}

	public override void Upgrade()
	{
		try
		{
			base.Upgrade();
			FallbackValues.Clear();
		}
		catch (ConfigurationErrorsException ex)
		{
			DebugTools.FailAssertion(ex);
		}
	}

	public new void Reset()
	{
		try
		{
			base.Reset();
			FallbackValues.Clear();
		}
		catch (ConfigurationErrorsException ex)
		{
			DebugTools.FailAssertion(ex);
		}
	}

	public new void Reload()
	{
		try
		{
			base.Reload();
			FallbackValues.Clear();
		}
		catch (ConfigurationErrorsException ex)
		{
			DebugTools.FailAssertion(ex);
		}
	}
}
