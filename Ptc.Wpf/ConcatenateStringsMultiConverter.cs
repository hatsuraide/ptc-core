using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class ConcatenateStringsMultiConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		string text = string.Empty;
		string text2 = parameter.ToString();
		foreach (object obj in values)
		{
			if (text != string.Empty)
			{
				text += text2;
			}
			text += obj.ToString();
		}
		return text;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new Exception("The method or operation is not implemented.");
	}
}
