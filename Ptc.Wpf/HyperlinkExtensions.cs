using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Ptc.Wpf;

public static class HyperlinkExtensions
{
	public static Hyperlink CreateLink(Uri uri, TextPointer startPos, TextPointer endPos)
	{
		Hyperlink hyperlink = new Hyperlink(startPos, endPos)
		{
			NavigateUri = uri
		};
		hyperlink.RecursiveRemoveEmptyInlinesIncludingSelf();
		return hyperlink;
	}

	public static Hyperlink CreateLink(Uri uri, Inline childInline, TextPointer insertionPosition = null)
	{
		Hyperlink hyperlink = ((insertionPosition == null) ? new Hyperlink(childInline) : new Hyperlink(childInline, insertionPosition));
		hyperlink.NavigateUri = uri;
		hyperlink.RecursiveRemoveEmptyInlinesIncludingSelf();
		return hyperlink;
	}

	public static void ResetLinkStyleProps(this Hyperlink link)
	{
		((DependencyObject)link).ClearValue(TextElement.ForegroundProperty);
		((DependencyObject)link).ClearValue(TextBlock.TextDecorationsProperty);
		((DependencyObject)link).ClearValue(FrameworkContentElement.ToolTipProperty);
	}

	public static void SetTextFormatForLinkRemoval(this Hyperlink link, out List<Inline> inlines)
	{
		inlines = link.Inlines.ToList();
		if (DebugTools.DevAssert(inlines.IsNotEmpty(), null).Failed)
		{
			return;
		}
		DependencyProperty[] array = new DependencyProperty[8]
		{
			TextElement.FontFamilyProperty,
			TextElement.FontSizeProperty,
			TextElement.FontWeightProperty,
			TextElement.FontStyleProperty,
			Inline.TextDecorationsProperty,
			Typography.VariantsProperty,
			TextElement.ForegroundProperty,
			TextElement.BackgroundProperty
		};
		foreach (DependencyProperty prop in array)
		{
			if (DependencyPropertyHelper.GetValueSource((DependencyObject)(object)link, prop).BaseValueSource != BaseValueSource.Local)
			{
				continue;
			}
			object value = ((DependencyObject)link).GetValue(prop);
			inlines.Each((Inline inline) =>
			{
				if (DependencyPropertyHelper.GetValueSource((DependencyObject)(object)inline, prop).BaseValueSource != BaseValueSource.Local)
				{
					((DependencyObject)inline).SetValue(prop, value);
				}
			});
		}
		if (!ApplyNeighborFormattingValueIfUnset(inlines, link.ContentStart, LogicalDirection.Backward))
		{
			ApplyNeighborFormattingValueIfUnset(inlines, link.ContentEnd, LogicalDirection.Forward);
		}
	}

	private static bool ApplyNeighborFormattingValueIfUnset(List<Inline> inlines, TextPointer currentPosition, LogicalDirection direction)
	{
		DebugTools.DevAssert(!currentPosition.IsAtInsertionPosition, null);
		bool result = false;
		TextPointer nextInsertionPosition = currentPosition.GetNextInsertionPosition(direction);
		if (nextInsertionPosition != null && new System.Windows.Documents.TextRange(currentPosition, nextInsertionPosition).Text.IsNullOrEmpty() && nextInsertionPosition.Parent is Run run && run.ContentStart.CompareTo(run.ContentEnd) != 0 && run.GetTextElementParentOrSelf<Hyperlink>() == null)
		{
			result = true;
			DependencyProperty[] array = new DependencyProperty[2]
			{
				Inline.TextDecorationsProperty,
				TextElement.ForegroundProperty
			};
			foreach (DependencyProperty dependencyProp in array)
			{
				object propValue = ((DependencyObject)run).GetValue(dependencyProp);
				inlines.Where((Inline inline) => DependencyPropertyHelper.GetValueSource((DependencyObject)(object)inline, dependencyProp).BaseValueSource != BaseValueSource.Local).Each((Inline inline) =>
				{
					((DependencyObject)inline).SetValue(dependencyProp, propValue);
				});
			}
		}
		return result;
	}

	public static string GetText(this Hyperlink link)
	{
		return new System.Windows.Documents.TextRange(link.ContentStart, link.ContentEnd).Text;
	}

	public static InlineCollection GetParentInlines(this Inline inline)
	{
		DependencyObject parent = inline.Parent;
		if (parent == null)
		{
			return null;
		}
		if (!(parent is Span span))
		{
			if (parent is Paragraph paragraph)
			{
				return paragraph.Inlines;
			}
			return null;
		}
		return span.Inlines;
	}

	public static void ClearForegroundInDepth(this Hyperlink link)
	{
		link.ClearLocalValuesRecursively(TextElement.ForegroundProperty);
	}

	public static void ClearLocalValuesRecursively(this Inline inline, params DependencyProperty[] properties)
	{
		((IEnumerable<DependencyProperty>)properties).Each((Action<DependencyProperty>)((DependencyObject)inline).ClearValue);
		if (inline is Span span)
		{
			span.Inlines.ToList().Each((Inline inlineChild) =>
			{
				inlineChild.ClearLocalValuesRecursively(properties);
			});
		}
	}

	public static Span RecursiveRemoveEmptyInlinesIncludingSelf(this Span parentElement)
	{
		foreach (Inline item in parentElement.Inlines.ToList())
		{
			if (!(item is Span parentElement2))
			{
				if (item is Run run && run.Text.IsNullOrEmpty())
				{
					parentElement.Inlines.Remove(run);
				}
			}
			else
			{
				parentElement2.RecursiveRemoveEmptyInlinesIncludingSelf();
			}
		}
		Span span = parentElement;
		if (span.Inlines.IsNullOrEmpty())
		{
			span.GetParentInlines().Remove(span);
			span = null;
		}
		return span;
	}

	public static BlockCollection GetParentBlocks(this Block block)
	{
		DependencyObject parent = block.Parent;
		if (parent == null)
		{
			return null;
		}
		if (!(parent is FlowDocument flowDocument))
		{
			if (!(parent is ListItem listItem))
			{
				if (!(parent is Section section))
				{
					if (parent is TableCell tableCell)
					{
						return tableCell.Blocks;
					}
					return null;
				}
				return section.Blocks;
			}
			return listItem.Blocks;
		}
		return flowDocument.Blocks;
	}
}
