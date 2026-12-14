using System;
using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class EnumToLocalizedStringConverter : IValueConverter
{
	public static readonly EnumToLocalizedStringConverter Instance = new EnumToLocalizedStringConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (parameter is IDictionary dictionary && value != null && dictionary.Contains(value))
		{
			return dictionary[value] ?? value.ToString();
		}
		return value?.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
