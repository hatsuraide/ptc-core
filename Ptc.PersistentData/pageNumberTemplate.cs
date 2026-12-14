using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public enum pageNumberTemplate
{
	[XmlEnum("@PageNo")]
	PageNo,
	[XmlEnum("Page_@PageNo")]
	Page_PageNo,
	[XmlEnum("p._@PageNo")]
	p_PageNo,
	[XmlEnum("@PageNo_of_@PagesTotal")]
	PageNo_of_PagesTotal,
	[XmlEnum("Page_@PageNo_of_@PagesTotal")]
	Page_PageNo_of_PagesTotal,
	[XmlEnum("-_@PageNo_-")]
	_PageNo_,
	[XmlEnum("(@PageNo)")]
	PageNo1,
	[XmlEnum("@PageNo_(@PagesTotal)")]
	PageNo_PagesTotal
}
