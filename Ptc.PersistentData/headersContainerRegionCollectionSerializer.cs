using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;
using Ptc.Xml;

namespace Ptc.PersistentData;

public class headersContainerRegionCollectionSerializer : IRegionCollectionSerializer
{
	private headersContainerWrapper _containerWrapper;

	private static XmlSerializer _xmlSerializerWithOverrides;

	private static XmlSerializer _xmlSerializerDefault;

	public string RootNodeName => "headers";

	public headersContainerWrapper ContainerWrapper
	{
		get
		{
			return _containerWrapper ?? (_containerWrapper = new headersContainerWrapper());
		}
		set
		{
			_containerWrapper = value;
		}
	}

	public IEnumerable<IRegionType> Regions
	{
		get
		{
			return ContainerWrapper.Regions;
		}
		set
		{
			ContainerWrapper.Regions = value;
		}
	}

	public XmlElement Serialize(XmlDocument xmlContentDocument, bool useOverrides)
	{
		ContainerWrapper.Header.Regions?.Each((IRegionType item) =>
		{
			item?.PreSerialize();
		});
		ContainerWrapper.FirstPageHeader.Regions?.Each((IRegionType item) =>
		{
			item?.PreSerialize();
		});
		using (XmlNodeWriter xmlWriter = new XmlNodeWriter(xmlContentDocument))
		{
			GetXmlSerializer(useOverrides).Serialize(xmlWriter, ContainerWrapper.Container);
		}
		if (xmlContentDocument.ChildNodes.Count == 1)
		{
			return xmlContentDocument.ChildNodes[0] as XmlElement;
		}
		return null;
	}

	public void Deserialize(XmlElement regionCollectionXml, bool useOverrides)
	{
		using XmlNodeReader xmlReader = new XmlNodeReader(regionCollectionXml);
		if (GetXmlSerializer(useOverrides).Deserialize(xmlReader) is cachedWorksheetRegionType.headersContainer headersContainer)
		{
			_containerWrapper = new headersContainerWrapper();
			if (headersContainer.header != null)
			{
				header header2 = new header();
				header2.regions = headersContainer.header.regions;
				_containerWrapper.Header = header2;
			}
			if (headersContainer.firstPageHeader != null)
			{
				header header3 = new header();
				header3.regions = headersContainer.firstPageHeader.regions;
				_containerWrapper.FirstPageHeader = header3;
			}
		}
	}

	private XmlSerializer GetXmlSerializer(bool useOverrides)
	{
		if (useOverrides)
		{
			return _xmlSerializerWithOverrides ?? (_xmlSerializerWithOverrides = worksheetRegionType.CreateSerializerWithOverrides(typeof(cachedWorksheetRegionType.headersContainer), RootNodeName));
		}
		return _xmlSerializerDefault ?? (_xmlSerializerDefault = worksheetRegionType.CreateDefaultSerializer(typeof(cachedWorksheetRegionType.headersContainer), RootNodeName));
	}
}
