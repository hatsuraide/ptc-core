using Ptc.Serialization;

namespace Ptc.PersistentDataObjects;

public interface IRegionInTextType : IRegionType, IS11NConsumer, IHasS11NProvider, IS11NProvider, IBaseS11NProvider, IHasPreSerialize
{
	string textcaretposition { get; set; }
}
