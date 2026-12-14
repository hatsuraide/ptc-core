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
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class cachedWorksheetType : IRegionCollectionType
{
	private cachedWorksheetRegionType[] regionsField;

	private calculation calculationField;

	public const string RootNodeName = "cachedWorksheet";

	[XmlArray(Order = 0)]
	[XmlArrayItem("region", IsNullable = false)]
	public cachedWorksheetRegionType[] regions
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

	[XmlElement(Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10", Order = 1)]
	public calculation calculation
	{
		get
		{
			return calculationField;
		}
		set
		{
			calculationField = value;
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
			regions = value.Cast<cachedWorksheetRegionType>().ToArray();
		}
	}
}
