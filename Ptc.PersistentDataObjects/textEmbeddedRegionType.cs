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
public class textEmbeddedRegionType : regionInTextBase
{
	private mathType mathField;

	private string[] mc14conversionlossannotationsField;

	[XmlElement(Order = 0)]
	public mathType math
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

	[XmlArray("mc14-conversion-loss-annotations", Order = 1)]
	[XmlArrayItem("annotation", IsNullable = false)]
	public override string[] mc14conversionlossannotations
	{
		get
		{
			return mc14conversionlossannotationsField;
		}
		set
		{
			mc14conversionlossannotationsField = value;
		}
	}

	[XmlIgnore]
	public override object Item
	{
		get
		{
			return math;
		}
		set
		{
			math = (mathType)value;
		}
	}
}
