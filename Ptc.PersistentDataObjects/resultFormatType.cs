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
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class resultFormatType
{
	private object itemField;

	private matrixFormatType matrixField;

	private resultFormatTypeUnit unitField;

	private resultFormatTypeTable tableField;

	private bool numericonlyField;

	[XmlElement("decimal", typeof(resultFormatDecimalType), Order = 0)]
	[XmlElement("engineering", typeof(resultFormatEngineeringType), Order = 0)]
	[XmlElement("fraction", typeof(resultFormatFractionType), Order = 0)]
	[XmlElement("general", typeof(resultFormatTypeGeneral), Order = 0)]
	[XmlElement("percent", typeof(resultFormatPercentType), Order = 0)]
	[XmlElement("scientific", typeof(resultFormatScientificType), Order = 0)]
	public object Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}

	[XmlElement(Order = 1)]
	public matrixFormatType matrix
	{
		get
		{
			return matrixField;
		}
		set
		{
			matrixField = value;
		}
	}

	[XmlElement(Order = 2)]
	public resultFormatTypeUnit unit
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

	[XmlElement(Order = 3)]
	public resultFormatTypeTable table
	{
		get
		{
			return tableField;
		}
		set
		{
			tableField = value;
		}
	}

	[XmlAttribute("numeric-only")]
	[DefaultValue(true)]
	public bool numericonly
	{
		get
		{
			return numericonlyField;
		}
		set
		{
			numericonlyField = value;
		}
	}

	public resultFormatType()
	{
		numericonlyField = true;
	}
}
