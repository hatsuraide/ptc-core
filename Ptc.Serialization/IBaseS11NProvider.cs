using System.IO.Packaging;
using System.Xml;

namespace Ptc.Serialization;

public interface IBaseS11NProvider
{
	PackagePart PackagePart { get; }

	ISerializationHelper Helper { get; }

	XmlNamespaceManager NameSpaceManager { get; }

	XmlDocument XmlContentDocument { get; }

	bool UseOverrides { get; }
}
