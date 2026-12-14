using System.Windows;
using System.Windows.Documents;

namespace Ptc.Wpf;

public static class FrameworkTextElementExtensions
{
	public static T GetTextElementParentOrSelf<T>(this TextElement element) where T : TextElement
	{
		return ((DependencyObject)(object)element).TryFindAncestorIncludingSelfLimited<T, FlowDocument>();
	}
}
