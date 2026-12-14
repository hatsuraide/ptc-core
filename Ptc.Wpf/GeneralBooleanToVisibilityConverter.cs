using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class GeneralBooleanToVisibilityConverter : IValueConverter
{
	public bool Collapse { get; set; }

	public bool Reverse { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value != Reverse)
		{
			return Visibility.Visible;
		}
		return (!Collapse) ? Visibility.Hidden : Visibility.Collapsed;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
