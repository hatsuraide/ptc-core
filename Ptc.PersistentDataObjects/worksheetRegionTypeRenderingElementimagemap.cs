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
public class worksheetRegionTypeRenderingElementimagemap
{
	private worksheetRegionTypeRenderingElementimagemapBox[] boxField;

	[XmlElement("box", Order = 0)]
	public worksheetRegionTypeRenderingElementimagemapBox[] box
	{
		get
		{
			return boxField;
		}
		set
		{
			boxField = value;
		}
	}
}
