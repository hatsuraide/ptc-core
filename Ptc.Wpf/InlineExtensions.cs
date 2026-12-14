using System.Linq;
using System.Windows;
using System.Windows.Documents;

namespace Ptc.Wpf;

public static class InlineExtensions
{
	internal static readonly DependencyPropertyKey IsSearchScopePropertyKey = DependencyProperty.RegisterAttachedReadOnly("IsSearchScope", typeof(bool), typeof(Inline), new PropertyMetadata((object)false));

	public static readonly DependencyProperty IsSearchScopeProperty = IsSearchScopePropertyKey.DependencyProperty;

	public static bool GetIsSearchScope(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsSearchScopeProperty);
	}

	public static Inline InlineAt(this Inline inline, int index)
	{
		return (inline as Span)?.Inlines.ElementAt(index);
	}

	public static InlineCollection Inlines(this Inline inline)
	{
		return (inline as Span)?.Inlines;
	}

	static InlineExtensions()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
	}
}
