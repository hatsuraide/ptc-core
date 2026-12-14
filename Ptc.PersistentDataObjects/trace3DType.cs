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
public class trace3DType : traceBaseType
{
	private string surfaceFillField;

	[XmlAttribute]
	public string SurfaceFill
	{
		get
		{
			return surfaceFillField;
		}
		set
		{
			surfaceFillField = value;
		}
	}
}
