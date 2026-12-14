using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[XmlInclude(typeof(xyPlotType))]
[XmlInclude(typeof(polarPlotType))]
[GeneratedCode("xsd", "4.8.3928.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class plotBaseType : IMC14AnnotationProvider
{
	private object titleField;

	private plotBaseTypeLegend legendField;

	private trace2DType[] tracesField;

	private SizeType graphsizeField;

	[XmlElement(Order = 0)]
	public object title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	[XmlElement(Order = 1)]
	public plotBaseTypeLegend legend
	{
		get
		{
			return legendField;
		}
		set
		{
			legendField = value;
		}
	}

	[XmlArray(Order = 2)]
	[XmlArrayItem("trace", IsNullable = false)]
	public trace2DType[] traces
	{
		get
		{
			return tracesField;
		}
		set
		{
			tracesField = value;
		}
	}

	[XmlElement("graph-size", Order = 3)]
	public SizeType graphsize
	{
		get
		{
			return graphsizeField;
		}
		set
		{
			graphsizeField = value;
		}
	}

	[XmlIgnore]
	public IEnumerable<string> MC14ConversionLossAnnotations => MC14ConversionLossAnnotationsLocal;

	[XmlIgnore]
	public List<string> MC14ConversionLossAnnotationsLocal { get; set; }
}
