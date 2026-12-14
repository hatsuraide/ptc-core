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
public class Trace2dResultTypeDataResultPoints
{
	private DataVectorsType dataVectorsField;

	[XmlElement(Order = 0)]
	public DataVectorsType DataVectors
	{
		get
		{
			return dataVectorsField;
		}
		set
		{
			dataVectorsField = value;
		}
	}
}
