namespace Ptc.Core;

public static class MaybeHasPointThatSnapsToPixelExtensions
{
	public static bool HasPointThatSnapsToPixel(this IMaybeHasPointThatSnapsToPixel item)
	{
		return item.SnappingHelper.HasPointThatSnapsToPixel;
	}
}
