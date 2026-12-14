using System.Windows;
using System.Windows.Media;

namespace Ptc.Core;

public interface ISnapToPixelHelper
{
	GeneralTransform TransformFromPoint { get; }

	bool HasPointThatSnapsToPixel { get; }

	UIElement ItemElement { get; }
}
