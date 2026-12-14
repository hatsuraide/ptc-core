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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class worksheetRegionTypeRendering
{
	private worksheetRegionTypeRenderingElementimagemap elementimagemapField;

	private string itemidrefField;

	[XmlElement("element-image-map", Order = 0)]
	public worksheetRegionTypeRenderingElementimagemap elementimagemap
	{
		get
		{
			return elementimagemapField;
		}
		set
		{
			elementimagemapField = value;
		}
	}

	[XmlAttribute("item-idref", DataType = "nonNegativeInteger")]
	public string itemidref
	{
		get
		{
			return itemidrefField;
		}
		set
		{
			itemidrefField = value;
		}
	}
}
