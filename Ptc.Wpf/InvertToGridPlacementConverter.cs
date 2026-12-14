using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class InvertToGridPlacementConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is bool flag))
		{
			return -1;
		}
		return (parameter as string) switch
		{
			"MinHorizontal" => flag ? 2 : 0, 
			"MaxHorizontal" => (!flag) ? 2 : 0, 
			"MinVertical" => (!flag) ? 2 : 0, 
			"MaxVertical" => flag ? 2 : 0, 
			_ => -1, 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
