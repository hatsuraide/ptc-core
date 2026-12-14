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
public class axisBaseType
{
	private axisBaseTypeAxisLine axisLineField;

	private axisGridType axisGridField;

	private plotTitleType axisLabelField;

	private axisBaseTypeMarker[] markersField;

	private resultFormatType numberFormatField;

	private axisBaseTypePlotEquations plotEquationsField;

	private double startField;

	private bool startFieldSpecified;

	private double endField;

	private bool endFieldSpecified;

	private string rankField;

	private bool enableField;

	[XmlElement(Order = 0)]
	public axisBaseTypeAxisLine axisLine
	{
		get
		{
			return axisLineField;
		}
		set
		{
			axisLineField = value;
		}
	}

	[XmlElement(Order = 1)]
	public axisGridType axisGrid
	{
		get
		{
			return axisGridField;
		}
		set
		{
			axisGridField = value;
		}
	}

	[XmlElement(Order = 2)]
	public plotTitleType axisLabel
	{
		get
		{
			return axisLabelField;
		}
		set
		{
			axisLabelField = value;
		}
	}

	[XmlArray(Order = 3)]
	[XmlArrayItem("marker", IsNullable = false)]
	public axisBaseTypeMarker[] markers
	{
		get
		{
			return markersField;
		}
		set
		{
			markersField = value;
		}
	}

	[XmlElement(Order = 4)]
	public resultFormatType numberFormat
	{
		get
		{
			return numberFormatField;
		}
		set
		{
			numberFormatField = value;
		}
	}

	[XmlElement(Order = 5)]
	public axisBaseTypePlotEquations plotEquations
	{
		get
		{
			return plotEquationsField;
		}
		set
		{
			plotEquationsField = value;
		}
	}

	[XmlAttribute]
	public double start
	{
		get
		{
			return startField;
		}
		set
		{
			startField = value;
		}
	}

	[XmlIgnore]
	public bool startSpecified
	{
		get
		{
			return startFieldSpecified;
		}
		set
		{
			startFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public double end
	{
		get
		{
			return endField;
		}
		set
		{
			endField = value;
		}
	}

	[XmlIgnore]
	public bool endSpecified
	{
		get
		{
			return endFieldSpecified;
		}
		set
		{
			endFieldSpecified = value;
		}
	}

	[XmlAttribute(DataType = "positiveInteger")]
	public string rank
	{
		get
		{
			return rankField;
		}
		set
		{
			rankField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(true)]
	public bool enable
	{
		get
		{
			return enableField;
		}
		set
		{
			enableField = value;
		}
	}

	public axisBaseType()
	{
		enableField = true;
	}

	public bool ShouldSerializemarkers()
	{
		return markers != null;
	}
}
