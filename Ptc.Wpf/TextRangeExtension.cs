using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using MindTouch.IO;

namespace Ptc.Wpf;

public static class TextRangeExtension
{
	public static bool IsNullOrEmpty(this System.Windows.Documents.TextRange range)
	{
		return range?.IsEmpty ?? true;
	}

	public static bool IsNotEmpty(this System.Windows.Documents.TextRange range)
	{
		return !range.IsNullOrEmpty();
	}

	public static IEnumerable<Hyperlink> EnumerateHyperlinksInRange(this System.Windows.Documents.TextRange range, bool allowEmpty = false)
	{
		return range.EnumerateInlinesInRange<Hyperlink>(allowEmpty);
	}

	public static IEnumerable<Run> EnumerateRunsInRange(this System.Windows.Documents.TextRange range)
	{
		IEnumerable<Run> enumerable = range.EnumerateInlinesInRange<Run>(allowEmpty: true);
		if (enumerable.IsNullOrEmpty() && range.IsEmpty)
		{
			DebugTools.DevAssert(range.Start.LogicalDirection == range.End.LogicalDirection, null);
			Hyperlink hyperlinkAdjacentToTextPointer = range.Start.GetHyperlinkAdjacentToTextPointer(out var direction);
			if (hyperlinkAdjacentToTextPointer != null)
			{
				bool flag = direction == LogicalDirection.Forward;
				Stack<Inline> stack = new Stack<Inline>((flag ? hyperlinkAdjacentToTextPointer.Inlines.FirstInline : hyperlinkAdjacentToTextPointer.Inlines.LastInline).YieldOrEmpty());
				while (stack.IsNotEmpty())
				{
					Inline inline = stack.Pop();
					if (!(inline is Run item))
					{
						if (inline is Span span)
						{
							IEnumerable<Inline> items;
							if (!flag)
							{
								items = span.Inlines.Reverse();
							}
							else
							{
								IEnumerable<Inline> inlines = span.Inlines;
								items = inlines;
							}
							items.Each(stack.Push);
						}
						else
						{
							stack = null;
						}
					}
					else
					{
						enumerable = item.Yield();
						stack = null;
					}
				}
			}
		}
		return enumerable;
	}

	public static IEnumerable<T> EnumerateInlinesInRange<T>(this System.Windows.Documents.TextRange range, bool allowEmpty = false) where T : Inline
	{
		if (DebugTools.AssertNotNull(range, null).Failed || DebugTools.DevAssert(typeof(T) != typeof(Span), null).Failed)
		{
			return Enumerable.Empty<T>();
		}
		if (range.IsEmpty)
		{
			if (!allowEmpty)
			{
				return Enumerable.Empty<T>();
			}
			return range.Start.GetTextElementFromTextPointer<T>().YieldOrEmpty();
		}
		FlowDocument document = range.GetDocument();
		if (document != null)
		{
			return range.EnumerateInlinesInRange<T>(document.Blocks);
		}
		DebugTools.FailAssertion(null, Array.Empty<object>());
		return Enumerable.Empty<T>();
	}

	private static IEnumerable<T> EnumerateInlinesInRange<T>(this System.Windows.Documents.TextRange range, IEnumerable<Block> blocks) where T : Inline
	{
		IEnumerable<Block> enumerable = blocks.Where(range.IntersectsWith).ToList();
		foreach (Block item in enumerable)
		{
			if (!(item is Paragraph paragraph))
			{
				if (!(item is Table { RowGroups: var rowGroups }))
				{
					if (!(item is Section section))
					{
						if (!(item is List { ListItems: var listItems }))
						{
							if (!(item is BlockUIContainer))
							{
								DebugTools.FailAssertion(((object)item)?.GetType().Name);
							}
							continue;
						}
						IEnumerable<Block> blocks2 = listItems.SelectMany((ListItem item) => item.Blocks);
						foreach (T item2 in range.EnumerateInlinesInRange<T>(blocks2))
						{
							yield return item2;
						}
						continue;
					}
					foreach (T item3 in range.EnumerateInlinesInRange<T>(section.Blocks))
					{
						yield return item3;
					}
					continue;
				}
				IEnumerable<Block> blocks3 = rowGroups.SelectMany((TableRowGroup rowGroup) => rowGroup.Rows.SelectMany((TableRow row) => row.Cells.SelectMany((TableCell cell) => cell.Blocks)));
				foreach (T item4 in range.EnumerateInlinesInRange<T>(blocks3))
				{
					yield return item4;
				}
				continue;
			}
			foreach (T item5 in range.EnumerateInlinesInRange<T>(paragraph.Inlines))
			{
				yield return item5;
			}
		}
	}

