using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public enum OleComponentSectionVisibility
{
	Visible,
	Collapsed
}
