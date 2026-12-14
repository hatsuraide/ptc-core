using System.Windows;
using System.Windows.Media;
using Ptc.Wpf;

namespace Ptc.Core;

public static class PointThatSnapsToPixelHelperExtensions
{
	public static GeneralTransform CreateTransformFromChildPoint(this ISnapToPixelHelper parentHelper, ISnapToPixelHelper childHelper)
	{
		return parentHelper.GroupTransforms(childHelper.ItemElement, childHelper.TransformFromPoint);
	}

	public static GeneralTransform CreateTransformFromChildOrigin(this ISnapToPixelHelper parentHelper, UIElement childElement)
	{
		return parentHelper.GroupTransforms(childElement, childElement.RenderTransform.Inverse);
	}

	private static GeneralTransform GroupTransforms(this ISnapToPixelHelper parentHelper, UIElement childElement, GeneralTransform transform)
	{
		UIElement itemElement = parentHelper.ItemElement;
		if (itemElement != childElement)
		{
			return WpfUtils.GroupTransformsAsFrozen(transform, childElement.TransformToAncestor(itemElement));
		}
		return transform;
	}
}
