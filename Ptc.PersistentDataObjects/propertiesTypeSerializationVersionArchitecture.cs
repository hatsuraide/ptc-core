using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/extended-properties")]
public enum propertiesTypeSerializationVersionArchitecture
{
	x86,
	x64
}
