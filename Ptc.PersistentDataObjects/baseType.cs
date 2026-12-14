using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[XmlType(Namespace = "http://schemas.mathsoft.com/math50")]
public enum baseType
{
	[XmlEnum("2")]
	Item2,
	[XmlEnum("8")]
	Item8,
	[XmlEnum("10")]
	Item10,
	[XmlEnum("16")]
	Item16
}
