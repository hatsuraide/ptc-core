using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[XmlType(Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10")]
public enum unitSystemType
{
	si,
	mks,
	cgs,
	us,
	none,
	custom
}