	private static IEnumerable<T> EnumerateInlinesInRange<T>(this System.Windows.Documents.TextRange range, InlineCollection inlines) where T : Inline
	{
		List<Inline> list = inlines.Where(range.IntersectsWith).ToList();
		foreach (Inline item in list)
		{
			if (!(item is T val))
			{
				if (!(item is Span span))
				{
					continue;
				}
				foreach (T item2 in range.EnumerateInlinesInRange<T>(span.Inlines))
				{
					yield return item2;
				}
			}
			else
			{
				yield return val;
			}
		}
	}

	private static FlowDocument GetDocument(this System.Windows.Documents.TextRange range)
	{
		return range.Start.Parent.TryFindAncestorIncludingSelf<FlowDocument>();
	}

	public static object GetFormattingPropertyFromRuns(List<Run> runs, DependencyProperty formattingProperty, Func<object, object, bool> comparer = null)
	{
		bool flag = false;
		if (DebugTools.DevAssert(runs.IsNotEmpty(), null).Failed)
		{
			return null;
		}
		IEnumerable<object> source = runs.Select((Run run) => (((object)formattingProperty).Equals((object?)TextElement.FontSizeProperty) && run is ICustomFontSizeOwner customFontSizeOwner) ? ((object)customFontSizeOwner.FontSizeForReport) : ((DependencyObject)run).GetValue(formattingProperty));
		object firstValue = source.FirstOrDefault();
		if (firstValue != null)
		{
			flag = source.All((object val) => comparer?.Invoke(firstValue, val) ?? firstValue.Equals(val));
		}
		if (!flag)
		{
			return null;
		}
		return firstValue;
	}

	public static void FixAndCleanImportedHyperlinksData(this System.Windows.Documents.TextRange range, bool fixHyperlinkEmptyRuns = true)
	{
		if (!range.EnumerateHyperlinksInRange().IsNotEmpty(out var list))
		{
			return;
		}
		if (fixHyperlinkEmptyRuns)
		{
			list = list.Select((Hyperlink link) => link.RecursiveRemoveEmptyInlinesIncludingSelf()).OfType<Hyperlink>().ToList();
		}
		list.Each((Hyperlink link) =>
		{
			link.ResetLinkStyleProps();
		});
	}

	public static string SerializeRangeContentToXamlString(this System.Windows.Documents.TextRange range)
	{
		using ChunkedMemoryStream chunkedMemoryStream = new ChunkedMemoryStream();
		range.Save(chunkedMemoryStream, DataFormats.Xaml);
		chunkedMemoryStream.Position = 0L;
		using StreamReader streamReader = new StreamReader(chunkedMemoryStream);
		return streamReader.ReadToEnd();
	}

	private static bool IntersectsWith(this System.Windows.Documents.TextRange range, TextElement element)
	{
		int? contentStartVsContentEnd = null;
		int num = range.Start.CompareTo(element.ContentEnd);
		if (num > 0)
		{
			return false;
		}
		if (num == 0 && IsNotEmptyElement())
		{
			return false;
		}
		int num2 = range.End.CompareTo(element.ContentStart);
		if (num2 < 0)
		{
			return false;
		}
		if (num2 == 0 && IsNotEmptyElement())
		{
			return false;
		}
		return true;
		bool IsNotEmptyElement()
		{
			int? num3 = (contentStartVsContentEnd = contentStartVsContentEnd ?? element.ContentStart.CompareTo(element.ContentEnd));
			return num3.Value != 0;
		}
	}

	public static List<(int runStartOffset, int runEndOffset)> GetRangeItemsOffsets<TRun>(this System.Windows.Documents.TextRange range) where TRun : Run
	{
		TextPointer documentStart = range.Start.DocumentStart;
		return range.EnumerateRunsInRange().OfType<TRun>().Select((Run run) =>
		{
			int offsetToPosition = documentStart.GetOffsetToPosition(run.ElementStart);
			int offsetToPosition2 = documentStart.GetOffsetToPosition(run.ElementEnd);
			return (start: offsetToPosition, end: offsetToPosition2);
		})
			.ToList();
	}
}
