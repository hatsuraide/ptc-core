using System.Windows;

namespace Ptc;

public class FrameworkElementPositionWrapper : IPositionProvider
{
	private FrameworkElement _element;

	public double ActualHeight => _element.ActualHeight;

	public double ActualWidth => _element.ActualWidth;

	public bool IsVisible => _element.IsVisible;

	public FrameworkElementPositionWrapper(FrameworkElement element)
	{
		_element = element;
	}

	public Point TranslatePoint(Point point, UIElement relativeTo)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return _element.TranslatePoint(point, relativeTo);
	}

	public Point PointToScreen(Point point)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return _element.PointToScreen(point);
	}
}
