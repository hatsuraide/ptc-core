using System.Windows.Documents;

namespace Ptc.Wpf;

public static class TextPointerExtensions
{
	public static Hyperlink GetAdjacentHyperlink(this TextPointer startPointer, LogicalDirection searchDirection)
	{
		if (startPointer == null)
		{
			return null;
		}
		Hyperlink hyperlink = null;
		TextPointer textPointer = startPointer;
		while (textPointer != null && hyperlink == null && new System.Windows.Documents.TextRange(startPointer, textPointer).Text.IsNullOrEmpty())
		{
			hyperlink = textPointer.GetAdjacentElement(searchDirection) as Hyperlink;
			textPointer = textPointer.GetNextContextPosition(searchDirection);
		}
		return hyperlink;
	}

	public static TextPointer GetReversedTextPointer(this TextPointer textPtr)
	{
		if (textPtr.LogicalDirection != LogicalDirection.Forward)
		{
			return textPtr.GetPositionAtOffset(0, LogicalDirection.Forward);
		}
		return textPtr.GetPositionAtOffset(0, LogicalDirection.Backward);
	}

	public static T GetTextElementFromTextPointer<T>(this TextPointer textPtr) where T : TextElement
	{
		if (textPtr?.Parent is TextElement element)
		{
			return element.GetTextElementParentOrSelf<T>();
		}
		DebugTools.DevAssert(textPtr?.Parent is FlowDocument, ((object)textPtr?.Parent)?.GetType().Name);
		return null;
	}

	public static Hyperlink GetHyperlinkAdjacentToTextPointer(this TextPointer textPtr, out LogicalDirection direction)
	{
		direction = textPtr.LogicalDirection;
		if (textPtr.GetAdjacentElement(direction) is Hyperlink result)
		{
			return result;
		}
		direction = ((direction != LogicalDirection.Forward) ? LogicalDirection.Forward : LogicalDirection.Backward);
		return textPtr.GetAdjacentElement(direction) as Hyperlink;
	}

	public static TextPointer GetPositionAtCharsOffset(this TextPointer startPointer, int skipNChars)
	{
		TextPointer textPointer = startPointer?.GetPositionAtOffset(0);
		if (skipNChars == 0)
		{
			return textPointer;
		}
		int num = ((skipNChars > 0) ? skipNChars : (-skipNChars));
		LogicalDirection logicalDirection = ((skipNChars > 0) ? LogicalDirection.Forward : LogicalDirection.Backward);
		int num2 = 0;
		while (num2 < num && textPointer != null)
		{
			TextPointer textPointer2 = textPointer.GetNextInsertionPosition(logicalDirection);
			if (textPointer2 == null && num2 < num && logicalDirection == LogicalDirection.Forward)
			{
				textPointer2 = textPointer.DocumentEnd;
			}
			num2 = ((textPointer2 == null) ? num2 : (num2 + new System.Windows.Documents.TextRange(textPointer, textPointer2).Text.Length));
			textPointer = textPointer2;
		}
		if (!DebugTools.DevAssert(new System.Windows.Documents.TextRange(startPointer, textPointer).Text.Length == skipNChars, null).Passed)
		{
			return null;
		}
		return textPointer;
	}
}
