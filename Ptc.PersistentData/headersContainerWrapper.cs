using System.Collections.Generic;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

public class headersContainerWrapper : IRegionCollectionType
{
	public const string RootNodeName = "headers";

	private readonly cachedWorksheetRegionType.headersContainer _container;

	public cachedWorksheetRegionType.headersContainer Container => _container;

	public header Header
	{
		get
		{
			header header2 = new header();
			if (_container.header?.regions != null)
			{
				header2.regions = _container.header.regions;
			}
			return header2;
		}
		set
		{
			if (_container.header == null)
			{
				_container.header = new headerFooterRegions();
			}
			_container.header.regions = value?.regions;
		}
	}

	public header FirstPageHeader
	{
		get
		{
			header header2 = new header();
			if (_container.firstPageHeader?.regions != null)
			{
				header2.regions = _container.firstPageHeader.regions;
			}
			return header2;
		}
		set
		{
			if (_container.firstPageHeader == null)
			{
				_container.firstPageHeader = new headerFooterRegions();
			}
			_container.firstPageHeader.regions = value?.regions;
		}
	}

	[XmlIgnore]
	public IEnumerable<IRegionType> Regions
	{
		get
		{
			return Header.Regions;
		}
		set
		{
			Header.Regions = value;
		}
	}

	public bool HeaderConvertedFromMC14
	{
		get
		{
			if (_container.header != null && _container.header.convertedfromSpecified)
			{
				return _container.header.convertedfrom == applicationVersionType.Mathcad14;
			}
			return false;
		}
	}

	public bool FirstPageHeaderConvertedFromMC14
	{
		get
		{
			if (_container.firstPageHeader != null && _container.firstPageHeader.convertedfromSpecified)
			{
				return _container.firstPageHeader.convertedfrom == applicationVersionType.Mathcad14;
			}
			return false;
		}
	}

	public headersContainerWrapper()
	{
		_container = new cachedWorksheetRegionType.headersContainer
		{
			header = new headerFooterRegions(),
			firstPageHeader = new headerFooterRegions()
		};
	}
}
