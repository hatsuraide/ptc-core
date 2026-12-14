using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using Ptc.Core;

namespace Ptc.Wpf;

public static class RichTextBoxExtensions
{
	private static TextDecorationCollection _textDecorations;

	public static void ApplyTextFormatValues(this FlowDocument doc, TextFormat textFormat)
	{
		doc.Background = textFormat.Background;
		doc.Foreground = textFormat.Foreground;
		doc.FontWeight = textFormat.FontWeight;
		doc.FontStyle = textFormat.FontStyle;
		doc.FontSize = textFormat.FontSize;
		doc.FontFamily = textFormat.FontFamily;
		_textDecorations = textFormat.TextDecorations.Clone();
	}

	public static void ClearTextFormatPropsRecursively(this Block block, DelegateFunction1<bool, TextElement> condition, params DependencyProperty[] props)
	{
		if (condition(block))
		{
			((IEnumerable<DependencyProperty>)props).Each((Action<DependencyProperty>)((DependencyObject)block).ClearValue);
		}
		if (!(block is Paragraph paragraph))
		{
			if (!(block is Table table))
			{
				if (!(block is Section section))
				{
					if (!(block is List list))
					{
						if (!(block is BlockUIContainer))
						{
							DebugTools.FailAssertion(((object)block)?.GetType().Name);
						}
					}
					else
					{
						list.ListItems.Each((ListItem listItem) =>
						{
							listItem.ClearTextFormatPropsRecursively(condition, props);
						});
					}
				}
				else
				{
					section.Blocks.Each((Block sectionBlock) =>
					{
						sectionBlock.ClearTextFormatPropsRecursively(condition, props);
					});
				}
			}
			else
			{
				table.RowGroups.Each((TableRowGroup rowGroup) =>
				{
					rowGroup.ClearTextFormatPropsRecursively(condition, props);
				});
			}
		}
		else
		{
			paragraph.Inlines.Each((Inline inline) =>
			{
				inline.ClearTextFormatPropsRecursively(condition, props);
			});
		}
	}

	public static void ClearTextFormatPropsRecursively(this TextElement textElement, DelegateFunction1<bool, TextElement> condition, params DependencyProperty[] props)
	{
		if (condition(textElement))
		{
			((IEnumerable<DependencyProperty>)props).Each((Action<DependencyProperty>)((DependencyObject)textElement).ClearValue);
		}
		if (!(textElement is Block block))
		{
			if (!(textElement is Inline inline))
			{
				if (!(textElement is ListItem listItem))
				{
					if (!(textElement is TableCell tableCell))
					{
						if (!(textElement is TableRow tableRow))
						{
							if (textElement is TableRowGroup tableRowGroup)
							{
								tableRowGroup.Rows.Each((TableRow row) =>
								{
									row.ClearTextFormatPropsRecursively(condition, props);
								});
							}
							else
							{
								DebugTools.FailAssertion(((object)textElement)?.GetType().Name);
							}
						}
						else
						{
							tableRow.Cells.Each((TableCell cell) =>
							{
								cell.ClearTextFormatPropsRecursively(condition, props);
							});
						}
					}
					else
					{
						tableCell.Blocks.Each((Block block2) =>
						{
							block2.ClearTextFormatPropsRecursively(condition, props);
						});
					}
				}
				else
				{
					listItem.Blocks.Each((Block block2) =>
					{
						block2.ClearTextFormatPropsRecursively(condition, props);
					});
				}
			}
			else
			{
				inline.ClearTextFormatPropsRecursively(condition, props);
			}
		}
		else
		{
			block.ClearTextFormatPropsRecursively(condition, props);
		}
	}

	public static void ClearTextFormatPropsRecursively(this Inline inline, DelegateFunction1<bool, TextElement> condition, params DependencyProperty[] props)
	{
		if (condition(inline))
		{
			((IEnumerable<DependencyProperty>)props).Each((Action<DependencyProperty>)((DependencyObject)inline).ClearValue);
		}
		if (!(inline is AnchoredBlock anchoredBlock))
		{
			if (!(inline is Span span))
			{
				if (inline is InlineUIContainer || inline is LineBreak)
				{
					return;
				}
				if (inline is Run run)
				{
					if (condition(run))
					{
						((IEnumerable<DependencyProperty>)props).Each((Action<DependencyProperty>)((DependencyObject)inline).ClearValue);
						inline.TextDecorations = _textDecorations;
						TextElementAttachedProperties.SetStyleKey((DependencyObject)(object)run, "Normal");
					}
				}
				else
				{
					DebugTools.FailAssertion(((object)inline)?.GetType().Name);
				}
			}
			else
			{
				span.Inlines.Each((Inline spanInline) =>
				{
					spanInline.ClearTextFormatPropsRecursively(condition, props);
				});
			}
		}
		else
		{
			anchoredBlock.Blocks.Each((Block block) =>
			{
				block.ClearTextFormatPropsRecursively(condition, props);
			});
		}
	}

	public static bool Satisfy(this TextElement textElement, DelegateFunction1<bool, TextElement> condition)
	{
		if (!condition(textElement))
		{
			return false;
		}
		if (!(textElement is Block block))
		{
			if (!(textElement is Inline inline))
			{
				if (!(textElement is ListItem listItem))
				{
					if (!(textElement is TableCell tableCell))
					{
						if (!(textElement is TableRow tableRow))
						{
							if (textElement is TableRowGroup tableRowGroup)
							{
								return tableRowGroup.Rows.All((TableRow row) => row.Satisfy(condition));
							}
							return false;
						}
						return tableRow.Cells.All((TableCell cell) => cell.Satisfy(condition));
					}
					return tableCell.Blocks.All((Block block2) => block2.Satisfy(condition));
				}
				return listItem.Blocks.All((Block block2) => block2.Satisfy(condition));
			}
			return inline.Satisfy(condition);
		}
		return block.Satisfy(condition);
	}

	public static bool Satisfy(this Block block, DelegateFunction1<bool, TextElement> condition)
	{
		if (!condition(block))
		{
			return false;
		}
		if (!(block is Paragraph paragraph))
		{
			if (!(block is Section section))
			{
				if (!(block is List list))
				{
					if (!(block is Table table))
					{
						if (block is BlockUIContainer)
						{
							return true;
						}
						return false;
					}
					return table.RowGroups.All((TableRowGroup rowGroup) => rowGroup.Satisfy(condition));
				}
				return list.ListItems.All((ListItem listItem) => listItem.Satisfy(condition));
			}
			return section.Blocks.All((Block sectionBlock) => sectionBlock.Satisfy(condition));
		}
		return paragraph.Inlines.All((Inline inline) => inline.Satisfy(condition));
	}

	public static bool Satisfy(this Inline inline, DelegateFunction1<bool, TextElement> condition)
	{
		if (!condition(inline))
		{
			return false;
		}
		if (!(inline is AnchoredBlock anchoredBlock))
		{
			if (!(inline is Span span))
			{
				if (!(inline is InlineUIContainer))
				{
					if (!(inline is LineBreak))
					{
						if (inline is Run)
						{
							return true;
						}
						return false;
					}
					return true;
				}
				return true;
			}
			return span.Inlines.All((Inline spanInline) => spanInline.Satisfy(condition));
		}
		return anchoredBlock.Blocks.All((Block block) => block.Satisfy(condition));
	}
}
