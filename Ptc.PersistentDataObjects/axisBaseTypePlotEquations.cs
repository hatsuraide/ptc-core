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
public class axisBaseTypePlotEquations
{
	private plotEquation[] plotEquationField;

	private bool displayField;

	[XmlElement("plotEquation", Order = 0)]
	public plotEquation[] plotEquation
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

	public axisBaseTypePlotEquations()
	{
		displayField = false;
	}
}
