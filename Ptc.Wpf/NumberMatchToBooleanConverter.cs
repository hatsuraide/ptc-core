using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class NumberMatchToBooleanConverter : IValueConverter
{
	public virtual object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || parameter == null)
		{
			return false;
		}
		double num = NumberOrStringToDouble(value, culture);
		double num2 = NumberOrStringToDouble(parameter, culture);
		return num == num2;
	}

	public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private static double NumberOrStringToDouble(object value, CultureInfo culture)
	{
		if (value is double || value is int || value is float)
		{
			return (double)value;
		}
		if (value is string)
		{
			return double.Parse((string)value, culture);
		}
		return double.NaN;
	}
}
