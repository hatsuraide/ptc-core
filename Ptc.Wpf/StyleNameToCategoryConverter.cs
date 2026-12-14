using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class StyleNameToCategoryConverter : IValueConverter
{
	public const string StyleKeyPrefixLegacy = "Legacy";

	public static StyleNameToCategoryConverter Instance = new StyleNameToCategoryConverter();

	public string CategoryLegacy { get; set; }

	public string CategoryStandard { get; set; }

	public object Convert(object values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values.ToString().StartsWith("Legacy"))
		{
			return CategoryLegacy;
		}
		return CategoryStandard;
	}

	public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
