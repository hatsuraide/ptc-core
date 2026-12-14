using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;

namespace Ptc.IO;

public interface IPackageOperationsProvider
{
	CompressionOption CompressionLevel { get; set; }

	Package GetPackageForRead(string packageName);

	Package GetPackageForWrite(string packageName);

	Package GetPackageForWrite(FileStream stream);

	PackagePart GetMainPartFromPackage(Package package);

	PackagePart GetHeaderPartFromPackage(Package package);

	PackagePart GetFooterPartFromPackage(Package package);

	PackagePart GetHeadersContainerPartFromPackage(Package package);

	PackagePart GetFootersContainerPartFromPackage(Package package);

	PackagePart GetCoreMetadataPartFromPackage(Package package);

	PackagePart GetSinglePartByRelationshipType(Package package, string relationshipType);

	PackagePart GetSinglePartByRelationshipType(PackagePart part, string relationshipType);

	PackagePart AddMainPartToPackage(Package package);

	PackagePart AddHeaderPartToPackage(Package package);

	PackagePart AddFooterPartToPackage(Package package);

	PackagePart AddHeadersContainerPartToPackage(Package package);

	PackagePart AddFootersContainerPartToPackage(Package package);

	PackagePart AddCoreMetadataPartToPackage(Package package);

	PackagePart AddPartToPackage(Package package, string uri, string contentType);

	PackagePart GetSinglePartByContentType(Package package, string contentType);

	List<PackagePart> GetPartsByContentType(Package package, string contentType);

	int CountPartsByContentType(Package package, string contentType);

	void DeletePartFromPackage(Package package, string URI);
}
