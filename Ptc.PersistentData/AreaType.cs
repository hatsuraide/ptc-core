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
public class AreaType : mathBoardType, IRegionCollectionType, IAreaType, IProtectableDataType
{
	private worksheetRegionType[] regionsField;

	private ProtectionDataType protectionDataField;

	private bool isCollapsedField;

	private bool isBorderVisibleField;

	private double areaHeightField;

	public static readonly Type TypeOfThis = typeof(AreaType);

	public const string XmlRootElementName = "Area";

	private static XmlSerializer _xmlSerializerDefault;

	private static XmlSerializer _xmlSerializerWithOverrides;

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

	[XmlElement(Order = 1)]
	public ProtectionDataType ProtectionData
	{
		get
		{
			return protectionDataField;
		}
		set
		{
			protectionDataField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(false)]
	public bool IsCollapsed
	{
		get
		{
			return isCollapsedField;
		}
		set
		{
			isCollapsedField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(true)]
	public bool IsBorderVisible
	{
		get
		{
			return isBorderVisibleField;
		}
		set
		{
			isBorderVisibleField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(0.0)]
	public double AreaHeight
	{
		get
		{
			return areaHeightField;
		}
		set
		{
			areaHeightField = value;
		}
	}

	[XmlIgnore]
	public bool Protect
	{
		get
		{
			if (ProtectionDataWrapper != null)
			{
				return ProtectionDataWrapper.HasPassword;
			}
			return false;
		}
	}

	[XmlIgnore]
	string IProtectableDataType.XmlRootElementName => "Area";

	[XmlIgnore]
	public override IEnumerable<IRegionType> Regions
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

	[XmlIgnore]
	public ProtectionData ProtectionDataWrapper
	{
		get
		{
			if (ProtectionData != null)
			{
				return new ProtectionData(ProtectionData);
			}
			return null;
		}
		set
		{
			ProtectionData = value?.GetProtectionPersistentData();
		}
	}

	public AreaType()
	{
		isCollapsedField = false;
		isBorderVisibleField = true;
		areaHeightField = 0.0;
	}

	public XmlSerializer GetXmlSerializer(bool useOverrides)
	{
		return GetXmlSerializerStatic(useOverrides);
	}

	private static XmlSerializer GetXmlSerializerStatic(bool useOverrides)
	{
		if (useOverrides)
		{
			return _xmlSerializerWithOverrides ?? (_xmlSerializerWithOverrides = worksheetRegionType.CreateSerializerWithOverrides(TypeOfThis, "Area"));
		}
		return _xmlSerializerDefault ?? (_xmlSerializerDefault = worksheetRegionType.CreateDefaultSerializer(TypeOfThis, "Area"));
	}
}
