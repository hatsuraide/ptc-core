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
public class axisGridType
{
	private axisGridTypeGridFrequency gridFrequencyField;

	private axisGridTypeGridLabels gridLabelsField;

	private axisGridTypeGridLines gridLinesField;

	private axisGridTypeTickMarks tickMarksField;

	[XmlElement(Order = 0)]
	public axisGridTypeGridFrequency gridFrequency
	{
		get
		{
			return gridFrequencyField;
		}
		set
		{
			gridFrequencyField = value;
		}
	}

	[XmlElement(Order = 1)]
	public axisGridTypeGridLabels gridLabels
	{
		get
		{
			return gridLabelsField;
		}
		set
		{
			gridLabelsField = value;
		}
	}

	[XmlElement(Order = 2)]
	public axisGridTypeGridLines gridLines
	{
		get
		{
			return gridLinesField;
		}
		set
		{
			gridLinesField = value;
		}
	}

	[XmlElement(Order = 3)]
	public axisGridTypeTickMarks tickMarks
	{
		get
		{
			return tickMarksField;
		}
		set
		{
			tickMarksField = value;
		}
	}
}
