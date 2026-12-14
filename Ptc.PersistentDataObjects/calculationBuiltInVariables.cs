using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10")]
public class calculationBuiltInVariables
{
	private string arrayoriginField;

	private double convergencetoleranceField;

	private double constrainttoleranceField;

	private string randomseedField;

	private string prnprecisionField;

	private string prncolwidthField;

	[XmlAttribute("array-origin", DataType = "integer")]
	[DefaultValue("0")]
	public string arrayorigin
	{
		get
		{
			return arrayoriginField;
		}
		set
		{
			arrayoriginField = value;
		}
	}

	[XmlAttribute("convergence-tolerance")]
	[DefaultValue(0.001)]
	public double convergencetolerance
	{
		get
		{
			return convergencetoleranceField;
		}
		set
		{
			convergencetoleranceField = value;
		}
	}

	[XmlAttribute("constraint-tolerance")]
	[DefaultValue(0.001)]
	public double constrainttolerance
	{
		get
		{
			return constrainttoleranceField;
		}
		set
		{
			constrainttoleranceField = value;
		}
	}

	[XmlAttribute("random-seed", DataType = "integer")]
	[DefaultValue("1")]
	public string randomseed
	{
		get
		{
			return randomseedField;
		}
		set
		{
			randomseedField = value;
		}
	}

	[XmlAttribute("prn-precision", DataType = "integer")]
	[DefaultValue("4")]
	public string prnprecision
	{
		get
		{
			return prnprecisionField;
		}
		set
		{
			prnprecisionField = value;
		}
	}

	[XmlAttribute("prn-col-width", DataType = "integer")]
	[DefaultValue("8")]
	public string prncolwidth
	{
		get
		{
			return prncolwidthField;
		}
		set
		{
			prncolwidthField = value;
		}
	}

	public calculationBuiltInVariables()
	{
		arrayoriginField = "0";
		convergencetoleranceField = 0.001;
		constrainttoleranceField = 0.001;
		randomseedField = "1";
		prnprecisionField = "4";
		prncolwidthField = "8";
	}
}
