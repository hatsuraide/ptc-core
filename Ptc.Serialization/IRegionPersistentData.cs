using System;
using System.Collections.Generic;
using System.Windows;
using Ptc.PersistentDataObjects;

namespace Ptc.Serialization;

public interface IRegionPersistentData : IS11NConsumer, IHasS11NProvider, IDeS11NConsumer, IVisitableFunc<IVisitor, object>
{
	UIElement Control { get; }

	Point Location { get; set; }

	IList<IRegionPersistentData> Children { set; }

	Exception DeserializationException { set; }

	IEnumerable<Exception> AllDeserializationExceptions { get; }

	bool HasDeserializationErrors { get; }

	IRegionType RegionData { get; }

	void Deserialize(IRegionType regionData);

	void DeserializeEpilog();
}
