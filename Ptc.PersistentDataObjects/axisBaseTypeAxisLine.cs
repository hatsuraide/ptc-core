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
public class axisBaseTypeAxisLine
{
	private axisBaseTypeAxisLinePosition positionField;

	private bool displayField;

	private string positionticmarkField;

	private double legendWidthField;

	private bool legendWidthFieldSpecified;

	[XmlAttribute]
	[DefaultValue(axisBaseTypeAxisLinePosition.origin)]
	public axisBaseTypeAxisLinePosition position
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

	[XmlAttribute]
	[DefaultValue(true)]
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

	[XmlAttribute(DataType = "integer")]
	[DefaultValue("0")]
	public string positionticmark
	{
		get
		{
			return positionticmarkField;
		}
		set
		{
			positionticmarkField = value;
		}
	}

	[XmlAttribute]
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

	[XmlIgnore]
	public bool legendWidthSpecified
	{
		get
		{
			return legendWidthFieldSpecified;
		}
		set
		{
			legendWidthFieldSpecified = value;
		}
	}

	public axisBaseTypeAxisLine()
	{
		positionField = axisBaseTypeAxisLinePosition.origin;
		displayField = true;
		positionticmarkField = "0";
	}
}
