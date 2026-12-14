using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Xml.Serialization;
using Ptc.PersistentData;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class solveBlockType : mathBoardType, IRegionCollectionType
{
	private solveBlockRegionType[] regionsField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("region", IsNullable = false)]
	public solveBlockRegionType[] regions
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

	[XmlIgnore]
	public override IEnumerable<IRegionType> Regions
	{
		get
		{
			return regions;
		}
		set
		{
			regions = value.Cast<solveBlockRegionType>().ToArray();
		}
	}
}
