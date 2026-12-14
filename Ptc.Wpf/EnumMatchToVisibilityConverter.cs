using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class EnumMatchToVisibilityConverter : IValueConverter
{
	private static readonly EnumMatchToBooleanConverter EnumMatchToBooleanConverterInstance = new EnumMatchToBooleanConverter();

	public static EnumMatchToVisibilityConverter Instance = new EnumMatchToVisibilityConverter();

	private EnumMatchToVisibilityConverter()
	{
	}

	public virtual object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = (bool)EnumMatchToBooleanConverterInstance.Convert(value, targetType, parameter, culture);
		return BooleanToVisibilityConverter.Instance.Convert(flag, targetType, null, culture);
	}

	public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
