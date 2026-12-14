using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class DoubleNegateConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return 0.0 - (double)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return 0.0 - (double)value;
	}
}
