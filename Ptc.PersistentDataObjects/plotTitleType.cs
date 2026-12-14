using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.8.3928.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class plotTitleType
{
	private textType titleField;

	private bool displayField;

	private string titlepositionField;

	private bool showborderField;

	private bool isverticalField;

	[XmlElement(Order = 0)]
	public textType title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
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

	[XmlAttribute("title-position")]
	[DefaultValue("PlotBoundaryTop")]
	public string titleposition
	{
		get
		{
			return titlepositionField;
		}
		set
		{
			titlepositionField = value;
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

	[XmlAttribute("is-vertical")]
	[DefaultValue(false)]
	public bool isvertical
	{
		get
		{
			return isverticalField;
		}
		set
		{
			isverticalField = value;
		}
	}

	public plotTitleType()
	{
		displayField = false;
		titlepositionField = "PlotBoundaryTop";
		isverticalField = false;
	}
}
