using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class DoubleToStringWithoutNotationConverter : IValueConverter
{
	private const double ScientificNotationThreshold = 0.0001;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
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
		throw new NotImplementedException();
	}
}
