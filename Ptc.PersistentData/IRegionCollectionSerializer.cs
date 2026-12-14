using System.Collections.Generic;
using System.Xml;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

public interface IRegionCollectionSerializer
{
	string RootNodeName { get; }

	IEnumerable<IRegionType> Regions { get; set; }

	XmlElement Serialize(XmlDocument xmlContentDocument, bool useOverrides);

	void Deserialize(XmlElement regionCollectionXml, bool useOverrides);
}
