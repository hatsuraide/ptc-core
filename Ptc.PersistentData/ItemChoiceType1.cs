using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50", IncludeInSchema = false)]
public enum ItemChoiceType1
{
	dateSaved,
	fileName,
	filePath,
	pageNumber
}
