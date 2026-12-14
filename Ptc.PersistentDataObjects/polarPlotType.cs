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
public class polarPlotType : plotBaseType
{
	private plotTitleType plotTitleField;

	private polarPlotTypeAxes axesField;

	[XmlElement(Order = 0)]
	public plotTitleType plotTitle
	{
		get
		{
			return plotTitleField;
		}
		set
		{
			plotTitleField = value;
		}
	}

	[XmlElement(Order = 1)]
	public polarPlotTypeAxes axes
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

	[XmlIgnore]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public XmlNode[] InnerXml { get; set; }
}
