using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

[Serializable]
[XmlInclude(typeof(chartComponentType))]
[XmlInclude(typeof(excelComponentType))]
[XmlInclude(typeof(solveBlockType))]
[XmlInclude(typeof(AreaType))]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public abstract class mathBoardType : RegionCollectionPreSerializer, IHasPreSerialize, ICalculationHideable
{
	private bool disablecalcField;

	[XmlAttribute("disable-calc")]
	[DefaultValue(false)]
	public bool disablecalc
	{
		get
		{
			return disablecalcField;
		}
		set
		{
			disablecalcField = value;
		}
	}

	[XmlIgnore]
	public bool IsCalculationDisabled
	{
		get
		{
			return disablecalc;
		}
		set
		{
			disablecalc = value;
		}
	}
}
