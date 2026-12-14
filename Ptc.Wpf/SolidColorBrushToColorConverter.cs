using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Ptc.Wpf;

public class SolidColorBrushToColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return null;
		}
		return ((SolidColorBrush)value).Color;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return null;
		}
		return new SolidColorBrush((Color)value);
	}
}
