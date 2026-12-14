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
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class traceStyleType
{
	private string colorField;

	private traceSymbolType symbolField;

	private double symbolweightField;

	private uint symbolfrequencyField;

	private traceLineStyle linestyleField;

	private double lineweightField;

	private bool automaticStyleField;

	private traceStyleEnumCommonType valueField;

	[XmlAttribute]
	public string color
	{
		get
		{
			return colorField;
		}
		set
		{
			colorField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(traceSymbolType.none)]
	public traceSymbolType symbol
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

	[XmlAttribute("symbol-weight")]
	[DefaultValue(1.0)]
	public double symbolweight
	{
		get
		{
			return symbolweightField;
		}
		set
		{
			symbolweightField = value;
		}
	}

	[XmlAttribute("symbol-frequency")]
	[DefaultValue(typeof(uint), "1")]
	public uint symbolfrequency
	{
		get
		{
			return symbolfrequencyField;
		}
		set
		{
			symbolfrequencyField = value;
		}
	}

	[XmlAttribute("line-style")]
	[DefaultValue(traceLineStyle.Solid)]
	public traceLineStyle linestyle
	{
		get
		{
			return linestyleField;
		}
		set
		{
			linestyleField = value;
		}
	}

	[XmlAttribute("line-weight")]
	[DefaultValue(1.0)]
	public double lineweight
	{
		get
		{
			return lineweightField;
		}
		set
		{
			lineweightField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(false)]
	public bool automaticStyle
	{
		get
		{
			return automaticStyleField;
		}
		set
		{
			automaticStyleField = value;
		}
	}

	[XmlText]
	public traceStyleEnumCommonType Value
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

	public traceStyleType()
	{
		symbolField = traceSymbolType.none;
		symbolweightField = 1.0;
		symbolfrequencyField = 1u;
		linestyleField = traceLineStyle.Solid;
		lineweightField = 1.0;
		automaticStyleField = false;
	}
}
