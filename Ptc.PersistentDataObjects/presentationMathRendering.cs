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
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/presentation10")]
public class presentationMathRendering
{
	private presentationMathRenderingOperators operatorsField;

	private presentationMathRenderingMathStyle[] mathStylesField;

	private presentationMathRenderingSymbolics symbolicsField;

	private mathFormattingType formattingField;

	private resultFormatType resultsField;

	[XmlElement(Order = 0)]
	public presentationMathRenderingOperators operators
	{
		get
		{
			return operatorsField;
		}
		set
		{
			operatorsField = value;
		}
	}

	[XmlArray(Order = 1)]
	[XmlArrayItem("mathStyle", IsNullable = false)]
	public presentationMathRenderingMathStyle[] mathStyles
	{
		get
		{
			return mathStylesField;
		}
		set
		{
			mathStylesField = value;
		}
	}

	[XmlElement(Order = 2)]
	public presentationMathRenderingSymbolics symbolics
	{
		get
		{
			return symbolicsField;
		}
		set
		{
			symbolicsField = value;
		}
	}

	[XmlElement(Order = 3)]
	public mathFormattingType formatting
	{
		get
		{
			return formattingField;
		}
		set
		{
			formattingField = value;
		}
	}

	[XmlElement(Namespace = "http://schemas.mathsoft.com/worksheet50", Order = 4)]
	public resultFormatType results
	{
		get
		{
			return resultsField;
		}
		set
		{
			resultsField = value;
		}
	}
}
