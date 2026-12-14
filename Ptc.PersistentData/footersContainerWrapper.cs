using System.Collections.Generic;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

public class footersContainerWrapper : IRegionCollectionType
{
	public const string RootNodeName = "footers";

	private readonly cachedWorksheetRegionType.footersContainer _container;

	public cachedWorksheetRegionType.footersContainer Container => _container;

	public footer Footer
	{
		get
		{
			footer footer2 = new footer();
			if (_container.footer?.regions != null)
			{
				footer2.regions = _container.footer.regions;
			}
			return footer2;
		}
		set
		{
			if (_container.footer == null)
			{
				_container.footer = new headerFooterRegions();
			}
			_container.footer.regions = value?.regions;
		}
	}

	public footer FirstPageFooter
	{
		get
		{
			footer footer2 = new footer();
			if (_container.firstPageFooter?.regions != null)
			{
				footer2.regions = _container.firstPageFooter.regions;
			}
			return footer2;
		}
		set
		{
			if (_container.firstPageFooter == null)
			{
				_container.firstPageFooter = new headerFooterRegions();
			}
			_container.firstPageFooter.regions = value?.regions;
		}
	}

	[XmlIgnore]
	public IEnumerable<IRegionType> Regions
	{
		get
		{
			return Footer.Regions;
		}
		set
		{
			Footer.Regions = value;
		}
	}

	public bool FooterConvertedFromMC14
	{
		get
		{
			if (_container.footer != null && _container.footer.convertedfromSpecified)
			{
				return _container.footer.convertedfrom == applicationVersionType.Mathcad14;
			}
			return false;
		}
	}

	public bool FirstPageFooterConvertedFromMC14
	{
		get
		{
			if (_container.firstPageFooter != null && _container.firstPageFooter.convertedfromSpecified)
			{
				return _container.firstPageFooter.convertedfrom == applicationVersionType.Mathcad14;
			}
			return false;
		}
	}

	public footersContainerWrapper()
	{
		_container = new cachedWorksheetRegionType.footersContainer
		{
			footer = new headerFooterRegions(),
			firstPageFooter = new headerFooterRegions()
		};
	}
}
