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
public class polarPlotTypeAxesRadialAxis : axisBaseType
{
	private xyDomainType radialDomainField;

	private string legendpositionField;

	[XmlElement(Order = 0)]
	public xyDomainType radialDomain
	{
		get
		{
			return radialDomainField;
		}
		set
		{
			radialDomainField = value;
		}
	}

	[XmlAttribute("legend-position")]
	[DefaultValue("PlotBoundaryLeft")]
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

	public polarPlotTypeAxesRadialAxis()
	{
		legendpositionField = "PlotBoundaryLeft";
	}
}
