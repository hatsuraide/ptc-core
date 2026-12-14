using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Ptc.Core;
using Ptc.Wpf;

namespace Ptc;

public static class TextElementAttachedProperties
{
	private static readonly Type TypeOfThis = typeof(TextElementAttachedProperties);

	public const string DefaultTextStyle = "Normal";

	private const double FONT_SIZE_TOLERANCE = 0.0001;

	public static DependencyProperty StyleKeyProperty = DependencyProperty.RegisterAttached("StyleKey", typeof(string), TypeOfThis, (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.Inherits));

	private static void HandleTextStyleDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is FrameworkContentElement frameworkContentElement && ((DependencyObject)(object)frameworkContentElement).HasLocalValue(StyleKeyProperty) && e.NewValue == null)
		{
			ClearTextStyleData((DependencyObject)(object)frameworkContentElement);
		}
	}

	public static void ClearTextStyleData(DependencyObject element)
	{
		element.ClearValue(StyleKeyProperty);
	}

	public static string GetStyleKey(DependencyObject element)
	{
		return element.GetValue(StyleKeyProperty) as string;
	}

	public static void SetStyleKey(DependencyObject element, string value)
	{
		if (value.IsNullOrEmpty())
		{
			value = "Normal";
		}
		element.SetValue(StyleKeyProperty, (object)value);
	}

	public static void SetTextStyleAndBind(DependencyObject element, TextStyleData styleData, bool isApply, bool isSelected, RichTextBox rtb = null)
	{
		if (element is FrameworkContentElement frameworkContentElement)
		{
			if (styleData != null)
			{
				frameworkContentElement.Tag = styleData.StyleKey;
				TextStyle textStyle = new TextStyle(styleData);
				SetTextStyleOnTextRegion(frameworkContentElement, textStyle, isApply, isSelected, rtb);
				SetTextStyleOnElement(frameworkContentElement, textStyle, isApply, isSelected);
				SetTextStyleOnParagraph(frameworkContentElement, textStyle, isApply, isSelected);
				SetStyleKey((DependencyObject)(object)frameworkContentElement, styleData.StyleKey);
			}
			else
			{
				((DependencyObject)frameworkContentElement).ClearValue(FrameworkElement.StyleProperty);
			}
		}
	}

	public static void SetTextStyleOnElement(FrameworkContentElement element, ITextStyle textStyle, bool isApply, bool isSelected)
	{
		List list = WpfUtils.FindLogicalAncestor<List>((DependencyObject)(object)element);
		if (element is Run run && run.Parent is Paragraph && list != null)
		{
			list = null;
		}
		if (textStyle.FontFamily != null && (isApply || !textStyle.IsModifyProperty(TextElement.FontFamilyProperty.Name, ((DependencyObject)element).GetValue(TextElement.FontFamilyProperty))))
		{
			((DependencyObject)element).SetValue(TextElement.FontFamilyProperty, (object)textStyle.FontFamily);
			if (list != null)
			{
				list.Parent.SetValue(TextElement.FontFamilyProperty, (object)textStyle.FontFamily);
			}
		}
		if (textStyle.FontSize.HasValue)
		{
			double value = ((element is ICustomFontSizeOwner customFontSizeOwner) ? customFontSizeOwner.FontSizeForReport : ((double)((DependencyObject)element).GetValue(TextElement.FontSizeProperty)));
			if (isApply || !textStyle.IsModifyProperty(TextElement.FontSizeProperty.Name, value, 0.0001))
			{
				((DependencyObject)element).SetValue(TextElement.FontSizeProperty, (object)textStyle.FontSize);
				if (list != null)
				{
					list.Parent.SetValue(TextElement.FontSizeProperty, (object)textStyle.FontSize);
				}
			}
		}
		else if (textStyle.IsDeletedProperty(TextElement.FontSizeProperty.Name, (double)((DependencyObject)element).GetValue(TextElement.FontSizeProperty)))
		{
			((DependencyObject)element).SetValue(TextElement.FontSizeProperty, (object)WpfUtils.PointsToDips(11.0));
			if (list != null)
			{
				list.Parent.SetValue(TextElement.FontSizeProperty, (object)WpfUtils.PointsToDips(11.0));
			}
		}
		if (textStyle.FontWeight.HasValue)
		{
			if (isApply || !textStyle.IsModifyProperty(TextElement.FontWeightProperty.Name, ((DependencyObject)element).GetValue(TextElement.FontWeightProperty)))
			{
				((DependencyObject)element).SetValue(TextElement.FontWeightProperty, (object)textStyle.FontWeight);
				if (list != null)
				{
					list.Parent.SetValue(TextElement.FontWeightProperty, (object)textStyle.FontWeight);
				}
			}
		}
		else if (textStyle.IsDeletedProperty(TextElement.FontWeightProperty.Name, ((DependencyObject)element).GetValue(TextElement.FontWeightProperty)))
		{
			((DependencyObject)element).SetValue(TextElement.FontWeightProperty, (object)FontWeights.Normal);
			if (list != null)
			{
				list.Parent.SetValue(TextElement.FontWeightProperty, (object)FontWeights.Normal);
			}
		}
		if (textStyle.FontStyle.HasValue)
		{
			if (isApply || !textStyle.IsModifyProperty(TextElement.FontStyleProperty.Name, ((DependencyObject)element).GetValue(TextElement.FontStyleProperty)))
			{
				((DependencyObject)element).SetValue(TextElement.FontStyleProperty, (object)textStyle.FontStyle);
				if (list != null)
				{
					list.Parent.SetValue(TextElement.FontStyleProperty, (object)textStyle.FontStyle);
				}
			}
		}
		else if (textStyle.IsDeletedProperty(TextElement.FontStyleProperty.Name, ((DependencyObject)element).GetValue(TextElement.FontStyleProperty)))
		{
			((DependencyObject)element).SetValue(TextElement.FontStyleProperty, (object)FontStyles.Normal);
			if (list != null)
			{
				list.Parent.SetValue(TextElement.FontStyleProperty, (object)FontStyles.Normal);
			}
		}
		if (textStyle.Background != null)
		{
			if (isApply || !textStyle.IsModifyPropertyString(TextElement.BackgroundProperty.Name, ((DependencyObject)element).GetValue(TextElement.BackgroundProperty)))
			{
				((DependencyObject)element).SetValue(TextElement.BackgroundProperty, (object)textStyle.Background);
				if (list != null)
				{
					list.Parent.SetValue(TextElement.BackgroundProperty, (object)textStyle.Background);
				}
			}
		}
		else if (textStyle.IsDeletedProperty(TextElement.BackgroundProperty.Name, ((DependencyObject)element).GetValue(TextElement.BackgroundProperty)))
		{
			((DependencyObject)element).SetValue(TextElement.BackgroundProperty, (object)null);
			if (list != null)
			{
				list.Parent.SetValue(TextElement.BackgroundProperty, (object)null);
			}
		}
		if (textStyle.Foreground != null && !(element.Parent is Hyperlink))
		{
			if (isApply || !textStyle.IsModifyPropertyString(TextElement.ForegroundProperty.Name, ((DependencyObject)element).GetValue(TextElement.ForegroundProperty)))
			{
				((DependencyObject)element).SetValue(TextElement.ForegroundProperty, (object)textStyle.Foreground);
				if (list != null)
				{
					list.Parent.SetValue(TextElement.ForegroundProperty, (object)textStyle.Foreground);
				}
			}
		}
		else if (textStyle.IsDeletedProperty(TextElement.ForegroundProperty.Name, ((DependencyObject)element).GetValue(TextElement.ForegroundProperty)) && !isApply && !(element.Parent is Hyperlink))
		{
			((DependencyObject)element).SetValue(TextElement.ForegroundProperty, (object)new SolidColorBrush(Colors.Black));
			if (list != null)
			{
				list.Parent.SetValue(TextElement.ForegroundProperty, (object)new SolidColorBrush(Colors.Black));
			}
		}
		if (textStyle.FontVariants.HasValue)
		{
			((DependencyObject)element).SetValue(Typography.VariantsProperty, (object)textStyle.FontVariants);
		}
		if (textStyle.TextDecorations != null && ((textStyle.TextDecorations.Count >= 0) | isApply))
		{
			if (isApply || !textStyle.IsModifyPropertyCollection(Inline.TextDecorationsProperty.Name, (TextDecorationCollection)((DependencyObject)element).GetValue(Inline.TextDecorationsProperty)))
			{
				((DependencyObject)element).SetValue(Inline.TextDecorationsProperty, (object)textStyle.TextDecorations);
			}
		}
		else if (textStyle.IsDeletedProperty(Inline.TextDecorationsProperty.Name, ((DependencyObject)element).GetValue(Inline.TextDecorationsProperty)))
		{
			((DependencyObject)element).SetValue(Inline.TextDecorationsProperty, (object)null);
			if (list != null)
			{
				list.Parent.SetValue(Inline.TextDecorationsProperty, (object)null);
			}
		}
	}

	private static void SetTextStyleOnParagraph(FrameworkContentElement element, ITextStyle textStyle, bool isApply, bool isSelected)
	{
		FrameworkContentElement frameworkContentElement = WpfUtils.FindLogicalAncestor<List>((DependencyObject)(object)element);
		if (frameworkContentElement == null)
		{
			frameworkContentElement = WpfUtils.FindLogicalAncestor<Paragraph>((DependencyObject)(object)element);
		}
		if (frameworkContentElement == null)
		{
			return;
		}
		if (textStyle.TextIndent.HasValue)
		{
			if (isApply || (element.Parent is Paragraph paragraph && !textStyle.IsModifyProperty(Paragraph.TextIndentProperty.Name, ((DependencyObject)paragraph).GetValue(Paragraph.TextIndentProperty))))
			{
				((DependencyObject)frameworkContentElement).SetValue(Paragraph.TextIndentProperty, (object)textStyle.TextIndent);
			}
		}
		else if (textStyle.IsDeletedProperty(Block.TextAlignmentProperty.Name, ((DependencyObject)frameworkContentElement).GetValue(Paragraph.TextIndentProperty)))
		{
			((DependencyObject)frameworkContentElement).SetValue(Paragraph.TextIndentProperty, (object)0.0);
		}
		if (textStyle.TextAlignment.HasValue)
		{
			if (isApply || !textStyle.IsModifyProperty(Block.TextAlignmentProperty.Name, ((DependencyObject)element).GetValue(Block.TextAlignmentProperty)))
			{
				((DependencyObject)frameworkContentElement).SetValue(Block.TextAlignmentProperty, (object)textStyle.TextAlignment);
			}
		}
		else if (textStyle.IsDeletedProperty(Block.TextAlignmentProperty.Name, ((DependencyObject)element).GetValue(Block.TextAlignmentProperty)))
		{
			((DependencyObject)frameworkContentElement).SetValue(Block.TextAlignmentProperty, (object)TextAlignment.Left);
		}
		if (textStyle.Margin.HasValue)
		{
			((DependencyObject)frameworkContentElement).SetValue(Block.MarginProperty, (object)textStyle.Margin);
		}
	}

	private static void SetTextStyleMarker(FrameworkContentElement element, ITextStyle textStyle, bool isApply, bool isSelected, Block block, RichTextBox rtb = null)
	{
		if ((textStyle.MarkerStyle == TextMarkerStyle.None && block is List { MarkerStyle: TextMarkerStyle.Disc }) || (textStyle.MarkerStyle == TextMarkerStyle.Disc && (block is Paragraph || block is List { MarkerStyle: not TextMarkerStyle.Disc })))
		{
			List list3 = block as List;
			if (isApply || !textStyle.IsModifyProperty(List.MarkerStyleProperty.Name, list3?.MarkerStyle ?? TextMarkerStyle.None))
			{
				if (list3 != null)
				{
					list3.MarkerStyle = textStyle.MarkerStyle.Value;
				}
				else
				{
					EditingCommands.ToggleBullets.Execute(null, rtb);
				}
			}
		}
		else
		{
			if ((textStyle.MarkerStyle != TextMarkerStyle.None || !(block is List { MarkerStyle: TextMarkerStyle.Decimal })) && (textStyle.MarkerStyle != TextMarkerStyle.Decimal || (!(block is Paragraph) && !(block is List { MarkerStyle: not TextMarkerStyle.Decimal }))))
			{
				return;
			}
			List list6 = block as List;
			if (isApply || !textStyle.IsModifyProperty(List.MarkerStyleProperty.Name, list6?.MarkerStyle ?? TextMarkerStyle.None))
			{
				if (list6 != null)
				{
					list6.MarkerStyle = textStyle.MarkerStyle.Value;
				}
				else
				{
					EditingCommands.ToggleNumbering.Execute(null, block);
				}
			}
		}
	}

	private static void SetTextStyleOnTextRegion(FrameworkContentElement element, ITextStyle textStyle, bool isApply, bool isSelected, RichTextBox rtb = null)
	{
		if (rtb == null)
		{
			return;
		}
		if (textStyle.MarkerStyle.HasValue)
		{
			if (isApply)
			{
				if ((textStyle.MarkerStyle != TextMarkerStyle.None) & isSelected)
				{
					rtb.SelectAll();
				}
				Block block = WpfUtils.FindLogicalAncestor<List>((DependencyObject)(object)element);
				if (block == null)
				{
					block = WpfUtils.FindLogicalAncestor<Paragraph>((DependencyObject)(object)element);
				}
				SetTextStyleMarker(element, textStyle, isApply, isSelected, block, rtb);
			}
			else
			{
				foreach (Block item in rtb.Document.Blocks.ToList())
				{
					SetTextStyleMarker(element, textStyle, isApply, isSelected, item, rtb);
				}
			}
		}
		else if (rtb.Document.Blocks.LastBlock is List { MarkerStyle: TextMarkerStyle.Disc } && textStyle.IsDeletedProperty(TextFormat.MarkerStyleProperty.Name, TextMarkerStyle.Disc))
		{
			EditingCommands.ToggleBullets.Execute(null, rtb);
		}
		else if (rtb.Document.Blocks.LastBlock is List { MarkerStyle: TextMarkerStyle.Decimal } && textStyle.IsDeletedProperty(TextFormat.MarkerStyleProperty.Name, TextMarkerStyle.Decimal))
		{
			EditingCommands.ToggleNumbering.Execute(null, rtb);
		}
		if (textStyle.Background != null && ((isSelected & isApply) || (rtb.Document.Background != null && ((SolidColorBrush)rtb.Document.Background).Color != Colors.Transparent && !isApply && !textStyle.IsModifyPropertyString(TextElement.BackgroundProperty.Name, ((DependencyObject)rtb.Document).GetValue(TextElement.BackgroundProperty)))))
		{
			((DependencyObject)rtb.Document).SetValue(TextElement.BackgroundProperty, (object)textStyle.Background);
		}
	}
}
