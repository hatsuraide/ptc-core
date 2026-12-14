using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;

namespace Ptc.Wpf;

public class FilePathToNameConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value as string, parameter as string);
	}

	public static string Convert(string filePath, string fallbackName = null)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			return fallbackName;
		}
		return Path.GetFileNameWithoutExtension(filePath);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
