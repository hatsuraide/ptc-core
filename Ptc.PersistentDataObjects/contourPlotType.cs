using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class contourPlotType
{
	private axes3Type axesField;

	private contourPlotTypeContour contourField;

	private SizeType graphsizeField;

	private plotEquation plotEquationField;

	private bool equalscaleField;

	[XmlIgnore]
	public XmlNode plotEquationRaw;

	[XmlElement(Order = 0)]
	public axes3Type axes
	{
		get
		{
			return axesField;
		}
		set
		{
			axesField = value;
		}
	}

	[XmlElement(Order = 1)]
	public contourPlotTypeContour contour
	{
		get
		{
			return contourField;
		}
		set
		{
			contourField = value;
		}
	}

	[XmlElement("graph-size", Order = 2)]
	public SizeType graphsize
	{
		get
		{
			return graphsizeField;
		}
		set
		{
			graphsizeField = value;
		}
	}

	[XmlElement(Order = 3)]
	public plotEquation plotEquation
	{
		get
		{
			return plotEquationField;
		}
		set
		{
			plotEquationField = value;
		}
	}

	[XmlAttribute("equal-scale")]
	[DefaultValue(false)]
	public bool equalscale
	{
		get
		{
			return equalscaleField;
		}
		set
		{
			equalscaleField = value;
		}
	}

	public contourPlotType()
	{
		equalscaleField = false;
	}
}
