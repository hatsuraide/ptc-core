using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
[XmlRoot("header", Namespace = "http://schemas.mathsoft.com/worksheet50", IsNullable = false)]
public class headerFooterRegions
{
	private headerFooterRegionType[] regionsField;

	private applicationVersionType convertedfromField;

	private bool convertedfromFieldSpecified;

	[XmlArray(Order = 0)]
	[XmlArrayItem("region", IsNullable = false)]
	public headerFooterRegionType[] regions
	{
		get
		{
			return regionsField;
		}
		set
		{
			regionsField = value;
		}
	}

	[XmlAttribute("converted-from")]
	public applicationVersionType convertedfrom
	{
		get
		{
			return convertedfromField;
		}
		set
		{
			convertedfromField = value;
		}
	}

	[XmlIgnore]
	public bool convertedfromSpecified
	{
		get
		{
			return convertedfromFieldSpecified;
		}
		set
		{
			convertedfromFieldSpecified = value;
		}
	}
}
