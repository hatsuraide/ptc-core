using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class StyleNameLegacyConverter : IValueConverter
{
	public static StyleNameLegacyConverter Instance = new StyleNameLegacyConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = (string)value;
		if (text != null && text.StartsWith("Legacy"))
		{
			return text.Substring("Legacy".Length);
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
