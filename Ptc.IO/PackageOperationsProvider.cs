using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Windows.Media.Imaging;
using JetBrains.Annotations;
using Ptc.Wpf;

namespace Ptc.IO;

public class PackageOperationsProvider : IPackageOperationsProvider
{
	private const string MainPartContentType = "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.main+xml";

	private const string CoreMetadataContentType = "application/vnd.openxmlformats-package.core-properties+xml";

	private const string MainPartRelashinshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument";

	private const string CoreMetadataRelashinshipType = "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties";

	private const string PackageMediaPath = "/mathcad/media/";

	private const string ImagePathFormat = "/mathcad/media/{0}.{1}";

	public const string IncludeRelationshipUri = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/include";

	public const string ImageRelationshipUri = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image";

	public const string ExcelRelationshipUri = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/excel";

	public const string OleRelationshipUri = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/oleObject";

	public const string ChartRelationshipUri = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/chart";

	public const string FlowDocumentRelationshipUri = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/flowDocument";

	public const string ProtectedRegionRelationshipUri = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/ProtectedData";

	public static IPackageOperationsProvider Instance = new PackageOperationsProvider();

	private static readonly Uri _worksheet = new Uri("/mathcad/worksheet.xml", UriKind.Relative);

	private static readonly Uri _header = new Uri("/mathcad/header.xml", UriKind.Relative);

	private static readonly Uri _footer = new Uri("/mathcad/footer.xml", UriKind.Relative);

	private static readonly Uri _headersContainer = new Uri("/mathcad/headers.xml", UriKind.Relative);

	private static readonly Uri _footersContainer = new Uri("/mathcad/footers.xml", UriKind.Relative);

	public const string OleMimeType = "application/vnd.openxmlformats-officedocument.oleObject";

	public const string ProtectedMimeType = "application/octet-stream";

	public const string IntegrationType = "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.integration+xml";

	public const string ApplicationPropertiesType = "application/mathcad.extended-properties+xml";

	public const string CalculationType = "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.settings.calculation+xml";

	public const string PresentationType = "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.settings.presentation+xml";

	public const string ResultType = "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.result+xml";

	private const string ImageTypePrefix = "image/";

	private readonly string[] _compressedTypes = new string[9] { "application/vnd.openxmlformats-officedocument.oleObject", "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.integration+xml", "application/mathcad.extended-properties+xml", "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.settings.calculation+xml", "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.settings.presentation+xml", "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.result+xml", "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.main+xml", "application/vnd.openxmlformats-package.core-properties+xml", "application/octet-stream" };

	public CompressionOption CompressionLevel { get; set; }

	private PackageOperationsProvider()
	{
	}

	public Package GetPackageForWrite(string packageName)
	{
		return Package.Open(packageName, FileMode.Create);
	}

	public Package GetPackageForWrite(FileStream stream)
	{
		return Package.Open(stream, FileMode.Create);
	}

	public Package GetPackageForRead(string packageName)
	{
		return Package.Open(packageName, FileMode.Open, FileAccess.Read, FileShare.Read);
	}

	public PackagePart GetMainPartFromPackage(Package package)
	{
		return package.GetPart(_worksheet);
	}

	public PackagePart GetHeaderPartFromPackage(Package package)
	{
		return GetPartIfExists(package, _header);
	}

	public PackagePart GetFooterPartFromPackage(Package package)
	{
		return GetPartIfExists(package, _footer);
	}

	public PackagePart GetHeadersContainerPartFromPackage(Package package)
	{
		return GetPartIfExists(package, _headersContainer);
	}

	public PackagePart GetFootersContainerPartFromPackage(Package package)
	{
		return GetPartIfExists(package, _footersContainer);
	}

	private static PackagePart GetPartIfExists(Package package, Uri partName)
	{
		try
		{
			if (package.PartExists(partName))
			{
				return package.GetPart(partName);
			}
		}
		catch (Exception ex)
		{
			DebugTools.DevAssert(false, ex.Message);
		}
		return null;
	}

	public PackagePart GetCoreMetadataPartFromPackage(Package package)
	{
		return GetSinglePartByRelationshipType(package, "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties");
	}

	public PackagePart GetSinglePartByRelationshipType(PackagePart sourcePart, string relationshipType)
	{
		Uri uriForFirstRelashionshipInCollection = GetUriForFirstRelashionshipInCollection(sourcePart.GetRelationshipsByType(relationshipType));
		if (uriForFirstRelashionshipInCollection == null)
		{
			throw new Exception($"Part doesn't contain relationship of type {relationshipType}");
		}
		if (!sourcePart.Package.PartExists(uriForFirstRelashionshipInCollection))
		{
			throw new Exception($"Part doesn't contain part by URI {uriForFirstRelashionshipInCollection.OriginalString}");
		}
		return sourcePart.Package.GetPart(uriForFirstRelashionshipInCollection);
	}

	private static Uri GetUriForFirstRelashionshipInCollection(IEnumerable<PackageRelationship> relshipCollection)
	{
		IEnumerator<PackageRelationship> enumerator = relshipCollection.GetEnumerator();
		enumerator.MoveNext();
		return enumerator.Current?.TargetUri;
	}

