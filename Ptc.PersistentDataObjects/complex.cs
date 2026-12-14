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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/math50")]
public class complex : exprElementType
{
	private real realField;

	private imag imagField;

	[XmlElement(Order = 0)]
	public real real
	{
		get
		{
			return realField;
		}
		set
		{
			realField = value;
		}
	}

	[XmlElement(Order = 1)]
	public imag imag
	{
		get
		{
			return imagField;
		}
		set
		{
			imagField = value;
		}
	}
}
