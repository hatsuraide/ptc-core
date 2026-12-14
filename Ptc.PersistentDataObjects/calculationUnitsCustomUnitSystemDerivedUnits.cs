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
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10")]
public class calculationUnitsCustomUnitSystemDerivedUnits
{
	private customUnitType[] unitField;

	[XmlElement("unit", Order = 0)]
	public customUnitType[] unit
	{
		get
		{
			return unitField;
		}
		set
		{
			unitField = value;
		}
	}
}
