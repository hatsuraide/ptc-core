using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class BooleansToVisibilityMultiConverter : IMultiValueConverter
{
	public bool Collapse { get; set; }

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values != null && values.Length < 2)
		{
			return (!Collapse) ? Visibility.Hidden : Visibility.Collapsed;
		}
		object obj = values[0];
		bool flag = default;
		int num;
		if (obj is bool)
		{
			flag = (bool)obj;
			num = 1;
		}
		else
		{
			num = 0;
		}
		int num2 = num & (flag ? 1 : 0);
		obj = values[1];
		bool flag2 = default;
		int num3;
		if (obj is bool)
		{
			flag2 = (bool)obj;
			num3 = 1;
		}
		else
		{
			num3 = 0;
		}
		bool flag3 = (byte)((uint)num3 & (flag2 ? 1u : 0u)) != 0;
		if (((uint)num2 | (flag3 ? 1u : 0u)) != 0)
		{
			return Visibility.Visible;
		}
		return (!Collapse) ? Visibility.Hidden : Visibility.Collapsed;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
