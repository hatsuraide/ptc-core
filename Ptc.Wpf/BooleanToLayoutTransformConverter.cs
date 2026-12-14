using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Ptc.Wpf;

public class BooleanToLayoutTransformConverter : IValueConverter
{
	public static readonly BooleanToLayoutTransformConverter Instance = new BooleanToLayoutTransformConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = default;
		int num;
		if (value is bool)
		{
			flag = (bool)value;
			num = 1;
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) == 0)
		{
			return Transform.Identity;
		}
		return new RotateTransform(270.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
