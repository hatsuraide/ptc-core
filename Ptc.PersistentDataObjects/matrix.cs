using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.Xml;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/math50")]
public class matrix : exprElementType
{
	private matrixDisplay displayField;

	private object[] itemsField;

	private string rowsField;

	private string colsField;

	private static readonly Type _typeOfThis = typeof(matrix);

	private static XmlSerializer _xmlSerializer;

	public const string RootAttributeName = "matrix";

	[XmlElement(Order = 0)]
	public matrixDisplay display
	{
		get
		{
			return displayField;
		}
		set
		{
			displayField = value;
		}
	}

	[XmlElement("complex", typeof(complex), Order = 1)]
	[XmlElement("imag", typeof(imag), Order = 1)]
	[XmlElement("real", typeof(real), Order = 1)]
	[XmlElement("str", typeof(str), Order = 1)]
	[XmlElement("unitedValue", typeof(unitedValue), Order = 1)]
	public object[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
		}
	}

	[XmlAttribute(DataType = "integer")]
	public string rows
	{
		get
		{
			return rowsField;
		}
		set
		{
			rowsField = value;
		}
	}

	[XmlAttribute(DataType = "integer")]
	public string cols
	{
		get
		{
			return colsField;
		}
		set
		{
			colsField = value;
		}
	}

	public static XmlSerializer XmlSerializer => _xmlSerializer ?? (_xmlSerializer = CreateSerializer(_typeOfThis, "matrix"));

	public static XmlSerializer CreateSerializer(Type typeOfRoot, string rootNodeName)
	{
		using (new XmlSerializerCreationWrapper())
		{
			return new XmlSerializer(typeOfRoot, new XmlRootAttribute(rootNodeName)
			{
				Namespace = "http://schemas.mathsoft.com/math50"
			});
		}
	}
}
