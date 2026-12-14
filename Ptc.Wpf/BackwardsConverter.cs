using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class BackwardsConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is IValueConverter valueConverter))
		{
			return null;
		}
		return valueConverter.ConvertBack(value, targetType, null, culture);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is IValueConverter valueConverter))
		{
			return null;
		}
		return valueConverter.Convert(value, targetType, null, culture);
	}
}
