using System;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public enum worksheetMessageIdType
{
	NoMessage,
	ScriptableWarning
}
