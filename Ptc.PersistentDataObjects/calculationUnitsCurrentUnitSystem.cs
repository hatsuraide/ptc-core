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
public class calculationUnitsCurrentUnitSystem
{
	private unitSystemType nameField;

	[XmlAttribute]
	public unitSystemType name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}
}
