using System.Windows;
using Ptc.Serialization;

namespace Ptc.PersistentDataObjects;

public interface IRegionInWhiteboardType : IRegionType, IS11NConsumer, IHasS11NProvider, IS11NProvider, IBaseS11NProvider, IHasPreSerialize
{
	double top { get; set; }

	double left { get; set; }

	Point Location { get; set; }
}
