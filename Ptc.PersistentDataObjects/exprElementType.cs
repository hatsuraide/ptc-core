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
[XmlType(Namespace = "http://schemas.mathsoft.com/math50")]
public class exprElementType
{
	private string expridField;

	[XmlAttribute("expr-id", DataType = "nonNegativeInteger")]
	public string exprid
	{
		get
		{
			return expridField;
		}
		set
		{
			expridField = value;
		}
	}
}
