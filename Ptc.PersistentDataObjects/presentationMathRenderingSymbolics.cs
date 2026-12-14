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
public class presentationMathRenderingSymbolics
{
	private presentationMathRenderingSymbolicsDerivationstepsstyle derivationstepsstyleField;

	private bool showcommentsField;

	private bool evaluateinplaceField;

	[XmlAttribute("derivation-steps-style")]
	[DefaultValue(presentationMathRenderingSymbolicsDerivationstepsstyle.verticalinsert)]
	public presentationMathRenderingSymbolicsDerivationstepsstyle derivationstepsstyle
	{
		get
		{
			return derivationstepsstyleField;
		}
		set
		{
			derivationstepsstyleField = value;
		}
	}

	[XmlAttribute("show-comments")]
	[DefaultValue(false)]
	public bool showcomments
	{
		get
		{
			return showcommentsField;
		}
		set
		{
			showcommentsField = value;
		}
	}

	[XmlAttribute("evaluate-in-place")]
	[DefaultValue(false)]
	public bool evaluateinplace
	{
		get
		{
			return evaluateinplaceField;
		}
		set
		{
			evaluateinplaceField = value;
		}
	}

	public presentationMathRenderingSymbolics()
	{
		derivationstepsstyleField = presentationMathRenderingSymbolicsDerivationstepsstyle.verticalinsert;
		showcommentsField = false;
		evaluateinplaceField = false;
	}
}
