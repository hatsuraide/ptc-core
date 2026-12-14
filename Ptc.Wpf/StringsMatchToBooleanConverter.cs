using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class StringsMatchToBooleanConverter : IMultiValueConverter
{
	public static StringsMatchToBooleanConverter Instance = new StringsMatchToBooleanConverter();

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values == null || values[0] == null || values.Length != 2)
		{
			return false;
		}
		return values[0].ToString() == values[1].ToString();
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
