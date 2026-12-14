using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class ScaleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!IsNumeric(value, out var number) || !IsNumeric(parameter, out var number2))
		{
			return 0;
		}
		return number * number2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	public bool IsNumeric(object expression, out double number)
	{
		number = 0.0;
		if (expression == null)
		{
			return false;
		}
		return double.TryParse(System.Convert.ToString(expression, CultureInfo.InvariantCulture), NumberStyles.Any, NumberFormatInfo.InvariantInfo, out number);
	}
}
