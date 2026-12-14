using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;
using Ptc.Xml;

namespace Ptc.PersistentData;

public class footersContainerRegionCollectionSerializer : IRegionCollectionSerializer
{
	private footersContainerWrapper _containerWrapper;

	private static XmlSerializer _xmlSerializerWithOverrides;

	private static XmlSerializer _xmlSerializerDefault;

	public string RootNodeName => "footers";

	public footersContainerWrapper ContainerWrapper
	{
		get
		{
			return _containerWrapper ?? (_containerWrapper = new footersContainerWrapper());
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
		ContainerWrapper.Footer.Regions?.Each((IRegionType item) =>
		{
			item?.PreSerialize();
		});
		ContainerWrapper.FirstPageFooter.Regions?.Each((IRegionType item) =>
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
		if (GetXmlSerializer(useOverrides).Deserialize(xmlReader) is cachedWorksheetRegionType.footersContainer footersContainer)
		{
			_containerWrapper = new footersContainerWrapper();
			if (footersContainer.footer != null)
			{
				footer footer2 = new footer();
				footer2.regions = footersContainer.footer.regions;
				_containerWrapper.Footer = footer2;
			}
			if (footersContainer.firstPageFooter != null)
			{
				footer footer3 = new footer();
				footer3.regions = footersContainer.firstPageFooter.regions;
				_containerWrapper.FirstPageFooter = footer3;
			}
		}
	}

	private XmlSerializer GetXmlSerializer(bool useOverrides)
	{
		if (useOverrides)
		{
			return _xmlSerializerWithOverrides ?? (_xmlSerializerWithOverrides = worksheetRegionType.CreateSerializerWithOverrides(typeof(cachedWorksheetRegionType.footersContainer), RootNodeName));
		}
		return _xmlSerializerDefault ?? (_xmlSerializerDefault = worksheetRegionType.CreateDefaultSerializer(typeof(cachedWorksheetRegionType.footersContainer), RootNodeName));
	}
}
