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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class resultFormatTypeUnit
{
	private bool formatunitsField;

	private bool simplifyunitsField;

	private bool fractionalunitexponentField;

	[XmlAttribute("format-units")]
	[DefaultValue(true)]
	public bool formatunits
	{
		get
		{
			return formatunitsField;
		}
		set
		{
			formatunitsField = value;
		}
	}

	[XmlAttribute("simplify-units")]
	[DefaultValue(true)]
	public bool simplifyunits
	{
		get
		{
			return simplifyunitsField;
		}
		set
		{
			simplifyunitsField = value;
		}
	}

	[XmlAttribute("fractional-unit-exponent")]
	[DefaultValue(false)]
	public bool fractionalunitexponent
	{
		get
		{
			return fractionalunitexponentField;
		}
		set
		{
			fractionalunitexponentField = value;
		}
	}

	public resultFormatTypeUnit()
	{
		formatunitsField = true;
		simplifyunitsField = true;
		fractionalunitexponentField = false;
	}
}
