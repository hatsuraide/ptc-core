using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Ptc.Undo;
using Ptc.Wpf;

namespace Ptc.Core;

public class TextFormat : DependencyObject, ICloneable, ITextStyleObject, INotifyPropertyChanged
{
	public static class PropertyNames
	{
		public const string FontSizeInPoints = "FontSizeInPoints";
	}

	public static DependencyProperty[] ClearFormatPropsList;

	public const double DefaultFontSizeInPoints = 11.0;

	private const double FontSizeAccuracy = 1E-09;

	public const string DefaultTextFormatFontFamiliy = "Tahoma";

	public static readonly DependencyProperty FontFamilyProperty;

	public static readonly DependencyProperty FontSizeProperty;

	public static readonly DependencyProperty FontWeightProperty;

	public static readonly DependencyProperty FontStyleProperty;

	public static readonly DependencyProperty TextDecorationsProperty;

	public static readonly DependencyProperty VariantsProperty;

	public static readonly DependencyProperty BackgroundProperty;

	public static readonly DependencyProperty ForegroundProperty;

	public static readonly DependencyProperty MarginProperty;

	public static readonly DependencyProperty TextAlignmentProperty;

	public static readonly DependencyProperty TextAlignmentExtProperty;

	public static readonly DependencyProperty StyleKeyProperty;

	public static readonly DependencyProperty NameProperty;

	public static readonly DependencyProperty MarkerStyleProperty;

	public static readonly DependencyProperty TextIndentProperty;

	public static readonly TextFormat DefaultTextFormat;

	private bool _mixedFontSize;

	public static readonly DependencyProperty TextFormatProperty;

	public TextMarkerStyle MarkerStyle
	{
		get
		{
			return (TextMarkerStyle)((DependencyObject)this).GetValue(MarkerStyleProperty);
		}
		set
		{
			SetValueSafely(MarkerStyleProperty, value);
		}
	}

	public TextAlignment TextAlignment
	{
		get
		{
			return (TextAlignment)((DependencyObject)this).GetValue(TextAlignmentProperty);
		}
		set
		{
			SetValueSafely(TextAlignmentProperty, value);
		}
	}

	public TextAlignmentExt TextAlignmentExt
	{
		get
		{
			return (TextAlignmentExt)((DependencyObject)this).GetValue(TextAlignmentExtProperty);
		}
		set
		{
			SetValueSafely(TextAlignmentExtProperty, value);
		}
	}

	public FontFamily FontFamily
	{
		get
		{
			return (FontFamily)((DependencyObject)this).GetValue(FontFamilyProperty);
		}
		set
		{
			SetValueSafely(FontFamilyProperty, value);
		}
	}

