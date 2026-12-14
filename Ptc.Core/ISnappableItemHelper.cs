using System.Windows;

namespace Ptc.Core;

public interface ISnappableItemHelper : ISnapToPixelHelper
{
	bool IsPageDescendant { get; }

	UIElement RenderTarget { get; }
}
