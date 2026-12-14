using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class StyleNameLegacyFontStyleConverter : IValueConverter
{
	public static StyleNameLegacyFontStyleConverter Instance = new StyleNameLegacyFontStyleConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = (string)value;
		if (text != null && text.StartsWith("Legacy"))
		{
			return "Italic";
		}
		return "Normal";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
