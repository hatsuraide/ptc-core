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
[XmlType(Namespace = "http://schemas.mathsoft.com/math50")]
public class AxisInfoType
{
	private unitMonomial unitMonomialField;

	private double maxField;

	private double minField;

	[XmlElement(Namespace = "http://schemas.mathsoft.com/units10", Order = 0)]
	public unitMonomial unitMonomial
	{
		get
		{
			return unitMonomialField;
		}
		set
		{
			unitMonomialField = value;
		}
	}

	[XmlAttribute]
	public double Max
	{
		get
		{
			return maxField;
		}
		set
		{
			maxField = value;
		}
	}

	[XmlAttribute]
	public double Min
	{
		get
		{
			return minField;
		}
		set
		{
			minField = value;
		}
	}
}