	public double FontSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(FontSizeProperty);
		}
		set
		{
			SetValueSafely(FontSizeProperty, value);
		}
	}

	public double FontSizeInPoints
	{
		get
		{
			if (MixedFontSize)
			{
				return double.NaN;
			}
			return Math.Round(WpfUtils.DipsToPoints(FontSize), 1);
		}
		set
		{
			if (!double.IsNaN(value) && FontSize != WpfUtils.PointsToDips(value))
			{
				FontSize = WpfUtils.PointsToDips(value);
			}
		}
	}

	public Thickness? Margin
	{
		get
		{
			return (Thickness)((DependencyObject)this).GetValue(MarginProperty);
		}
		set
		{
			SetValueSafely(MarginProperty, value);
		}
	}

	public FontWeight FontWeight
	{
		get
		{
			return (FontWeight)((DependencyObject)this).GetValue(FontWeightProperty);
		}
		set
		{
			SetValueSafely(FontWeightProperty, value);
		}
	}

	public TextStyleData TextStyleData { get; private set; }

	public string StyleKey
	{
		get
		{
			string text = (string)((DependencyObject)this).GetValue(StyleKeyProperty);
			if (text != null)
			{
				return text;
			}
			return (string)((DependencyObject)this).GetValue(NameProperty);
		}
		set
		{
			SetValueSafely(StyleKeyProperty, value);
		}
	}

	public string BasedOnKey { get; set; }

	public string Name
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(NameProperty);
		}
		set
		{
			SetValueSafely(NameProperty, value);
		}
	}

	public FontStyle FontStyle
	{
		get
		{
			return (FontStyle)((DependencyObject)this).GetValue(FontStyleProperty);
		}
		set
		{
			SetValueSafely(FontStyleProperty, value);
		}
	}

	public TextDecorationCollection TextDecorations
	{
		get
		{
			return (TextDecorationCollection)((DependencyObject)this).GetValue(TextDecorationsProperty);
		}
		set
		{
			SetValueSafely(TextDecorationsProperty, value);
		}
	}

	public FontVariants Variants
	{
		get
		{
			return (FontVariants)((DependencyObject)this).GetValue(VariantsProperty);
		}
		set
		{
			SetValueSafely(VariantsProperty, value);
		}
	}

	public double TextIndent
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(TextIndentProperty);
		}
		set
		{
			SetValueSafely(TextIndentProperty, value);
		}
	}

	public Brush Foreground
	{
		get
		{
			return (Brush)((DependencyObject)this).GetValue(ForegroundProperty);
		}
		set
		{
			SetValueSafely(ForegroundProperty, value);
		}
	}

	public Brush Background
	{
		get
		{
			return (Brush)((DependencyObject)this).GetValue(BackgroundProperty);
		}
		set
		{
			SetValueSafely(BackgroundProperty, value);
		}
	}

	public bool MixedFontFamily { get; set; }

	public bool MixedFontSize
	{
		get
		{
			return _mixedFontSize;
		}
		set
		{
			if (value != _mixedFontSize)
			{
				_mixedFontSize = value;
				FirePropertyChanged("FontSizeInPoints");
			}
		}
	}

	public bool MixedFontWeight { get; set; }

	public bool MixedFontStyle { get; set; }

	public bool MixedTextDecorations { get; set; }

	public bool MixedForeground { get; set; }

	public bool MixedBackground { get; set; }

	public bool MixedMarkerStyle { get; set; }

	public bool MixedStyle { get; set; }

	public bool MixedTextAlignment { get; set; }

	public event Delegate1<DependencyPropertyChangedEventArgs> FormatChanged;

	public event PropertyChangedEventHandler PropertyChanged;

	static TextFormat()
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected Obj, but got Unknown
		//IL_0220: Expected Obj, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected Obj, but got Unknown
		//IL_0256: Expected Obj, but got Unknown
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Expected Obj, but got Unknown
		ClearFormatPropsList = new DependencyProperty[8]
		{
			TextElement.ForegroundProperty,
			TextElement.FontFamilyProperty,
			TextElement.FontWeightProperty,
			TextElement.FontStyleProperty,
			TextElement.FontSizeProperty,
			TextElement.BackgroundProperty,
			Inline.TextDecorationsProperty,
			Block.MarginProperty
		};
		TextAlignmentExtProperty = DependencyProperty.Register("TextAlignmentExt", typeof(TextAlignmentExt), typeof(TextFormat));
		StyleKeyProperty = DependencyProperty.Register("StyleKey", typeof(string), typeof(TextFormat));
		NameProperty = DependencyProperty.Register("Name", typeof(string), typeof(TextFormat));
		TextFormatProperty = DependencyProperty.RegisterAttached("TextFormat", typeof(TextFormat), typeof(RichTextBox), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)null, FrameworkPropertyMetadataOptions.Inherits));
		MarginProperty = Block.MarginProperty.AddOwner(typeof(TextFormat));
		FontFamilyProperty = TextElement.FontFamilyProperty.AddOwner(typeof(TextFormat), (PropertyMetadata)(object)new FrameworkPropertyMetadata(HandleTextFormatPropertyChanged));
		FontSizeProperty = TextElement.FontSizeProperty.AddOwner(typeof(TextFormat), (PropertyMetadata)(object)new FrameworkPropertyMetadata(HandleTextFormatPropertyChanged));
		FontWeightProperty = TextElement.FontWeightProperty.AddOwner(typeof(TextFormat), (PropertyMetadata)(object)new FrameworkPropertyMetadata(HandleTextFormatPropertyChanged));
		FontStyleProperty = TextElement.FontStyleProperty.AddOwner(typeof(TextFormat), (PropertyMetadata)(object)new FrameworkPropertyMetadata(HandleTextFormatPropertyChanged));
		TextDecorationsProperty = Inline.TextDecorationsProperty.AddOwner(typeof(TextFormat), (PropertyMetadata)(object)new FrameworkPropertyMetadata(HandleTextFormatPropertyChanged));
		VariantsProperty = Typography.VariantsProperty.AddOwner(typeof(TextFormat), (PropertyMetadata)(object)new FrameworkPropertyMetadata(HandleTextFormatPropertyChanged));
		BackgroundProperty = TextElement.BackgroundProperty.AddOwner(typeof(TextFormat), (PropertyMetadata)(object)new FrameworkPropertyMetadata(HandleTextFormatPropertyChanged, HandleBrushCoerceValue));
		ForegroundProperty = TextElement.ForegroundProperty.AddOwner(typeof(TextFormat), (PropertyMetadata)(object)new FrameworkPropertyMetadata(HandleTextFormatPropertyChanged, HandleBrushCoerceValue));
		TextAlignmentProperty = Block.TextAlignmentProperty.AddOwner(typeof(TextFormat), (PropertyMetadata)(object)new FrameworkPropertyMetadata(HandleTextAlignmentChanged));
		MarkerStyleProperty = List.MarkerStyleProperty.AddOwner(typeof(TextFormat));
		TextIndentProperty = Paragraph.TextIndentProperty.AddOwner(typeof(TextFormat));
		DefaultTextFormat = new TextFormat();
	}

	public TextFormat()
	{
		SetDefaults();
	}

	public void SetDefaults()
	{
		FontFamily = new FontFamily("Tahoma");
		FontSizeInPoints = 11.0;
		FontWeight = FontWeights.Normal;
		FontStyle = FontStyles.Normal;
		TextDecorations = new TextDecorationCollection();
		Variants = FontVariants.Normal;
		Background = Brushes.Transparent;
		Foreground = Brushes.Black;
		TextAlignment = TextAlignment.Left;
		TextAlignmentExt = TextAlignmentExt.None;
		MarkerStyle = TextMarkerStyle.None;
		TextIndent = 0.0;
	}

	public TextFormat(string styleKey)
		: this()
	{
		StyleKey = styleKey;
	}

	public TextFormat(TextStyleData textStyleData)
		: this()
	{
		UpdateTextStyleData(textStyleData);
	}

	public TextFormat(TextFormat tf)
		: this()
	{
		UpdateTextFormat(tf);
	}

	public TextFormat(TextFormat parenTextFormat, System.Windows.Documents.TextRange textRange, bool onlyFirstRun = false)
		: this(parenTextFormat)
	{
		Initialize(textRange, onlyFirstRun);
	}

	public TextFormat(System.Windows.Documents.TextRange textRange, bool onlyFirstRun = false)
		: this()
	{
		Initialize(textRange, onlyFirstRun);
	}

	public TextFormat(FlowDocument document)
		: this()
	{
		FontFamily = document.FontFamily;
		FontSize = document.FontSize;
		FontWeight = document.FontWeight;
		FontStyle = document.FontStyle;
		Background = document.Background ?? Background;
		Foreground = document.Foreground;
		TextAlignment = document.TextAlignment;
		Variants = (FontVariants)((DependencyObject)document).GetValue(VariantsProperty);
	}

	public TextFormat(TextBox control)
		: this()
	{
		FontFamily = control.FontFamily;
		FontSize = control.FontSize;
		FontWeight = control.FontWeight;
		FontStyle = control.FontStyle;
		TextDecorations = control.TextDecorations;
		Background = control.Background ?? Background;
		Foreground = control.Foreground;
		TextAlignment = control.TextAlignment;
		TextAlignmentExt = TextAlignmentExt.None;
		MixedFontFamily = false;
		MixedFontSize = false;
		MixedFontWeight = false;
		MixedFontStyle = false;
		MixedTextDecorations = false;
		MixedForeground = false;
		MixedBackground = false;
		MixedMarkerStyle = false;
		MixedTextAlignment = false;
	}

	public TextFormat(TextFormat tf, TextFormat agreesWith)
		: this(tf)
	{
		if (agreesWith != null)
		{
			SetTextFormatValuesAccordingTo(agreesWith, useDefaultValues: true);
			if (MixedFontFamily || agreesWith.MixedFontFamily || !FontFamily.Equals(agreesWith.FontFamily))
			{
				MixedFontFamily = true;
			}
			if (MixedFontSize || agreesWith.MixedFontSize || Math.Abs(agreesWith.FontSize - FontSize) > 1E-09)
			{
				MixedFontSize = true;
			}
			if (MixedFontWeight || agreesWith.MixedFontWeight || !FontWeight.Equals(agreesWith.FontWeight))
			{
				MixedFontWeight = true;
			}
			if (MixedFontStyle || agreesWith.MixedFontStyle || !FontStyle.Equals(agreesWith.FontStyle))
			{
				MixedFontStyle = true;
			}
			if (MixedTextDecorations || agreesWith.MixedTextDecorations || !((object)TextDecorations).Equals((object?)agreesWith.TextDecorations))
			{
				MixedTextDecorations = true;
			}
			if (MixedForeground || agreesWith.MixedForeground || !AreColorsEqual(Foreground, agreesWith.Foreground))
			{
				MixedForeground = true;
			}
			if (MixedBackground || agreesWith.MixedBackground || !AreColorsEqual(Background, agreesWith.Background, assertOnNull: false))
			{
				MixedBackground = true;
			}
			if (MixedMarkerStyle || agreesWith.MixedMarkerStyle || !MarkerStyle.Equals(agreesWith.MarkerStyle))
			{
				MixedMarkerStyle = true;
			}
			if (MixedTextAlignment || agreesWith.MixedTextAlignment || !TextAlignment.Equals(agreesWith.TextAlignment))
			{
				MixedTextAlignment = true;
			}
			if (MixedStyle || agreesWith.MixedStyle || !StyleKey.Equals(agreesWith.StyleKey))
			{
				MixedStyle = true;
			}
		}
	}

	private void Initialize(System.Windows.Documents.TextRange textRange, bool onlyFirstRun)
	{
		MarkerStyle = GetMarkerStyleForRange(textRange, out var mixed);
		MixedMarkerStyle = mixed;
		Margin = (textRange.GetPropertyValue(Block.MarginProperty) as Thickness?).GetValueOrDefault();
		if (Margin.Value.Left.IsValid() && !Margin.Value.Left.Equals(0.0) && TextIndent.Equals(0.0))
		{
			TextIndent = Margin.Value.Left;
		}
		IEnumerable<Run> enumerable = textRange.EnumerateRunsInRange();
		if (enumerable.IsNullOrEmpty())
		{
			FontFamily = (textRange.GetPropertyValue(TextElement.FontFamilyProperty) as FontFamily) ?? FontFamily;
			FontSize = (textRange.GetPropertyValue(TextElement.FontSizeProperty) as double?) ?? FontSize;
			FontWeight = (textRange.GetPropertyValue(TextElement.FontWeightProperty) as FontWeight?) ?? FontWeight;
			FontStyle = (textRange.GetPropertyValue(TextElement.FontStyleProperty) as FontStyle?) ?? FontStyle;
			Background = (textRange.GetPropertyValue(TextElement.BackgroundProperty) as Brush) ?? Background;
			Foreground = (textRange.GetPropertyValue(TextElement.ForegroundProperty) as Brush) ?? Foreground;
			TextDecorations = (textRange.GetPropertyValue(Inline.TextDecorationsProperty) as TextDecorationCollection) ?? TextDecorations;
			TextAlignment = (textRange.GetPropertyValue(Block.TextAlignmentProperty) as TextAlignment?) ?? TextAlignment;
			Variants = (textRange.GetPropertyValue(Typography.VariantsProperty) as FontVariants?) ?? Variants;
			return;
		}
		List<Run> list = (onlyFirstRun ? enumerable.First().Yield().ToList() : enumerable.ToList());
		TextIndent = (textRange.GetPropertyValue(Paragraph.TextIndentProperty) as double?).GetValueOrDefault();
		if (TextRangeExtension.GetFormattingPropertyFromRuns(list, TextElement.FontFamilyProperty) is FontFamily fontFamily)
		{
			FontFamily = fontFamily;
			MixedFontFamily = false;
		}
		else
		{
			FontFamily = new FontFamily(string.Empty);
			MixedFontFamily = true;
		}
		if (TextRangeExtension.GetFormattingPropertyFromRuns(list, TextElement.FontSizeProperty) is double fontSize)
		{
			FontSize = fontSize;
			MixedFontSize = false;
		}
		else
		{
			MixedFontSize = true;
		}
		if (TextRangeExtension.GetFormattingPropertyFromRuns(list, TextElement.FontWeightProperty) is FontWeight fontWeight)
		{
			FontWeight = fontWeight;
			MixedFontWeight = false;
		}
		else
		{
			MixedFontWeight = true;
		}
		if (TextRangeExtension.GetFormattingPropertyFromRuns(list, TextElement.FontStyleProperty) is FontStyle fontStyle)
		{
			FontStyle = fontStyle;
			MixedFontStyle = false;
		}
		else
		{
			MixedFontStyle = true;
		}
		if (TextRangeExtension.GetFormattingPropertyFromRuns(list, Inline.TextDecorationsProperty, TextDecorationsEquals) is TextDecorationCollection textDecorations)
		{
			TextDecorations = textDecorations;
			MixedTextDecorations = false;
		}
		else
		{
			MixedTextDecorations = true;
		}
		if (TextRangeExtension.GetFormattingPropertyFromRuns(list, Typography.VariantsProperty) is FontVariants variants)
		{
			Variants = variants;
		}
		if (TextRangeExtension.GetFormattingPropertyFromRuns(list, TextElement.BackgroundProperty, (object first, object second) => AreColorsEqual(first as Brush, second as Brush, assertOnNull: false)) is Brush background)
		{
			Background = background;
			MixedBackground = false;
		}
		else if (list.Count <= 1 || list.Select((Run run) => ((DependencyObject)run).GetValue(TextElement.BackgroundProperty)).All((object val) => val == null))
		{
			Background = null;
			MixedBackground = false;
		}
		else
		{
			MixedBackground = true;
		}
		if (TextRangeExtension.GetFormattingPropertyFromRuns(list, TextElement.ForegroundProperty, (object first, object second) => AreColorsEqual(first as Brush, second as Brush)) is Brush foreground)
		{
			Foreground = foreground;
			MixedForeground = false;
		}
		else
		{
			MixedForeground = true;
		}
		if (TextRangeExtension.GetFormattingPropertyFromRuns(list, Block.TextAlignmentProperty) is TextAlignment textAlignment)
		{
			TextAlignmentExt enumValue;
			if (TextAlignment != textAlignment)
			{
				TextAlignment = textAlignment;
			}
			else if (EnumHelper.TryParse<TextAlignmentExt>(textAlignment, out enumValue))
			{
				if (TextAlignmentExt != enumValue)
				{
					TextAlignmentExt = enumValue;
				}
			}
			else
			{
				DebugTools.DevAssert(false, null);
			}
			MixedTextAlignment = false;
		}
		else
		{
			MixedTextAlignment = true;
		}
		string styleKey = TextElementAttachedProperties.GetStyleKey((DependencyObject)(object)list[0]);
		if (styleKey != null)
		{
			StyleKey = ((list.FirstOrDefault((Run run) => TextElementAttachedProperties.GetStyleKey((DependencyObject)(object)run) != styleKey) == null) ? styleKey : null);
		}
	}

	public void UpdateTextStyleData(TextStyleData textStyleData)
	{
		TextStyleData = textStyleData;
		StyleKey = textStyleData.StyleKey;
		BasedOnKey = textStyleData.BaseOnKey;
		Name = textStyleData.StyleName;
		UpdateTextFormat(textStyleData.Style);
	}

	public void UpdateTextFormat(Style style)
	{
		TextStyle textStyle = new TextStyle(style);
		FontSizeInPoints = 11.0;
		if (textStyle.FontWeight.HasValue)
		{
			FontWeight = textStyle.FontWeight.Value;
		}
		if (textStyle.FontStyle.HasValue)
		{
			FontStyle = textStyle.FontStyle.Value;
		}
		if (textStyle.TextIndent.HasValue)
		{
			TextIndent = textStyle.TextIndent.Value;
		}
		else
		{
			TextIndent = 0.0;
		}
		if (textStyle.FontFamily != null)
		{
			FontFamily = textStyle.FontFamily;
		}
		if (textStyle.MarkerStyle.HasValue)
		{
			MarkerStyle = textStyle.MarkerStyle.Value;
		}
		if (textStyle.FontSize.HasValue)
		{
			FontSize = textStyle.FontSize.Value;
		}
		TextDecorations = textStyle.TextDecorations;
		if (textStyle.FontVariants.HasValue)
		{
			Variants = textStyle.FontVariants.Value;
		}
		else
		{
			Variants = FontVariants.Normal;
		}
		if (textStyle.Background != null)
		{
			Background = textStyle.Background;
		}
		if (textStyle.Foreground != null)
		{
			Foreground = textStyle.Foreground;
		}
		else if (Foreground == null)
		{
			Foreground = new SolidColorBrush(Colors.Black);
		}
		if (textStyle.TextAlignment.HasValue)
		{
			TextAlignment = textStyle.TextAlignment.Value;
		}
		if (textStyle.TextAlignmentExt.HasValue)
		{
			TextAlignmentExt = textStyle.TextAlignmentExt.Value;
		}
	}

	public void UpdateTextFormat(TextFormat tf)
	{
		if (tf != null)
		{
			StyleKey = tf.StyleKey;
			BasedOnKey = tf.BasedOnKey;
			TextStyleData = tf.TextStyleData;
			Name = tf.Name;
			FontFamily = tf.FontFamily;
			FontSize = tf.FontSize;
			FontWeight = tf.FontWeight;
			FontStyle = tf.FontStyle;
			TextDecorations = tf.TextDecorations?.Clone();
			Variants = tf.Variants;
			Background = tf.Background;
			Foreground = tf.Foreground;
			TextAlignment = tf.TextAlignment;
			TextAlignmentExt = tf.TextAlignmentExt;
			MarkerStyle = tf.MarkerStyle;
			MixedFontFamily = tf.MixedFontFamily;
			MixedFontSize = tf.MixedFontSize;
			MixedFontWeight = tf.MixedFontWeight;
			MixedFontStyle = tf.MixedFontStyle;
			MixedTextDecorations = tf.MixedTextDecorations;
			MixedForeground = tf.MixedForeground;
			MixedBackground = tf.MixedBackground;
			MixedMarkerStyle = tf.MixedMarkerStyle;
			MixedTextAlignment = tf.MixedTextAlignment;
			Margin = tf.Margin;
			TextIndent = tf.TextIndent;
		}
	}

	private static TextMarkerStyle GetMarkerStyleForRange(System.Windows.Documents.TextRange textRange, out bool mixed)
	{
		mixed = false;
		List list = WpfUtils.FindLogicalAncestor<List>(textRange.Start.Parent);
		List list2 = WpfUtils.FindLogicalAncestor<List>(textRange.End.Parent);
		if (textRange.End.Parent is FlowDocument flowDocument)
		{
			list2 = flowDocument.Blocks.LastBlock as List;
		}
		if (list?.MarkerStyle != list2?.MarkerStyle)
		{
			mixed = true;
			return TextMarkerStyle.None;
		}
		return list?.MarkerStyle ?? TextMarkerStyle.None;
	}

	public TextFormat Clone()
	{
		return new TextFormat(this);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public static TextFormat GetTextFormatForWholeDocument(FlowDocument document)
	{
		TextFormat textFormat = new TextFormat(new System.Windows.Documents.TextRange(document.ContentStart, document.ContentEnd));
		TextFormat textFormat2 = new TextFormat(document);
		if (textFormat2.Background == null || !AreColorsEqual(textFormat.Background, textFormat2.Background, assertOnNull: false))
		{
			textFormat.Background = Brushes.Transparent;
			textFormat.MixedBackground = true;
		}
		return textFormat;
	}

	private static void HandleTextFormatPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (d is TextFormat textFormat && (e.NewValue != null || e.OldValue != null) && (e.NewValue == null || !e.NewValue.Equals(e.OldValue)))
		{
			if (e.Property == FontSizeProperty)
			{
				textFormat.FirePropertyChanged("FontSizeInPoints");
			}
			textFormat.FormatChanged?.Invoke(e);
		}
	}

	private static object HandleBrushCoerceValue(DependencyObject d, object basevalue)
	{
		if (basevalue is Brush brush && !((Freezable)brush).IsFrozen)
		{
			return ((Freezable)brush).GetCurrentValueAsFrozen();
		}
		return basevalue;
	}

	private static void HandleTextAlignmentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (!(d is TextFormat textFormat))
		{
			return;
		}
		if (EnumHelper.TryParse<TextAlignmentExt>(e.NewValue, out var enumValue))
		{
			if (textFormat.TextAlignmentExt != enumValue)
			{
				textFormat.TextAlignmentExt = enumValue;
			}
		}
		else
		{
			DebugTools.DevAssert(false, null);
		}
		if (textFormat.FormatChanged != null)
		{
			textFormat.FormatChanged(e);
		}
	}

	public void ApplyAllTextFormatValuesToControl(ITextFormatCreation control, Block block = null)
	{
		control.ApplyTextFormatPropertyValueToControl(FontFamilyProperty, FontFamily, block);
		control.ApplyTextFormatPropertyValueToControl(FontSizeProperty, FontSize, block);
		control.ApplyTextFormatPropertyValueToControl(FontWeightProperty, FontWeight, block);
		control.ApplyTextFormatPropertyValueToControl(FontStyleProperty, FontStyle, block);
		control.ApplyTextFormatPropertyValueToControl(TextDecorationsProperty, TextDecorations, block);
		control.ApplyTextFormatPropertyValueToControl(VariantsProperty, Variants);
		control.ApplyTextFormatPropertyValueToControl(BackgroundProperty, Background, block);
		control.ApplyTextFormatPropertyValueToControl(ForegroundProperty, Foreground, block);
		control.ApplyTextFormatPropertyValueToControl(TextAlignmentProperty, TextAlignment);
		control.ApplyTextFormatPropertyValueToControl(MarkerStyleProperty, MarkerStyle);
		control.ApplyTextFormatPropertyValueToControl(MarginProperty, Margin);
		if (control is ICurrentTextFormatProperty)
		{
			((ICurrentTextFormatProperty)control).CurrentTextFormat = Clone();
		}
	}

	public static void SetTextFormat(DependencyProperty property, object value, TextBox control)
	{
		if (property == FontFamilyProperty)
		{
			control.FontFamily = (FontFamily)value;
		}
		else if (property == FontSizeProperty)
		{
			control.FontSize = (double)value;
		}
		else if (property == FontWeightProperty)
		{
			control.FontWeight = (FontWeight)value;
		}
		else if (property == FontStyleProperty)
		{
			control.FontStyle = (FontStyle)value;
		}
		else if (property == TextDecorationsProperty)
		{
			control.TextDecorations = (TextDecorationCollection)value;
		}
		else if (property == BackgroundProperty)
		{
			control.Background = (Brush)value;
		}
		else if (property == ForegroundProperty)
		{
			control.Foreground = (Brush)value;
		}
		else if (property == TextAlignmentProperty)
		{
			control.TextAlignment = (TextAlignment)value;
		}
		else if (property == MarginProperty)
		{
			control.Margin = (Thickness)value;
		}
	}

	public static void SetTextFormat(DependencyProperty property, object value, FlowDocument document)
	{
		if (property == FontFamilyProperty)
		{
			document.FontFamily = (FontFamily)value;
			return;
		}
		if (property == FontSizeProperty)
		{
			document.FontSize = (double)value;
			return;
		}
		if (property == FontWeightProperty)
		{
			document.FontWeight = (FontWeight)value;
			return;
		}
		if (property == FontStyleProperty)
		{
			document.FontStyle = (FontStyle)value;
			return;
		}
		if (property == TextDecorationsProperty)
		{
			((DependencyObject)document).SetValue(TextDecorationsProperty, value);
			{
				foreach (Block block in document.Blocks)
				{
					if (!(block is Paragraph paragraph))
					{
						continue;
					}
					foreach (Inline inline in paragraph.Inlines)
					{
						TextDecorationCollection textDecorationCollection = (TextDecorationCollection)((DependencyObject)inline).GetValue(TextDecorationsProperty);
						int? num = ((TextDecorationCollection)value)?.Count;
						if (value != null && textDecorationCollection != null && num > 0 && num != textDecorationCollection.Count)
						{
							((DependencyObject)inline).SetValue(TextDecorationsProperty, value);
						}
					}
				}
				return;
			}
		}
		if (property == VariantsProperty)
		{
			((DependencyObject)document).SetValue(VariantsProperty, value);
		}
		else if (property == BackgroundProperty)
		{
			((DependencyObject)document).SetValue(BackgroundProperty, value);
		}
		else if (property == ForegroundProperty)
		{
			((DependencyObject)document).SetValue(ForegroundProperty, value);
		}
		else if (property == MarginProperty)
		{
			((DependencyObject)document).SetValue(MarginProperty, value);
		}
		else if (property == TextAlignmentProperty)
		{
			((DependencyObject)document).SetValue(TextAlignmentProperty, value);
		}
		else if (property == MarkerStyleProperty)
		{
			((DependencyObject)document).SetValue(List.MarkerStyleProperty, value);
		}
		else if (property == FrameworkElement.StyleProperty)
		{
			document.Style = (Style)value;
		}
		else if (property == StyleKeyProperty)
		{
			((DependencyObject)document).SetValue(StyleKeyProperty, value);
		}
	}

	private void FirePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public static void CopyTextFormat(FlowDocument from, FlowDocument to)
	{
		to.FontFamily = from.FontFamily;
		to.FontSize = from.FontSize;
		to.FontWeight = from.FontWeight;
		to.FontStyle = from.FontStyle;
		to.Background = from.Background;
		to.Foreground = from.Foreground;
		to.TextAlignment = from.TextAlignment;
		((DependencyObject)to).SetValue(VariantsProperty, ((DependencyObject)from).GetValue(VariantsProperty));
	}

	public static System.Windows.Documents.TextRange TextRange(RichTextBox text)
	{
		return new System.Windows.Documents.TextRange(text.Document.ContentStart, text.Document.ContentEnd);
	}

	public void ApplyTextFormat(System.Windows.Documents.TextRange textRange)
	{
		ApplyPropertyValueFormat(FontFamilyProperty, FontFamily, textRange);
		ApplyPropertyValueFormat(FontSizeProperty, FontSize, textRange);
		ApplyPropertyValueFormat(FontWeightProperty, FontWeight, textRange);
		ApplyPropertyValueFormat(FontStyleProperty, FontStyle, textRange);
		ApplyPropertyValueFormat(TextDecorationsProperty, TextDecorations, textRange);
		ApplyPropertyValueFormat(VariantsProperty, Variants, textRange);
		ApplyPropertyValueFormat(BackgroundProperty, Background, textRange);
		ApplyPropertyValueFormat(ForegroundProperty, Foreground, textRange);
		ApplyPropertyValueFormat(TextAlignmentProperty, TextAlignment, textRange);
		ApplyPropertyValueFormat(MarkerStyleProperty, MarkerStyle, textRange);
		ApplyPropertyValueFormat(MarginProperty, Margin, textRange);
	}

	public static bool AreColorsEqual(Brush first, Brush second, bool assertOnNull = true)
	{
		if (assertOnNull)
		{
			DebugTools.AssertNotNull(first, null);
			DebugTools.AssertNotNull(second, null);
		}
		if (first == null && second == null)
		{
			return true;
		}
		if (first == null || second == null)
		{
			return false;
		}
		SolidColorBrush solidColorBrush = first as SolidColorBrush;
		SolidColorBrush solidColorBrush2 = second as SolidColorBrush;
		if (DebugTools.AssertNotNull(solidColorBrush, null).Passed && DebugTools.AssertNotNull(solidColorBrush2, null).Passed)
		{
			return solidColorBrush.Color == solidColorBrush2.Color;
		}
		return false;
	}

	public static void ApplyPropertyValueFormat(DependencyProperty property, object value, System.Windows.Documents.TextRange textRange)
	{
		if (value == null)
		{
			return;
		}
		if (property == FontFamilyProperty && !value.Equals(textRange.GetPropertyValue(FontFamilyProperty)))
		{
			textRange.ApplyPropertyValue(FontFamilyProperty, (FontFamily)value);
		}
		else if (property == FontSizeProperty && !value.Equals(textRange.GetPropertyValue(FontSizeProperty)))
		{
			double fontSize = (double)value;
			SynchFontSizeOnScriptRunsWrapperCmd synchFontSizeOnScriptRunsWrapperCmd = SynchFontSizeOnScriptRunsWrapperCmd.CreateSynchFontSizeOnScriptRunsWrapperCmd(textRange, fontSize, () =>
			{
				textRange.ApplyPropertyValue(TextElement.FontSizeProperty, fontSize);
			}, "Set FontSize on text");
			if (synchFontSizeOnScriptRunsWrapperCmd != null)
			{
				CommandBuffer.Execute(synchFontSizeOnScriptRunsWrapperCmd);
			}
		}
		else if (property == FontWeightProperty && !value.Equals(textRange.GetPropertyValue(FontWeightProperty)))
		{
			textRange.ApplyPropertyValue(FontWeightProperty, (FontWeight)value);
		}
		else if (property == FontStyleProperty && !value.Equals(textRange.GetPropertyValue(FontStyleProperty)))
		{
			textRange.ApplyPropertyValue(FontStyleProperty, (FontStyle)value);
		}
		else if (property == TextDecorationsProperty && !value.Equals(textRange.GetPropertyValue(TextDecorationsProperty)))
		{
			textRange.ApplyPropertyValue(TextDecorationsProperty, value);
		}
		else if (property == VariantsProperty && !value.Equals(textRange.GetPropertyValue(VariantsProperty)))
		{
			textRange.ApplyPropertyValue(VariantsProperty, value);
		}
		else if (property == BackgroundProperty && !value.Equals(textRange.GetPropertyValue(BackgroundProperty)))
		{
			textRange.ApplyPropertyValue(BackgroundProperty, (Brush)value);
		}
		else if (property == ForegroundProperty && !value.Equals(textRange.GetPropertyValue(ForegroundProperty)))
		{
			textRange.ApplyPropertyValue(ForegroundProperty, (Brush)value);
		}
		else if (property == TextAlignmentProperty && !value.Equals(textRange.GetPropertyValue(TextAlignmentProperty)))
		{
			textRange.ApplyPropertyValue(TextAlignmentProperty, (TextAlignment?)value);
		}
	}

	public void UpdateAccordingTo(TextFormat tf)
	{
		if (tf != null && this != tf)
		{
			if (!tf.TextAlignment.Equals(TextAlignment))
			{
				TextAlignment = tf.TextAlignment;
			}
			SetTextFormatValuesAccordingTo(tf, useDefaultValues: false);
			if (!tf.MixedFontFamily.Equals(MixedFontFamily))
			{
				MixedFontFamily = tf.MixedFontFamily;
			}
			if (!tf.MixedFontSize.Equals(MixedFontSize))
			{
				MixedFontSize = tf.MixedFontSize;
			}
			if (!tf.MixedFontWeight.Equals(MixedFontWeight))
			{
				MixedFontWeight = tf.MixedFontWeight;
			}
			if (!tf.MixedFontStyle.Equals(MixedFontStyle))
			{
				MixedFontStyle = tf.MixedFontStyle;
			}
			if (!tf.MixedTextDecorations.Equals(MixedTextDecorations))
			{
				MixedTextDecorations = tf.MixedTextDecorations;
			}
			if (!tf.MixedForeground.Equals(MixedForeground))
			{
				MixedForeground = tf.MixedForeground;
			}
			if (!tf.MixedBackground.Equals(MixedBackground))
			{
				MixedBackground = tf.MixedBackground;
			}
			if (!tf.MixedMarkerStyle.Equals(MixedMarkerStyle))
			{
				MixedMarkerStyle = tf.MixedMarkerStyle;
			}
			if (!tf.MixedTextAlignment.Equals(MixedTextAlignment))
			{
				MixedTextAlignment = tf.MixedTextAlignment;
			}
			if (!tf.MixedStyle.Equals(MixedStyle))
			{
				MixedStyle = tf.MixedStyle;
			}
			if (!tf.FontSizeInPoints.Equals(FontSizeInPoints))
			{
				FontSizeInPoints = tf.FontSizeInPoints;
			}
		}
	}

	private void SetTextFormatValuesAccordingTo(TextFormat tf, bool useDefaultValues)
	{
		if (!tf.FontFamily.Equals(FontFamily))
		{
			FontFamily = (useDefaultValues ? new FontFamily(string.Empty) : tf.FontFamily);
		}
		if (!tf.FontWeight.Equals(FontWeight))
		{
			FontWeight = (useDefaultValues ? FontWeights.Normal : tf.FontWeight);
		}
		if (!tf.FontStyle.Equals(FontStyle))
		{
			FontStyle = (useDefaultValues ? FontStyles.Normal : tf.FontStyle);
		}
		if (TextDecorations != null && !EqualsAllValues(tf.TextDecorations, TextDecorations))
		{
			TextDecorations = (useDefaultValues ? new TextDecorationCollection() : tf.TextDecorations);
		}
		if (!tf.Variants.Equals(Variants))
		{
			Variants = ((!useDefaultValues) ? tf.Variants : FontVariants.Normal);
		}
		if (Background != null && !AreColorsEqual(tf.Background, Background, assertOnNull: false))
		{
			Background = (useDefaultValues ? Brushes.Transparent : tf.Background);
		}
		if (!AreColorsEqual(tf.Foreground, Foreground))
		{
			Foreground = (useDefaultValues ? Brushes.Black : tf.Foreground);
		}
		if (!tf.MarkerStyle.Equals(MarkerStyle))
		{
			MarkerStyle = ((!useDefaultValues) ? tf.MarkerStyle : TextMarkerStyle.None);
		}
		if (tf.StyleKey == null || !tf.StyleKey.Equals(StyleKey))
		{
			StyleKey = "";
		}
		if (!tf.TextAlignmentExt.Equals(TextAlignmentExt))
		{
			TextAlignmentExt = (useDefaultValues ? TextAlignmentExt.None : tf.TextAlignmentExt);
		}
	}

	public static bool TextDecorationsEquals(object object1, object object2)
	{
		if (object1 is ICollection<TextDecoration> t && object2 is ICollection<TextDecoration> t2)
		{
			return EqualsAllValues(t, t2);
		}
		return false;
	}

	internal static bool EqualsAllValues(ICollection<TextDecoration> t1, ICollection<TextDecoration> t2)
	{
		if (t1.Count != t2.Count)
		{
			return false;
		}
		foreach (TextDecoration item in t1)
		{
			if (!t2.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public void SetValueSafely(DependencyProperty prop, object value)
	{
		try
		{
			((DependencyObject)this).SetValue(prop, value);
		}
		catch (ArgumentException ex)
		{
			DebugTools.DevAssert(false, ex.Message);
		}
	}
}
