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
public class Trace2dResultTypeData
{
	private Trace2dResultTypeDataRangePoints rangePointsField;

	private Trace2dResultTypeDataResultPoints resultPointsField;

	[XmlElement(Order = 0)]
	public Trace2dResultTypeDataRangePoints RangePoints
	{
		get
		{
			return rangePointsField;
		}
		set
		{
			rangePointsField = value;
		}
	}

	[XmlElement(Order = 1)]
	public Trace2dResultTypeDataResultPoints ResultPoints
	{
		get
		{
			return resultPointsField;
		}
		set
		{
			resultPointsField = value;
		}
	}
}
