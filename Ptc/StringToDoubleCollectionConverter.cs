using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace Ptc;

public class StringToDoubleCollectionConverter : IValueConverter
{
	public static StringToDoubleCollectionConverter Instance = new StringToDoubleCollectionConverter();

	private const char Separator = ',';

	public IEnumerable<double> Convert(string strValue)
	{
		return strValue?.Split(',').Select((string str) => (!double.TryParse(str, out var result)) ? double.NaN : result);
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value as string);
	}

	public string ConvertBack(IEnumerable<double> arrDoubles)
	{
		if (!DebugTools.AssertNotNull(arrDoubles, null).Failed)
		{
			return string.Join(','.ToString(), arrDoubles.Select((double dim) => dim.ToString(CultureInfo.InvariantCulture)));
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ConvertBack(value as IEnumerable<double>);
	}
}
