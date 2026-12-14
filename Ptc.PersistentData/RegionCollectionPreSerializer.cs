using System.Collections.Generic;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

public abstract class RegionCollectionPreSerializer
{
	[XmlIgnore]
	public abstract IEnumerable<IRegionType> Regions { get; set; }

	public void PreSerialize()
	{
		if (Regions != null)
		{
			Regions.Each((IRegionType item) =>
			{
				item.PreSerialize();
			});
		}
	}
}
