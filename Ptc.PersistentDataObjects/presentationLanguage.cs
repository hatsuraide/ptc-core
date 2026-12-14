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
public class presentationLanguage
{
	private string mathField;

	private string uiField;

	[XmlAttribute(DataType = "language")]
	[DefaultValue("en")]
	public string math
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

	[XmlAttribute(DataType = "language")]
	[DefaultValue("en")]
	public string UI
	{
		get
		{
			return uiField;
		}
		set
		{
			uiField = value;
		}
	}

	public presentationLanguage()
	{
		mathField = "en";
		uiField = "en";
	}
}
