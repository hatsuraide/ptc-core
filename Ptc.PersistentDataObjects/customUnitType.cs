using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.8.4084.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10")]
public class customUnitType
{
	private string unitnameField;

	private string quantitynameField;

	[XmlAttribute("unit-name")]
	public string unitname
	{
		get
		{
			return unitnameField;
		}
		set
		{
			unitnameField = value;
		}
	}

	[XmlAttribute("quantity-name")]
	public string quantityname
	{
		get
		{
			return quantitynameField;
		}
		set
		{
			quantitynameField = value;
		}
	}
}
