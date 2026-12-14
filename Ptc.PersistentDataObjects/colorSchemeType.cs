using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public enum colorSchemeType
{
	none,
	rainbow,
	grayscale,
	gamma,
	topographical,
	blue,
	red,
	green
}
