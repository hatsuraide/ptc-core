using System;

namespace Ptc;

[Flags]
public enum RichTextEmbeddedItemsInfo
{
	None = 0,
	HasEmbeddedMath = 1,
	HasImages = 2,
	HasEmbeddedImagesAndMath = HasEmbeddedMath | HasImages
}
