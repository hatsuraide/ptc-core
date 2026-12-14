using System.IO;
using System.Windows.Documents;

namespace Ptc.Serialization;

public interface IDeS11NProvider : IBaseS11NProvider
{
	string FilePath { get; }

	ITextStyleChangedHandler TextStyleChangedHandler { get; }

	bool SkipRegionsNotAffectingCalculation { get; }

	string UnpackExternalObject(string itemidref);

	void UnpackFlowDocument(ref FlowDocument flowDocument, string itemidref);

	Stream UnpackProtectedPart(string itemIdRef);
}
