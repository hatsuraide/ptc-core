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
public class presentationTextRendering
{
	private presentationTextRenderingTextStyle[] textStylesField;

	private string proofingLanguageField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("textStyle", IsNullable = false)]
	public presentationTextRenderingTextStyle[] textStyles
	{
		get
		{
			return textStylesField;
		}
		set
		{
			textStylesField = value;
		}
	}

	[XmlAttribute(DataType = "language")]
	[DefaultValue("en-US")]
	public string ProofingLanguage
	{
		get
		{
			return proofingLanguageField;
		}
		set
		{
			proofingLanguageField = value;
		}
	}

	public presentationTextRendering()
	{
		proofingLanguageField = "en-US";
	}

	public presentationTextRendering(presentationTextRenderingTextStyle[] mathcad1XStyles)
	{
		textStyles = mathcad1XStyles;
	}
}
