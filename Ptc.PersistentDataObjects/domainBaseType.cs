using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[XmlInclude(typeof(xyDomainType))]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class domainBaseType
{
	private valueType startValueField;

	private valueType secondTickValueField;

	private valueType endValueField;

	private scaleType scaletypeField;

	private bool allownegativevaluesField;

	private bool allownegativevaluesFieldSpecified;

	private bool autoscaleField;

	[XmlElement(Order = 0)]
	public valueType startValue
	{
		get
		{
			return startValueField;
		}
		set
		{
			startValueField = value;
		}
	}

	[XmlElement(Order = 1)]
	public valueType secondTickValue
	{
		get
		{
			return secondTickValueField;
		}
		set
		{
			secondTickValueField = value;
		}
	}

	[XmlElement(Order = 2)]
	public valueType endValue
	{
		get
		{
			return endValueField;
		}
		set
		{
			endValueField = value;
		}
	}

	[XmlAttribute("scale-type")]
	public scaleType scaletype
	{
		get
		{
			return scaletypeField;
		}
		set
		{
			scaletypeField = value;
		}
	}

	[XmlAttribute("allow-negative-values")]
	public bool allownegativevalues
	{
		get
		{
			return allownegativevaluesField;
		}
		set
		{
			allownegativevaluesField = value;
		}
	}

	[XmlIgnore]
	public bool allownegativevaluesSpecified
	{
		get
		{
			return allownegativevaluesFieldSpecified;
		}
		set
		{
			allownegativevaluesFieldSpecified = value;
		}
	}

	[XmlAttribute("auto-scale")]
	public bool autoscale
	{
		get
		{
			return autoscaleField;
		}
		set
		{
			autoscaleField = value;
		}
	}

	public domainBaseType()
	{
		allownegativevaluesField = true;
	}
}
