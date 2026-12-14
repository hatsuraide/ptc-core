using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class EnumMatchToBooleanConverter : IValueConverter
{
	public virtual object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return false;
		}
		string? text = value.ToString();
		string value2 = parameter.ToString();
		return text.Equals(value2, StringComparison.InvariantCultureIgnoreCase);
	}

	public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return null;
		}
		bool flag = (bool)value;
		string value2 = parameter.ToString();
		if (flag)
		{
			return Enum.Parse(targetType, value2);
		}
		return null;
	}
}
