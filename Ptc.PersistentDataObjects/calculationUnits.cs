using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10")]
public class calculationUnits
{
	private calculationUnitsCurrentUnitSystem currentUnitSystemField;

	private calculationUnitsCustomUnitSystem customUnitSystemField;

	[XmlElement(Order = 0)]
	public calculationUnitsCustomUnitSystem customUnitSystem
	{
		get
		{
			return customUnitSystemField;
		}
		set
		{
			customUnitSystemField = value;
		}
	}

	[XmlElement(Order = 1)]
	public calculationUnitsCurrentUnitSystem currentUnitSystem
	{
		get
		{
			return currentUnitSystemField;
		}
		set
		{
			currentUnitSystemField = value;
		}
	}
}
