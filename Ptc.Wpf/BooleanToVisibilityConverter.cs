using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class BooleanToVisibilityConverter : IValueConverter
{
	public static BooleanToVisibilityConverter Instance = new BooleanToVisibilityConverter(valueForVisible: true);

	public static BooleanToVisibilityConverter InverseInstance = new BooleanToVisibilityConverter(valueForVisible: false);

	private readonly bool _valueForVisible;

	public BooleanToVisibilityConverter()
		: this(valueForVisible: true)
	{
	}

	private BooleanToVisibilityConverter(bool valueForVisible)
	{
		_valueForVisible = valueForVisible;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (_valueForVisible != value as bool?) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
