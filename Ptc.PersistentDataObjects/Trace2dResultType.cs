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
public class Trace2dResultType
{
	private AxisInfoType rangeInfoField;

	private AxisInfoType resultInfoField;

	private Trace2dResultTypeData dataField;

	private TraceResultTypeEnum traceTypeField;

	[XmlElement(Order = 0)]
	public AxisInfoType RangeInfo
	{
		get
		{
			return rangeInfoField;
		}
		set
		{
			rangeInfoField = value;
		}
	}

	[XmlElement(Order = 1)]
	public AxisInfoType ResultInfo
	{
		get
		{
			return resultInfoField;
		}
		set
		{
			resultInfoField = value;
		}
	}

	[XmlElement(Order = 2)]
	public Trace2dResultTypeData Data
	{
		get
		{
			return dataField;
		}
		set
		{
			dataField = value;
		}
	}

	[XmlAttribute]
	public TraceResultTypeEnum TraceType
	{
		get
		{
			return traceTypeField;
		}
		set
		{
			traceTypeField = value;
		}
	}
}
