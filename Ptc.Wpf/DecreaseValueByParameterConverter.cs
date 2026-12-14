using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class DecreaseValueByParameterConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (parameter != null && double.TryParse(parameter.ToString(), out var result))
		{
			return (double)value - result;
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (parameter != null && double.TryParse(parameter.ToString(), out var result))
		{
			return (double)value + result;
		}
		return value;
	}
}
