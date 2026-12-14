using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[XmlInclude(typeof(trace3DType))]
[XmlInclude(typeof(trace2DType))]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class traceBaseType
{
	private traceStyleType traceStyleField;

	private string numofpointsField;

	private int resultRefField;

	private bool resultRefFieldSpecified;

	[XmlElement(Order = 0)]
	public traceStyleType traceStyle
	{
		get
		{
			return traceStyleField;
		}
		set
		{
			traceStyleField = value;
		}
	}

	[XmlAttribute("num-of-points", DataType = "integer")]
	public string numofpoints
	{
		get
		{
			return numofpointsField;
		}
		set
		{
			numofpointsField = value;
		}
	}

	[XmlAttribute]
	public int resultRef
	{
		get
		{
			return resultRefField;
		}
		set
		{
			resultRefField = value;
		}
	}

	[XmlIgnore]
	public bool resultRefSpecified
	{
		get
		{
			return resultRefFieldSpecified;
		}
		set
		{
			resultRefFieldSpecified = value;
		}
	}
}
