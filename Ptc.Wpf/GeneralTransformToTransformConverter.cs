using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Ptc.Wpf;

public class GeneralTransformToTransformConverter : IValueConverter
{
	public static GeneralTransformToTransformConverter Instance = new GeneralTransformToTransformConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Transform result)
		{
			return result;
		}
		return Transform.Identity;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
