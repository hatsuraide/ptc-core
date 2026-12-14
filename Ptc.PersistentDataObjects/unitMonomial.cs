using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/units10")]
public class unitMonomial
{
	private unitMonomialUnitReference[] unitReferenceField;

	private string systemField;

	[XmlElement("unitReference", Order = 0)]
	public unitMonomialUnitReference[] unitReference
	{
		get
		{
			return unitReferenceField;
		}
		set
		{
			unitReferenceField = value;
		}
	}

	[XmlAttribute]
	public string system
	{
		get
		{
			return systemField;
		}
		set
		{
			systemField = value;
		}
	}
}
