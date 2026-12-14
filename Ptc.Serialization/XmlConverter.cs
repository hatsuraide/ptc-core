using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;

namespace Ptc.Serialization;

internal class XmlConverter : ExpandableObjectConverter
{
	private const string ArrayXmlNodeWrapperStart = "<array>";

	private const string ArrayXmlNodeWrapperEnd = "</array>";

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (typeof(string) == sourceType)
		{
			return true;
		}
		return base.CanConvertTo(context, sourceType);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if (typeof(string) == destinationType)
		{
			return true;
		}
		return base.CanConvertTo(context, destinationType);
	}

	private XmlNode ConvertStringToXmlNode(string nodeString)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(nodeString);
		return xmlDocument.DocumentElement;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string)
		{
			string text = value as string;
			if (text.StartsWith("<array>"))
			{
				return ConvertStringToXmlNode(text).ChildNodes.Cast<XmlNode>().ToArray();
			}
			return ConvertStringToXmlNode(text);
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (typeof(string) == destinationType)
		{
			if (value is XmlNode)
			{
				return (value as XmlNode).OuterXml;
			}
			if (value is XmlNode[])
			{
				StringBuilder builder = new StringBuilder("<array>");
				(value as XmlNode[]).Each((XmlNode node) =>
				{
					builder.Append(node.OuterXml);
				});
				builder.Append("</array>");
				return builder.ToString();
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}

	public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
	{
		return base.CreateInstance(context, propertyValues);
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}

	public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
	{
		return base.GetCreateInstanceSupported(context);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
	{
		return base.GetProperties(context, value, attributes);
	}

	public override bool GetPropertiesSupported(ITypeDescriptorContext context)
	{
		return base.GetPropertiesSupported(context);
	}

	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
	{
		return base.GetStandardValues(context);
	}

	public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
	{
		return base.GetStandardValuesExclusive(context);
	}

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
	{
		return base.GetStandardValuesSupported(context);
	}

	public override bool IsValid(ITypeDescriptorContext context, object value)
	{
		return base.IsValid(context, value);
	}

	public override string ToString()
	{
		return base.ToString();
	}
}
