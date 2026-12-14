using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class BooleanToHiddenVisibilityConverter : IValueConverter
{
	public static BooleanToHiddenVisibilityConverter Instance = new BooleanToHiddenVisibilityConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (value as bool? != true) ? Visibility.Hidden : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Visibility.Visible == value as Visibility?;
	}
}
