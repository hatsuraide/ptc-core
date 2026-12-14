using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

public class footer : headerFooterRegions, IRegionCollectionType
{
	public const string RootNodeName = "footer";

	[XmlIgnore]
	public IEnumerable<IRegionType> Regions
	{
		get
		{
			return regions;
		}
		set
		{
			regions = value.Cast<headerFooterRegionType>().ToArray();
		}
	}

	public bool FooterConvertedFromMC14
	{
		get
		{
			if (convertedfromSpecified)
			{
				return convertedfrom == applicationVersionType.Mathcad14;
			}
			return false;
		}
	}
}
