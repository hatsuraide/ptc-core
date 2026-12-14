using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class worksheetRegionTypeSpectable : IMC14AnnotationProvider, ICalculationHideable
{
	private mathType[] mathField;

	private bool disablecalcField;

	[XmlIgnore]
	public IEnumerable<string> MC14ConversionLossAnnotations => MC14ConversionLossAnnotationsLocal;

	[XmlIgnore]
	public List<string> MC14ConversionLossAnnotationsLocal { get; set; }

	public bool IsCalculationDisabled => disablecalc;

	[XmlElement("math", Order = 0)]
	public mathType[] math
	{
		get
		{
			return mathField;
		}
		set
		{
			mathField = value;
		}
	}

	[XmlAttribute("disable-calc")]
	[DefaultValue(false)]
	public bool disablecalc
	{
		get
		{
			return disablecalcField;
		}
		set
		{
			disablecalcField = value;
		}
	}

	public worksheetRegionTypeSpectable()
	{
		disablecalcField = false;
	}
}
