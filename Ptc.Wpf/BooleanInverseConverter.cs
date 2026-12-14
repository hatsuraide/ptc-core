using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class BooleanInverseConverter : IValueConverter
{
	public static BooleanInverseConverter Instance = new BooleanInverseConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is bool))
		{
			return false;
		}
		return !(bool)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value, targetType, parameter, culture);
	}
}
