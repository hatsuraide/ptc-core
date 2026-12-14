using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;
using Ptc.Xml;

namespace Ptc.PersistentData;

public abstract class RegionCollectionSerializer<TCollection> : RegionCollectionPreSerializer, IRegionCollectionSerializer where TCollection : class, IRegionCollectionType
{
	private static readonly Type _typeOfCollection = typeof(TCollection);

	private static XmlSerializer _worksheetXmlSerializerWithOverrides;

	private static XmlSerializer _worksheetXmlSerializerDefault;

	public abstract string RootNodeName { get; }

	public abstract TCollection RegionCollection { get; protected set; }

	public override IEnumerable<IRegionType> Regions
	{
		get
		{
			return RegionCollection.Regions;
		}
		set
		{
			RegionCollection.Regions = value;
		}
	}

	public XmlElement Serialize(XmlDocument xmlContentDocument, bool useOverrides)
	{
		PreSerialize();
		Regions = Regions.CollectAsList(AddProtectionIfNeeded);
		using (XmlNodeWriter xmlWriter = new XmlNodeWriter(xmlContentDocument))
		{
			GetXmlSerializer(useOverrides).Serialize(xmlWriter, RegionCollection);
		}
		if (xmlContentDocument.ChildNodes.Count == 1)
		{
			return xmlContentDocument.ChildNodes[0] as XmlElement;
		}
		return null;
	}

	private IRegionType AddProtectionIfNeeded(IRegionType item)
	{
		if (item.Item is IProtectableDataType { Protect: not false } protectableDataType)
		{
			item.Item = new ProtectedItemType
			{
				DataToProtect = protectableDataType,
				itemtype = protectableDataType.XmlRootElementName
			};
			item.PreSerialize();
		}
		return item;
	}

	public void Deserialize(XmlElement regionCollectionXml, bool useOverrides)
	{
		using XmlNodeReader xmlReader = new XmlNodeReader(regionCollectionXml);
		RegionCollection = GetXmlSerializer(useOverrides).Deserialize(xmlReader) as TCollection;
	}

	private XmlSerializer GetXmlSerializer(bool useOverrides)
	{
		if (useOverrides)
		{
			return _worksheetXmlSerializerWithOverrides ?? (_worksheetXmlSerializerWithOverrides = worksheetRegionType.CreateSerializerWithOverrides(_typeOfCollection, RootNodeName));
		}
		return _worksheetXmlSerializerDefault ?? (_worksheetXmlSerializerDefault = worksheetRegionType.CreateDefaultSerializer(_typeOfCollection, RootNodeName));
	}
}
