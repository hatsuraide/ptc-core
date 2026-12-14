using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class WidthToMarginConverter : IValueConverter
{
	public double Multiplier { get; set; }

	public double Addition { get; set; }

	public WidthToMarginConverter()
	{
		Multiplier = 1.0;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return new Thickness((double)value * Multiplier + Addition);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
