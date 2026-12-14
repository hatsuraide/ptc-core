using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.6.1055.0")]
[XmlType(Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10")]
public enum SymbolicEngineType
{
	mupad,
	axiom,
	unset
}
