using System.Windows;

namespace Ptc;

public static class DataObjectExtensions
{
	public static void SetTextWithEmbeddedItemsInfo(this IDataObject dataObject, RichTextEmbeddedItemsInfo data)
	{
		dataObject.SetData(WpfClipboard._richTextEmbeddedItemsInfo, data);
	}

	public static bool HasTextWithEmbeddedItemsInfo(this IDataObject dataObject)
	{
		return dataObject.GetDataPresent(WpfClipboard._richTextEmbeddedItemsInfo);
	}

	public static RichTextEmbeddedItemsInfo? GetTextWithEmbeddedItemsInfo(this IDataObject dataObject)
	{
		if (!dataObject.HasTextWithEmbeddedItemsInfo())
		{
			return null;
		}
		return (RichTextEmbeddedItemsInfo?)dataObject.GetData(WpfClipboard._richTextEmbeddedItemsInfo);
	}
}
