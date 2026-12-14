using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Ptc.Services;

namespace Ptc.Wpf;

public class AppVariantToVisibilityConverter : IValueConverter
{
	public static AppVariantToVisibilityConverter Instance = new AppVariantToVisibilityConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (ApplicationVariant.IsEngNbPlus == true || ApplicationVariant.IsEngNb == true) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
