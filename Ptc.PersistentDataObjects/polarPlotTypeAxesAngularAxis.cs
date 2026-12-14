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
public class polarPlotTypeAxesAngularAxis : axisBaseType
{
	private xyDomainType angularDomainField;

	private string legendpositionField;

	[XmlElement(Order = 0)]
	public xyDomainType angularDomain
	{
		get
		{
			return angularDomainField;
		}
		set
		{
			angularDomainField = value;
		}
	}

	[XmlAttribute("legend-position")]
	[DefaultValue("PlotBoundaryBottom")]
	public string legendposition
	{
		get
		{
			return legendpositionField;
		}
		set
		{
			legendpositionField = value;
		}
	}

	public polarPlotTypeAxesAngularAxis()
	{
		legendpositionField = "PlotBoundaryBottom";
	}
}
