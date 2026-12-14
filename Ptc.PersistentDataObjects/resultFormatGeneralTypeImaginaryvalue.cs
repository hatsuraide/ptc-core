using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public enum resultFormatGeneralTypeImaginaryvalue
{
	i,
	j,
	polarRadians,
	polarPiRadians,
	polarDegrees
}
