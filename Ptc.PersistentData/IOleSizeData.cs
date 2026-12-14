using System.Windows;

namespace Ptc.PersistentData;

public interface IOleSizeData
{
	bool AutoResize { get; }

	Size OleViewportSize { get; }

	bool HasFakeOleViewportSize { get; }
}
