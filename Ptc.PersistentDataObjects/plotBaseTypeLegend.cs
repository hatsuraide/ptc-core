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
public class plotBaseTypeLegend
{
	private textType[] legendlabelitemsField;

	private bool displayField;

	private plotBaseTypeLegendPosition positionField;

	private bool showborderField;

	private double legendWidthField;

	[XmlArray("legend-label-items", Order = 0)]
	[XmlArrayItem("legend-label-item", IsNullable = false)]
	public textType[] legendlabelitems
	{
		get
		{
			return legendlabelitemsField;
		}
		set
		{
			legendlabelitemsField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(false)]
	public bool display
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

	[XmlAttribute]
	[DefaultValue(plotBaseTypeLegendPosition.below)]
	public plotBaseTypeLegendPosition position
	{
		get
		{
			return positionField;
		}
		set
		{
			positionField = value;
		}
	}

	[XmlAttribute("show-border")]
	[DefaultValue(false)]
	public bool showborder
	{
		get
		{
			return showborderField;
		}
		set
		{
			showborderField = value;
		}
	}

	[XmlAttribute("legendWidth")]
	public double legendWidth
	{
		get
		{
			return legendWidthField;
		}
		set
		{
			legendWidthField = value;
		}
	}

	public plotBaseTypeLegend()
	{
		displayField = false;
		positionField = plotBaseTypeLegendPosition.below;
		showborderField = false;
	}
}
