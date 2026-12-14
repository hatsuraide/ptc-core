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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class contourPlotTypeContour
{
	private string colorField;

	private traceSymbolType symbolField;

	private double symbolweightField;

	private uint symbolfrequencyField;

	private traceLineStyle linestyleField;

	private double lineweightField;

	private bool automaticStyleField;

	private colorSchemeType colorschemeField;

	private bool showlablesField;

	private int resultRefField;

	private bool resultRefFieldSpecified;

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

	[XmlAttribute("color-scheme")]
	[DefaultValue(colorSchemeType.rainbow)]
	public colorSchemeType colorscheme
	{
		get
		{
			return colorschemeField;
		}
		set
		{
			colorschemeField = value;
		}
	}

	[XmlAttribute("show-lables")]
	[DefaultValue(true)]
	public bool showlables
	{
		get
		{
			return showlablesField;
		}
		set
		{
			showlablesField = value;
		}
	}

	[XmlAttribute]
	public int resultRef
	{
		get
		{
			return resultRefField;
		}
		set
		{
			resultRefField = value;
		}
	}

	[XmlIgnore]
	public bool resultRefSpecified
	{
		get
		{
			return resultRefFieldSpecified;
		}
		set
		{
			resultRefFieldSpecified = value;
		}
	}

	public contourPlotTypeContour()
	{
		symbolField = traceSymbolType.none;
		symbolweightField = 1.0;
		symbolfrequencyField = 1u;
		linestyleField = traceLineStyle.Solid;
		lineweightField = 1.0;
		automaticStyleField = false;
		colorschemeField = colorSchemeType.rainbow;
		showlablesField = true;
	}
}
