using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class IsNotNullOrEmptyToVisibilityConverter : IValueConverter
{
	public static IsNotNullOrEmptyToVisibilityConverter InstanceUsingHidden = new IsNotNullOrEmptyToVisibilityConverter(collapsed: false);

	public static IsNotNullOrEmptyToVisibilityConverter InstanceUsingCollapsed = new IsNotNullOrEmptyToVisibilityConverter(collapsed: true);

	private readonly bool _collapsed;

	private IsNotNullOrEmptyToVisibilityConverter(bool collapsed)
	{
		_collapsed = collapsed;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (value == null || value.Equals(string.Empty)) ? ((!_collapsed) ? Visibility.Hidden : Visibility.Collapsed) : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
