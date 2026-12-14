using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class CachedDoubleStringConverter : IValueConverter
{
	private string strCache;

	private double doubleCache;

	private const double ScientificNotationThreshold = 0.0001;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
		if (doubleCache.Equals(num) && strCache != null)
		{
			return strCache;
		}
		if (num == 0.0)
		{
			return 0;
		}
		if (-0.0001 < num && num < 0.0001)
		{
			return num.ToString("0.###############", CultureInfo.InvariantCulture);
		}
		return num.ToString(CultureInfo.InvariantCulture);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		strCache = (string)value;
		try
		{
			doubleCache = double.Parse(strCache, NumberStyles.Float, CultureInfo.InvariantCulture);
		}
		catch
		{
			DebugTools.FailAssertion("String parsing failed: Unable to convert input to double.");
		}
		return doubleCache;
	}
}
