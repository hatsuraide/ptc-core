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
public class calculationUnitsCustomUnitSystem
{
	private calculationUnitsCustomUnitSystemBaseUnits baseUnitsField;

	private calculationUnitsCustomUnitSystemDerivedUnits derivedUnitsField;

	private unitSystemType baseunitsystemField;

	[XmlElement(Order = 0)]
	public calculationUnitsCustomUnitSystemBaseUnits baseUnits
	{
		get
		{
			return baseUnitsField;
		}
		set
		{
			baseUnitsField = value;
		}
	}

	[XmlElement(Order = 1)]
	public calculationUnitsCustomUnitSystemDerivedUnits derivedUnits
	{
		get
		{
			return derivedUnitsField;
		}
		set
		{
			derivedUnitsField = value;
		}
	}

	[XmlAttribute("base-unit-system")]
	public unitSystemType baseunitsystem
	{
		get
		{
			return baseunitsystemField;
		}
		set
		{
			baseunitsystemField = value;
		}
	}
}
