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
public class xAxis : axisBaseType
{
	private xyDomainType xyDomainField;

	private string legendpositionField;

	[XmlElement(Order = 0)]
	public xyDomainType xyDomain
	{
		get
		{
			return xyDomainField;
		}
		set
		{
			xyDomainField = value;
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

	public xAxis()
	{
		legendpositionField = "PlotBoundaryBottom";
	}
}
