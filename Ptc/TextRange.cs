using System;

namespace Ptc;

[Serializable]
public struct TextRange
{
	public readonly int CaretPosition;

	public readonly int SelectionStart;

	public readonly int SelectionEnd;

	public bool HasSelection => SelectionStart != SelectionEnd;

	public int SelectionLength => SelectionEnd - SelectionStart;

	public TextRange(int caretPosition)
		: this(caretPosition, caretPosition)
	{
	}

	public TextRange(int startPosition, int endPosition)
	{
		if (startPosition < 0)
		{
			throw new ArgumentOutOfRangeException("startPosition", startPosition, "Negative values are not ok.  We would use uints but nobody else is doing it, so why should we");
		}
		if (endPosition < 0)
		{
			throw new ArgumentOutOfRangeException("endPosition", endPosition, "Negative values are not ok.  We would use uints but nobody else is doing it, so why should we");
		}
		CaretPosition = endPosition;
		if (startPosition < endPosition)
		{
			SelectionStart = startPosition;
			SelectionEnd = endPosition;
		}
		else
		{
			SelectionStart = endPosition;
			SelectionEnd = startPosition;
		}
	}

	public static TextRange CreateRange(int caretPosition, int offsetFromCaret)
	{
		return new TextRange(caretPosition + offsetFromCaret, caretPosition);
	}

	public override string ToString()
	{
		return $"Caret Position: {CaretPosition}; Selection: {SelectionStart},{SelectionEnd}";
	}

	public bool IsEquivalentTo(TextRange another)
	{
		if (CaretPosition == another.CaretPosition && SelectionStart == another.SelectionStart)
		{
			return SelectionEnd == another.SelectionEnd;
		}
		return false;
	}
}
