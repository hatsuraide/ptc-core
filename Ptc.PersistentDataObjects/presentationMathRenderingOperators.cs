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
public class presentationMathRenderingOperators
{
	private presentationMathRenderingOperatorsMultiplication multiplicationField;

	private presentationMathRenderingOperatorsDerivative derivativeField;

	private presentationMathRenderingOperatorsLiteralsubscript literalsubscriptField;

	private presentationMathRenderingOperatorsDefinition definitionField;

	private presentationMathRenderingOperatorsGlobaldefinition globaldefinitionField;

	private presentationMathRenderingOperatorsLocaldefinition localdefinitionField;

	private presentationMathRenderingOperatorsEquality equalityField;

	private presentationMathRenderingOperatorsSymbolicevaluation symbolicevaluationField;

	[XmlAttribute]
	[DefaultValue(presentationMathRenderingOperatorsMultiplication.narrowdot)]
	public presentationMathRenderingOperatorsMultiplication multiplication
	{
		get
		{
			return multiplicationField;
		}
		set
		{
			multiplicationField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(presentationMathRenderingOperatorsDerivative.derivative)]
	public presentationMathRenderingOperatorsDerivative derivative
	{
		get
		{
			return derivativeField;
		}
		set
		{
			derivativeField = value;
		}
	}

	[XmlAttribute("literal-subscript")]
	[DefaultValue(presentationMathRenderingOperatorsLiteralsubscript.large)]
	public presentationMathRenderingOperatorsLiteralsubscript literalsubscript
	{
		get
		{
			return literalsubscriptField;
		}
		set
		{
			literalsubscriptField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(presentationMathRenderingOperatorsDefinition.colonequal)]
	public presentationMathRenderingOperatorsDefinition definition
	{
		get
		{
			return definitionField;
		}
		set
		{
			definitionField = value;
		}
	}

	[XmlAttribute("global-definition")]
	[DefaultValue(presentationMathRenderingOperatorsGlobaldefinition.tripleequal)]
	public presentationMathRenderingOperatorsGlobaldefinition globaldefinition
	{
		get
		{
			return globaldefinitionField;
		}
		set
		{
			globaldefinitionField = value;
		}
	}

	[XmlAttribute("local-definition")]
	[DefaultValue(presentationMathRenderingOperatorsLocaldefinition.leftarrow)]
	public presentationMathRenderingOperatorsLocaldefinition localdefinition
	{
		get
		{
			return localdefinitionField;
		}
		set
		{
			localdefinitionField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(presentationMathRenderingOperatorsEquality.boldequal)]
	public presentationMathRenderingOperatorsEquality equality
	{
		get
		{
			return equalityField;
		}
		set
		{
			equalityField = value;
		}
	}

	[XmlAttribute("symbolic-evaluation")]
	[DefaultValue(presentationMathRenderingOperatorsSymbolicevaluation.rightarrow)]
	public presentationMathRenderingOperatorsSymbolicevaluation symbolicevaluation
	{
		get
		{
			return symbolicevaluationField;
		}
		set
		{
			symbolicevaluationField = value;
		}
	}

	public presentationMathRenderingOperators()
	{
		multiplicationField = presentationMathRenderingOperatorsMultiplication.narrowdot;
		derivativeField = presentationMathRenderingOperatorsDerivative.derivative;
		literalsubscriptField = presentationMathRenderingOperatorsLiteralsubscript.large;
		definitionField = presentationMathRenderingOperatorsDefinition.colonequal;
		globaldefinitionField = presentationMathRenderingOperatorsGlobaldefinition.tripleequal;
		localdefinitionField = presentationMathRenderingOperatorsLocaldefinition.leftarrow;
		equalityField = presentationMathRenderingOperatorsEquality.boldequal;
		symbolicevaluationField = presentationMathRenderingOperatorsSymbolicevaluation.rightarrow;
	}
}
