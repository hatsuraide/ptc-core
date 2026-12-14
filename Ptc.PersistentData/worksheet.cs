using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
[XmlRoot(Namespace = "http://schemas.mathsoft.com/worksheet50", IsNullable = false)]
public class worksheet : IRegionCollectionType
{
	private worksheetRegionType[] regionsField;

	private applicationVersionType convertedfromField;

	private bool convertedfromFieldSpecified;

	private worksheetMessageIdType msgIdField;

	public const string RootNodeName = "worksheet";

	[XmlArray(Order = 0)]
	[XmlArrayItem("region", IsNullable = false)]
	public worksheetRegionType[] regions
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

	[XmlAttribute("msg-id")]
	public worksheetMessageIdType msgId
	{
		get
		{
			return msgIdField;
		}
		set
		{
			msgIdField = value;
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

	[XmlIgnore]
	public IEnumerable<IRegionType> Regions
	{
		get
		{
			return regions;
		}
		set
		{
			regions = value.Cast<worksheetRegionType>().ToArray();
		}
	}

	public bool WorksheetConvertedFromMC14
	{
		get
		{
			if (convertedfromFieldSpecified)
			{
				return convertedfrom == applicationVersionType.Mathcad14;
			}
			return false;
		}
	}

	public worksheetMessageIdType MsgId => msgId;
}
