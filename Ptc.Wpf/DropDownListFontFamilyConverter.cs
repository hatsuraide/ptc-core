using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Ptc.Wpf;

public class DropDownListFontFamilyConverter : IValueConverter
{
	public static DropDownListFontFamilyConverter Instance = new DropDownListFontFamilyConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return null;
		}
		string text = ((FontFamily)value).Source;
		if (text != null && text.Contains("#"))
		{
			text = text.Substring(text.IndexOf("#", StringComparison.Ordinal) + 1);
		}
		return text;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
