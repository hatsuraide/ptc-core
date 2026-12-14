using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class headerFooterRegionType : regionInWhiteboardBase
{
	private object itemField;

	private string[] mc14conversionlossannotationsField;

	[XmlElement("oleObject", typeof(oleObjectRegionType), Order = 0)]
	[XmlElement("chartComponent", typeof(chartComponentType), Order = 0)]
	[XmlElement("excelComponent", typeof(excelComponentType), Order = 0)]
	[XmlElement("fieldText", typeof(fieldType), Order = 0)]
	[XmlElement("math", typeof(mathType), Order = 0)]
	[XmlElement("picture", typeof(pictureType), Order = 0)]
	[XmlElement("spec-table", typeof(worksheetRegionTypeSpectable), Order = 0)]
	[XmlElement("text", typeof(textType), Order = 0)]
	public override object Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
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
}
