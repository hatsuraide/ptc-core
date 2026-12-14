using System;
using System.IO;
using System.IO.Packaging;
using System.Windows.Documents;
using Ptc.Wpf;

namespace Ptc.Serialization;

public interface IS11NProvider : IBaseS11NProvider
{
	ITextStyleChangedHandler TextStyleChangedHandler { get; }

	string PackImage(ImagePackagingInformation pictureInfo);

	string PackExternalObject(string sourceFileName, string objectUniqueId, ExternalObjectType objectType);

	string PackIncludedWorksheet(string fullFilePath, DateTime lastSavedDate, string uniqueId, Func<Package, string, PackagePart> writePackagePart);

	string PackFlowDocument(FlowDocument flowDocument, string regionId);

	string PackProtectedPart(Stream content, string uniqueId, string regionType);
}
