using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class StyleImageToVisibilityConverter : IValueConverter
{
	public static StyleImageToVisibilityConverter Instance = new StyleImageToVisibilityConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		TextStyle textStyle = new TextStyle((Style)value);
		if ((!textStyle.MarkerStyle.HasValue || textStyle.MarkerStyle == TextMarkerStyle.None) && !textStyle.TextAlignment.HasValue && (!textStyle.TextIndent.HasValue || textStyle.TextIndent == 0.0) && (!textStyle.Margin.HasValue || (textStyle.Margin.HasValue && textStyle.Margin.Equals(new Thickness(0.0, 0.0, 0.0, 0.0)))))
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
