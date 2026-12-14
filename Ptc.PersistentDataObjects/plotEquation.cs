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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class plotEquation
{
	private mathType[] mathField;

	private mathFormattingType formattingOverrideField;

	[XmlElement("math", Order = 0)]
	public mathType[] math
	{
		get
		{
			return mathField;
		}
		set
		{
			mathField = value;
		}
	}

	[XmlElement(Order = 1)]
	public mathFormattingType formattingOverride
	{
		get
		{
			return formattingOverrideField;
		}
		set
		{
			formattingOverrideField = value;
		}
	}
}