	public PackagePart GetSinglePartByRelationshipType(Package package, string relationshipType)
	{
		Uri uriForFirstRelashionshipInCollection = GetUriForFirstRelashionshipInCollection(package.GetRelationshipsByType(relationshipType));
		if (uriForFirstRelashionshipInCollection == null)
		{
			throw new Exception($"Package doesn't contain relationship of type {relationshipType}");
		}
		if (!package.PartExists(uriForFirstRelashionshipInCollection))
		{
			throw new Exception($"Package doesn't contain part by URI {uriForFirstRelashionshipInCollection.OriginalString}");
		}
		return package.GetPart(uriForFirstRelashionshipInCollection);
	}

	public PackagePart GetSinglePartByContentType(Package package, string contentType)
	{
		return package.GetParts().FirstOrDefault((PackagePart part) => part.ContentType == contentType);
	}

	public List<PackagePart> GetPartsByContentType(Package package, string contentType)
	{
		return (from part in package.GetParts()
			where part.ContentType == contentType
			select part).ToList();
	}

	public int CountPartsByContentType(Package package, string contentType)
	{
		return package.GetParts().Count((PackagePart part) => part.ContentType == contentType);
	}

	private PackagePart AddWorksheetPartToPackage(Package package, Uri uri)
	{
		PackagePart result = CreatePackagePart(package, uri, "application/vnd.openxmlformats-officedocument.mathprocessingml.mathcad.main+xml");
		package.CreateRelationship(uri, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument");
		return result;
	}

	private PackagePart CreatePackagePart(Package package, Uri uri, string contentType)
	{
		return package.CreatePart(uri, contentType, IsTypeToCompress(contentType) ? CompressionLevel : CompressionOption.NotCompressed);
	}

	public PackagePart AddMainPartToPackage(Package package)
	{
		return AddWorksheetPartToPackage(package, _worksheet);
	}

	public PackagePart AddHeaderPartToPackage(Package package)
	{
		return AddWorksheetPartToPackage(package, _header);
	}

	public PackagePart AddFooterPartToPackage(Package package)
	{
		return AddWorksheetPartToPackage(package, _footer);
	}

	public PackagePart AddHeadersContainerPartToPackage(Package package)
	{
		return AddWorksheetPartToPackage(package, _headersContainer);
	}

	public PackagePart AddFootersContainerPartToPackage(Package package)
	{
		return AddWorksheetPartToPackage(package, _footersContainer);
	}

	public PackagePart AddCoreMetadataPartToPackage(Package package)
	{
		Uri uri = new Uri("/docProps/core.xml", UriKind.Relative);
		PackagePart result = CreatePackagePart(package, uri, "application/vnd.openxmlformats-package.core-properties+xml");
		package.CreateRelationship(uri, TargetMode.Internal, "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties");
		return result;
	}

	public PackagePart AddPartToPackage(Package package, string uriString, string contentType)
	{
		Uri uri = new Uri(uriString, UriKind.Relative);
		return CreatePackagePart(package, uri, contentType);
	}

	public void DeletePartFromPackage(Package package, string uriString)
	{
		Uri partUri = new Uri(uriString, UriKind.Relative);
		package.DeletePart(partUri);
	}

	public static FileStream OpenFileStreamForReadWithFullShare(string path)
	{
		return File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
	}

	public static PackagePart CreateNewImagePart(PackagePart referencingPackagePart, BitmapSource image, string imageExtension, byte[] originalStreamHash, string uniqueImageName, Uri imageSourceUri)
	{
		string contentType = "image/" + imageExtension;
		string uri = $"/mathcad/media/{uniqueImageName}.{imageExtension}";
		PackagePart packagePart = Instance.AddPartToPackage(referencingPackagePart.Package, uri, contentType);
		Action<Stream> action = (Stream targetStream) =>
		{
			ImageUtils.CopyImageToStream(imageExtension, imageSourceUri, targetStream, image, originalStreamHash);
		};
		using Stream obj = packagePart.GetStream(FileMode.Create);
		action(obj);
		return packagePart;
	}

	public static string PackPartAndGetId(PackagePart sourcePackagePart, Func<Pair<string, Uri>> getExistingPartRelationshipId, Action<string, PackagePart> cacheRelationshipIdForNewPart, Func<PackagePart> writeNewPartToPackage, string partRelationshipUri)
	{
		Pair<string, Uri> pair = getExistingPartRelationshipId();
		string text = pair.First;
		if (string.IsNullOrEmpty(text))
		{
			PackagePart packagePart = writeNewPartToPackage();
			text = sourcePackagePart.CreateRelationship(packagePart.Uri, TargetMode.Internal, partRelationshipUri).Id;
			cacheRelationshipIdForNewPart(text, packagePart);
		}
		else if (!sourcePackagePart.RelationshipExists(text))
		{
			sourcePackagePart.CreateRelationship(pair.Second, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", text);
		}
		return text;
	}

	[CanBeNull]
	public static Stream GetSourceStream(PackagePart packagePart, string itemIdRef)
	{
		if (itemIdRef != null)
		{
			return packagePart.Package.GetPart(packagePart.GetRelationship(itemIdRef).TargetUri).GetStream(FileMode.Open, FileAccess.Read);
		}
		return null;
	}

	private bool IsTypeToCompress(string contentType)
	{
		if (!_compressedTypes.Contains(contentType))
		{
			return contentType.StartsWith("image/");
		}
		return true;
	}
}
