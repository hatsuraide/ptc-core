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
public class axisGridTypeGridLines
{
	private string colorField;

	private bool displayField;

	[XmlAttribute]
	[DefaultValue("#FFA1A3A6")]
	public string color
	{
		get
		{
			return colorField;
		}
		set
		{
			colorField = value;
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

	public axisGridTypeGridLines()
	{
		colorField = "#FFA1A3A6";
		displayField = false;
	}
}
