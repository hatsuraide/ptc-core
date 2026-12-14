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
public class axisGridTypeGridFrequency
{
	private bool autogridField;

	private string valueField;

	[XmlAttribute("auto-grid")]
	[DefaultValue(true)]
	public bool autogrid
	{
		get
		{
			return autogridField;
		}
		set
		{
			autogridField = value;
		}
	}

	[XmlText(DataType = "positiveInteger")]
	public string Value
	{
		get
		{
			return valueField;
		}
		set
		{
			valueField = value;
		}
	}

	public axisGridTypeGridFrequency()
	{
		autogridField = true;
	}
}
