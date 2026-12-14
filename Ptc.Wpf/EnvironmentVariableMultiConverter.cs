using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class EnvironmentVariableMultiConverter : IMultiValueConverter
{
	public static EnvironmentVariableMultiConverter Instance = new EnvironmentVariableMultiConverter();

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values == null || values.Length == 0)
		{
			return Visibility.Collapsed;
		}
		return (!values.Any((object value) => DevelopmentEnvironmentState.RtNameToWrapperFuncMap[(string)value]())) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
