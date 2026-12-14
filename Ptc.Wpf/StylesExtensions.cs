using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Documents;

namespace Ptc.Wpf;

public static class StylesExtensions
{
	public static object GetSetterValue(this Style style, DependencyProperty property)
	{
		return style.Setters.OfType<Setter>().LastOrDefault((Setter setter) => setter.Property == property)?.Value;
	}

	public static bool HasParagraphProps(this Style style)
	{
		return style.Setters.OfType<Setter>().Any((Setter setter) => setter.Property.OwnerType == typeof(Paragraph) || setter.Property.OwnerType == typeof(Block));
	}

	public static bool HasListProps(this Style style)
	{
		return style.Setters.OfType<Setter>().Any((Setter setter) => setter.Property.OwnerType == typeof(List));
	}

	public static IEnumerable<DependencyProperty> GetPropertiesForAnyType(this Style style)
	{
		return (from setter in style.Setters.OfType<Setter>()
			select setter.Property).Distinct();
	}

	public static IEnumerable<DependencyProperty> GetPropertiesForType<OwnerT>(this Style style)
	{
		return (from prop in style.GetPropertiesForAnyType()
			where prop.OwnerType == typeof(OwnerT)
			select prop).Distinct();
	}
}
