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
public class unitedValue : exprElementType
{
	private real realField;

	private imag imagField;

	private complex complexField;

	private str strField;

	private unitMonomial unitMonomialField;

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

	[XmlElement(Order = 2)]
	public complex complex
	{
		get
		{
			return complexField;
		}
		set
		{
			complexField = value;
		}
	}

	[XmlElement(Order = 3)]
	public str str
	{
		get
		{
			return strField;
		}
		set
		{
			strField = value;
		}
	}

	[XmlElement(Namespace = "http://schemas.mathsoft.com/units10", Order = 4)]
	public unitMonomial unitMonomial
	{
		get
		{
			return unitMonomialField;
		}
		set
		{
			unitMonomialField = value;
		}
	}
}
