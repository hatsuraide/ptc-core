using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/presentation10")]
public enum presentationMathRenderingMathStyleFontweight
{
	Normal,
	Bold,
	DemiBold,
	ExtraBlack,
	ExtraBold,
	ExtraLight,
	Heavy,
	Light,
	Medium,
	Regular,
	SemiBold,
	Thin,
	UltraBlack,
	UltraBold,
	UltraLight
}
