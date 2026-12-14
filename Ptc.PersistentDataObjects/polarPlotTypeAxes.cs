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
public class polarPlotTypeAxes
{
	private polarPlotTypeAxesAngularAxis angularAxisField;

	private polarPlotTypeAxesRadialAxis radialAxisField;

	[XmlElement(Order = 0)]
	public polarPlotTypeAxesAngularAxis angularAxis
	{
		get
		{
			return angularAxisField;
		}
		set
		{
			angularAxisField = value;
		}
	}

	[XmlElement(Order = 1)]
	public polarPlotTypeAxesRadialAxis radialAxis
	{
		get
		{
			return radialAxisField;
		}
		set
		{
			radialAxisField = value;
		}
	}
}
