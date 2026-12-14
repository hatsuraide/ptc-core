using System.Collections.Generic;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

public interface IRegionCollectionType
{
	IEnumerable<IRegionType> Regions { get; set; }
}
