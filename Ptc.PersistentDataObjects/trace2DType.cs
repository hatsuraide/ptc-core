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
public class trace2DType : traceBaseType
{
	private string traceLabelField;

	[XmlElement(Order = 0)]
	public string traceLabel
	{
		get
		{
			return traceLabelField;
		}
		set
		{
			traceLabelField = value;
		}
	}
}
