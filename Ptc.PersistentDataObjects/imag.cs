using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/math50")]
public class imag
{
	private baseType baseField;

	private imagSymbol symbolField;

	private byte fontField;

	private string expridField;

	private string valueField;

	[XmlAttribute]
	[DefaultValue(baseType.Item10)]
	public baseType @base
	{
		get
		{
			return baseField;
		}
		set
		{
			baseField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(imagSymbol.i)]
	public imagSymbol symbol
	{
		get
		{
			return symbolField;
		}
		set
		{
			symbolField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(typeof(byte), "1")]
	public byte font
	{
		get
		{
			return fontField;
		}
		set
		{
			fontField = value;
		}
	}

	[XmlAttribute("expr-id", DataType = "nonNegativeInteger")]
	public string exprid
	{
		get
		{
			return expridField;
		}
		set
		{
			expridField = value;
		}
	}

	[XmlText]
	public string Value
	{
		get
		{
			return valueField;
		}
		set
		{
			valueField = value;
		}
	}

	public imag()
	{
		baseField = baseType.Item10;
		symbolField = imagSymbol.i;
		fontField = 1;
	}
}
