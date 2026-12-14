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
public class resultFormatEngineeringType
{
	private radixType radixField;

	private bool radixFieldSpecified;

	private bool showtrailingzerosField;

	private bool useenotationField;

	private resultFormatGeneralTypeImaginaryvalue imaginaryvalueField;

	private string precisionField;

	private string complexthresholdField = "10";

	private string zerothresholdField = "15";

	[XmlAttribute]
	public radixType radix
	{
		get
		{
			return radixField;
		}
		set
		{
			radixField = value;
		}
	}

	[XmlIgnore]
	public bool radixSpecified
	{
		get
		{
			return radixFieldSpecified;
		}
		set
		{
			radixFieldSpecified = value;
		}
	}

	[XmlAttribute("show-trailing-zeros")]
	[DefaultValue(false)]
	public bool showtrailingzeros
	{
		get
		{
			return showtrailingzerosField;
		}
		set
		{
			showtrailingzerosField = value;
		}
	}

	[XmlAttribute("use-e-notation")]
	[DefaultValue(false)]
	public bool useenotation
	{
		get
		{
			return useenotationField;
		}
		set
		{
			useenotationField = value;
		}
	}

	[XmlAttribute("imaginary-value")]
	[DefaultValue(resultFormatGeneralTypeImaginaryvalue.i)]
	public resultFormatGeneralTypeImaginaryvalue imaginaryvalue
	{
		get
		{
			return imaginaryvalueField;
		}
		set
		{
			imaginaryvalueField = value;
		}
	}

	[XmlAttribute]
	public string precision
	{
		get
		{
			return precisionField;
		}
		set
		{
			precisionField = value;
		}
	}

	[XmlAttribute("complex-threshold", DataType = "nonNegativeInteger")]
	[DefaultValue("10")]
	public string complexthreshold
	{
		get
		{
			return complexthresholdField;
		}
		set
		{
			complexthresholdField = value;
		}
	}

	[XmlAttribute("zero-threshold", DataType = "nonNegativeInteger")]
	[DefaultValue("15")]
	public string zerothreshold
	{
		get
		{
			return zerothresholdField;
		}
		set
		{
			zerothresholdField = value;
		}
	}

	public resultFormatEngineeringType()
	{
		radixField = radixType.dec;
		showtrailingzerosField = false;
		useenotationField = false;
	}
}
