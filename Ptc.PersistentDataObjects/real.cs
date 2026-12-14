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
public class real
{
	private byte fontField;

	private string expridField;

	private baseType baseField;

	private string valueField;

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

	public real()
	{
		fontField = 1;
		baseField = baseType.Item10;
	}
}
