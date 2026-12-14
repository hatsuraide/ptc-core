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
public class resultFormatGeneralType
{
	private radixType radixField;

	private bool showtrailingzerosField;

	private bool useengineeringformatField;

	private string exponentialthresholdField;

	private resultFormatGeneralTypeImaginaryvalue imaginaryvalueField;

	private string precisionField;

	private string complexthresholdField = "10";

	private string zerothresholdField = "15";

	[XmlAttribute]
	[DefaultValue(radixType.dec)]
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

	[XmlAttribute("use-engineering-format")]
	[DefaultValue(false)]
	public bool useengineeringformat
	{
		get
		{
			return useengineeringformatField;
		}
		set
		{
			useengineeringformatField = value;
		}
	}

	[XmlAttribute("exponential-threshold", DataType = "nonNegativeInteger")]
	[DefaultValue("3")]
	public string exponentialthreshold
	{
		get
		{
			return exponentialthresholdField;
		}
		set
		{
			exponentialthresholdField = value;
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

	public resultFormatGeneralType()
	{
		radixField = radixType.dec;
		showtrailingzerosField = false;
		useengineeringformatField = false;
		exponentialthresholdField = "3";
	}
}
