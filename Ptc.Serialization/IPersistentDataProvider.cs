using System.Collections.Generic;

namespace Ptc.Serialization;

public interface IPersistentDataProvider
{
	IList<IRegionPersistentData> SetRegionPersistentData(IDeS11NProvider d11NProvider, object data);

	object GetRegionPersistentData(IS11NProvider s11NProvider);
}
