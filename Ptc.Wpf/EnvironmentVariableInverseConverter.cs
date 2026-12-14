using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class EnvironmentVariableInverseConverter : IValueConverter
{
	public static EnvironmentVariableInverseConverter Instance = new EnvironmentVariableInverseConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (parameter == null)
		{
			return Visibility.Collapsed;
		}
		return DevelopmentEnvironmentState.RtNameToWrapperFuncMap[(string)parameter]() ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
