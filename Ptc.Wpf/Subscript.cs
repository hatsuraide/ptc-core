using System.Windows;
using System.Windows.Documents;

namespace Ptc.Wpf;

public class Subscript : Span
{
	static Subscript()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		InlineExtensions.IsSearchScopePropertyKey.OverrideMetadata(typeof(Subscript), new PropertyMetadata((object)true));
	}

	public Subscript()
	{
	}

	public Subscript(Inline inline)
	{
		Inlines.Add(inline);
	}
}
