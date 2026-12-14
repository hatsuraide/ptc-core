using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public enum dateSavedTemplate
{
	mm_dd_yyyy,
	mm_dd_yy,
	dd_mm_yyyy,
	dd_mm_yy,
	yyyy_mm_dd,
	System_Short,
	System_Long
}
