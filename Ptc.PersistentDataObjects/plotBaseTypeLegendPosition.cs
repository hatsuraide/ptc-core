using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public enum plotBaseTypeLegendPosition
{
	[XmlEnum("top-left")]
	topleft,
	[XmlEnum("top-right")]
	topright,
	[XmlEnum("bottom-left")]
	bottomleft,
	[XmlEnum("bottom-right")]
	bottomright,
	below
}
