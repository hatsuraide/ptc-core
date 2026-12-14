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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/units10")]
public class unitMonomialUnitReference
{
	private string unitField;

	private string powernumeratorField;

	private string powerdenominatorField;

	[XmlAttribute]
	public string unit
	{
		get
		{
			return unitField;
		}
		set
		{
			unitField = value;
		}
	}

	[XmlAttribute("power-numerator", DataType = "integer")]
	[DefaultValue("1")]
	public string powernumerator
	{
		get
		{
			return powernumeratorField;
		}
		set
		{
			powernumeratorField = value;
		}
	}

	[XmlAttribute("power-denominator", DataType = "integer")]
	[DefaultValue("1")]
	public string powerdenominator
	{
		get
		{
			return powerdenominatorField;
		}
		set
		{
			powerdenominatorField = value;
		}
	}

	public unitMonomialUnitReference()
	{
		powernumeratorField = "1";
		powerdenominatorField = "1";
	}
}
