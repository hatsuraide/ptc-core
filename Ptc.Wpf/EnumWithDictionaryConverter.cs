using System;
using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class EnumWithDictionaryConverter : IValueConverter
{
	public virtual object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is IDictionary dictionary))
		{
			return value.ToString();
		}
		return dictionary[value];
	}

	public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
