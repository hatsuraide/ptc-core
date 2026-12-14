using System;
using System.Globalization;
using System.Windows.Data;
using System.Xml;

namespace Ptc.Wpf;

public class XmlStringToXmlDocumentConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = value.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(text);
		return xmlDocument;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is XmlDocument xmlDocument))
		{
			return string.Empty;
		}
		return xmlDocument.Value;
	}
}
