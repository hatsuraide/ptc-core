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
public class xyPlotTypeAxes
{
	private xAxis xAxisField;

	private yAxis[] yAxisField;

	[XmlElement(Order = 0)]
	public xAxis xAxis
	{
		get
		{
			return xAxisField;
		}
		set
		{
			xAxisField = value;
		}
	}

	[XmlElement("yAxis", Order = 1)]
	public yAxis[] yAxis
	{
		get
		{
			return yAxisField;
		}
		set
		{
			yAxisField = value;
		}
	}
}
