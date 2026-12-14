using System.Windows;

namespace Ptc;

public interface IPositionProvider
{
	double ActualHeight { get; }

	double ActualWidth { get; }

	bool IsVisible { get; }

	Point TranslatePoint(Point point, UIElement relativeTo);

	Point PointToScreen(Point point);
}
