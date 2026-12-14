using System.Xml.Serialization;

namespace Ptc.PersistentData;

public interface IProtectableDataType
{
	bool Protect { get; }

	string XmlRootElementName { get; }

	XmlSerializer GetXmlSerializer(bool useOverrides);
}
