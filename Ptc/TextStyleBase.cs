using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using JetBrains.Annotations;
using Ptc.Core;
using Ptc.Wpf;

namespace Ptc;

public abstract class TextStyleBase : ITextStyle, ITextStyleObject
{
	public const char StyleUniqueKeySign = '~';

	public const int FontSizeRoundingDecimal = 3;

	protected string _baseOnKey;

	protected FontFamily _fontFamily;

	protected FontWeight? _fontWeight;

	protected FontStyle? _fontStyle;

	protected FontStretch _fontStretch;

	protected Thickness? _margin;

	protected Brush? _background;

	protected Brush? _foreground;

	protected TextEffectCollection _textEffectCollection;

	[CanBeNull]
	protected TextDecorationCollection _textDecorationCollection;

	protected BaselineAlignment _baselineAlignment;

	protected TextAlignment? _textAlignment;

	protected TextMarkerStyle? _markerStyle;

	protected double? _fontSize;

	protected double? _textIndent;

	protected FontVariants? _fontVariants;

	protected Hashtable _htPropertyToIndex = new Hashtable();

	protected Hashtable _htDeletedPropertyToIndex = new Hashtable();

	protected Hashtable _htOldPropertyToIndex = new Hashtable();

	public double Weight { get; }

	public double? TextIndent
	{
		get
		{
			return _textIndent;
		}
		set
		{
			Update("TextIndent", value);
		}
	}

	public FontStyle? FontStyle
	{
		get
		{
			return _fontStyle;
		}
		set
		{
			Update("FontStyle", value);
		}
	}

	public string Name { get; set; }

	public string StyleKey { get; set; }

	public Style Style { get; private set; }

	public string BasedOnKey
	{
		get
		{
			return _baseOnKey;
		}
		set
		{
			_baseOnKey = value;
		}
	}

	public FontWeight? FontWeight
	{
		get
		{
			return _fontWeight;
		}
		set
		{
			Update("FontWeight", value);
		}
	}

	public double? FontSize
	{
		get
		{
			return _fontSize;
		}
		set
		{
			Update("FontSize", value);
		}
	}

	public Thickness? Margin
	{
		get
		{
			return _margin;
		}
		set
		{
			Update("Margin", value);
		}
	}

	public double Stretch { get; }

	public FontFamily FontFamily
	{
		get
		{
			return _fontFamily;
		}
		set
		{
			Update("FontFamily", value);
		}
	}

	public bool Bold { get; }

	public bool Italic { get; }

	public bool Normal { get; }

	public bool Oblique { get; }

	public Brush? Background
	{
		get
		{
			return _background;
		}
		set
		{
			Update("Background", value);
		}
	}

	public Brush? Foreground
	{
		get
		{
			return _foreground;
		}
		set
		{
			Update("Foreground", value);
		}
	}

	public TextMarkerStyle? MarkerStyle
	{
		get
		{
			return _markerStyle;
		}
		set
		{
			Update("MarkerStyle", value);
		}
	}

	[CanBeNull]
	public TextDecorationCollection TextDecorations
	{
		get
		{
			return _textDecorationCollection;
		}
		set
		{
			Update("TextDecorations", value);
		}
	}

	public FontVariants? FontVariants
	{
		get
		{
			return _fontVariants;
		}
		set
		{
			Update("Variants", value);
		}
	}

	public TextEffectCollection TextEffects => _textEffectCollection;

	public BaselineAlignment? BaselineAlignment
	{
		get
		{
			return _baselineAlignment;
		}
		set
		{
			Update("BaselineAlignment", value);
		}
	}

	public TextAlignmentExt? TextAlignmentExt => null;

	public TextAlignment? TextAlignment
	{
		get
		{
			return _textAlignment;
		}
		set
		{
			Update("TextAlignment", value);
		}
	}

	public bool Condenst { get; }

	protected TextStyleBase(TextStyleData textStyleData, bool basedOnValues = true)
	{
		if (textStyleData != null)
		{
			UpdateDeletedProperties(textStyleData.OldStyle);
			Style = CloneStyleAndSetters(textStyleData.Style);
			StyleKey = textStyleData.StyleKey;
			Name = textStyleData.StyleName;
			_baseOnKey = textStyleData.BaseOnKey;
			if (basedOnValues)
			{
				UpdateBasedOnMembersValue(Style.BasedOn);
			}
		}
	}

	public void UpdateDeletedProperties(Style oldStyle)
	{
		if (oldStyle != null)
		{
			int num = 0;
			foreach (Setter item in oldStyle.Setters.OfType<Setter>())
			{
				_htDeletedPropertyToIndex[item.Property.Name] = num;
				_htOldPropertyToIndex[item.Property.Name] = item.Value;
				num++;
			}
			if (!_htOldPropertyToIndex.ContainsKey(TextElement.ForegroundProperty.Name))
			{
				_htOldPropertyToIndex[TextElement.ForegroundProperty.Name] = GetBasedOnSetterValue(oldStyle, TextElement.ForegroundProperty.Name) ?? new SolidColorBrush(Colors.Black);
			}
			if (!_htOldPropertyToIndex.ContainsKey(TextElement.BackgroundProperty.Name))
			{
				_htOldPropertyToIndex[TextElement.BackgroundProperty.Name] = GetBasedOnSetterValue(oldStyle, TextElement.BackgroundProperty.Name) ?? new SolidColorBrush(Colors.Transparent);
			}
			if (!_htOldPropertyToIndex.ContainsKey(TextElement.FontWeightProperty.Name))
			{
				_htOldPropertyToIndex[TextElement.FontWeightProperty.Name] = GetBasedOnSetterValue(oldStyle, TextElement.FontWeightProperty.Name) ?? ((object)FontWeights.Normal);
			}
			if (!_htOldPropertyToIndex.ContainsKey(TextElement.FontStyleProperty.Name))
			{
				_htOldPropertyToIndex[TextElement.FontStyleProperty.Name] = GetBasedOnSetterValue(oldStyle, TextElement.FontStyleProperty.Name) ?? ((object)FontStyles.Normal);
			}
			if (!_htOldPropertyToIndex.ContainsKey(TextElement.FontSizeProperty.Name))
			{
				_htOldPropertyToIndex[TextElement.FontSizeProperty.Name] = GetBasedOnSetterValue(oldStyle, TextElement.FontSizeProperty.Name) ?? ((object)WpfUtils.PointsToDips(11.0));
			}
		}
		oldStyle = null;
	}

	protected TextStyleBase(Style style)
	{
		Style = CloneStyleAndSetters(style);
		UpdateBasedOnMembersValue(Style.BasedOn);
	}

	protected TextStyleBase(TextFormat textFormat, bool reset = false)
	{
		Style = new Style(typeof(IFrameworkInputElement), null);
		BasedOnKey = (textFormat.BasedOnKey.IsNullOrEmpty() ? null : textFormat.BasedOnKey);
		StyleKey = textFormat.StyleKey ?? TextStyleUniqueKeyGenerator(StyleActionTypeEnum.New.ToString());
		if (Name == null || Name == "areaLayoutStyle" || Name == "headerLayoutStyle" || Name == "footerLayoutStyle")
		{
			Name = TextStyleStripKeyGenerator(StyleKey);
		}
		if (textFormat.FontFamily.Source.IsNotEmpty() | reset)
		{
			FontFamily = textFormat.FontFamily;
		}
		else
		{
			FontFamily = new FontFamily("Tahoma");
		}
		if (!textFormat.MixedFontWeight | reset)
		{
			FontWeight = textFormat.FontWeight;
		}
		else
		{
			FontWeight = FontWeights.Normal;
		}
		if (!textFormat.MixedFontSize | reset)
		{
			FontSize = textFormat.FontSize;
		}
		else
		{
			FontSize = WpfUtils.PointsToDips(11.0);
		}
		if (!textFormat.MixedFontStyle | reset)
		{
			FontStyle = textFormat.FontStyle;
		}
		else
		{
			FontStyle = FontStyles.Normal;
		}
		if (!textFormat.MixedBackground | reset)
		{
			Update("Background", textFormat.Background ?? new SolidColorBrush(Colors.Transparent));
		}
		else if (textFormat.MixedBackground)
		{
			Update("Background", new SolidColorBrush(Colors.Transparent));
		}
		if (!textFormat.MixedForeground | reset)
		{
			Update("Foreground", textFormat.Foreground);
		}
		else
		{
			Update("Foreground", new SolidColorBrush(Colors.Black));
		}
		if (!textFormat.Margin.Equals(default(Thickness)) | reset)
		{
			Margin = textFormat.Margin;
		}
		if (!textFormat.MixedMarkerStyle | reset)
		{
			MarkerStyle = textFormat.MarkerStyle;
		}
		else if (textFormat.MixedMarkerStyle)
		{
			MarkerStyle = TextMarkerStyle.None;
		}
		Update("TextIndent", textFormat.TextIndent);
		if (!textFormat.MixedTextAlignment | reset)
		{
			TextAlignment = textFormat.TextAlignment;
		}
		else
		{
			TextAlignment = System.Windows.TextAlignment.Left;
		}
		TextDecorationCollection textDecorations = textFormat.TextDecorations;
		if ((textDecorations != null && textDecorations.Count >= 0) | reset)
		{
			Update("TextDecorations", textFormat.TextDecorations);
		}
		if ((textFormat.Variants != System.Windows.FontVariants.Normal) | reset)
		{
			FontVariants = textFormat.Variants;
		}
	}

	protected TextStyleBase(string name)
		: this(new TextStyleData(name, TextStyleUniqueKeyGenerator(name), new Style()))
	{
	}

	protected TextStyleBase(string name, string key)
		: this(new TextStyleData(name, key, new Style()))
	{
	}

	public Dictionary<string, TextStylePropertyInfoExt> GetSetters(Style textStyle, Dictionary<string, TextStylePropertyInfoExt> setterCollection, bool isInherited = false)
	{
		if (textStyle.BasedOn != null)
		{
			GetSetters(textStyle.BasedOn, setterCollection, isInherited: true);
		}
		foreach (Setter item in textStyle.Setters.OfType<Setter>())
		{
			object obj = item.Value;
			if (item.Property.Name == "FontSize")
			{
				obj = Math.Round(WpfUtils.DipsToPoints((double)obj), 1);
			}
			setterCollection[item.Property.Name] = new TextStylePropertyInfoExt(isInherited, obj);
		}
		return setterCollection;
	}

	protected Style CloneStyleAndSetters(Style style)
	{
		Style style2 = new Style(style.TargetType, style.BasedOn);
		CloneSetters(style.Setters, style2);
		return style2;
	}

	public static Style CloneStyle(Style style)
	{
		if (style == null)
		{
			return null;
		}
		Style style2 = new Style(style.TargetType, style.BasedOn);
		foreach (Setter item in style.Setters.OfType<Setter>())
		{
			style2.Setters.Add(new Setter(item.Property, item.Value));
		}
		return style2;
	}

	public static string TextStyleUniqueKeyGenerator(string key)
	{
		return TextStyleStripKeyGenerator(key) + "~" + DateTime.Now.Ticks;
	}

	public static string TextStyleStripKeyGenerator(string key)
	{
		if (key.Split('~').Length != 1)
		{
			return key.Substring(0, key.LastIndexOf('~'));
		}
		return key;
	}

	public void MergeBasedOn()
	{
		_baseOnKey = null;
		ClearHeritageProperties();
		_htPropertyToIndex.Clear();
		if (Style.BasedOn == null)
		{
			return;
		}
		Style style = CloneStyleAndSetters(Style);
		MergeBasedOnSetters(style, style.BasedOn);
		style.BasedOn = null;
		Style = style;
		int num = 0;
		foreach (Setter item in Style.Setters.OfType<Setter>())
		{
			_htPropertyToIndex[item.Property.Name] = num;
			num++;
			UpdateMemberValue(item.Property.Name, item.Value);
		}
	}

	public static void MergeBasedOnSetters(Style style, Style basedOn)
	{
		if (basedOn.BasedOn != null)
		{
			MergeBasedOnSetters(style, basedOn.BasedOn);
		}
		foreach (Setter item in basedOn.Setters.OfType<Setter>())
		{
			if (style.GetSetterValue(item.Property) == null)
			{
				style.Setters.Add(new Setter(item.Property, item.Value));
			}
		}
	}

	public void UpdateBasedOn(ITextStyle basedOn, ICollection<TextStyleData> stylesCollection, bool isFixInHeritage = true)
	{
		Style basedOn2 = null;
		_baseOnKey = null;
		ClearHeritageProperties();
		if (basedOn != null)
		{
			if ((basedOn.BasedOnKey != null) & isFixInHeritage)
			{
				TextStyle basedOn3 = new TextStyle(stylesCollection.FirstOrDefault((TextStyleData styleData) => styleData.StyleKey == basedOn.BasedOnKey));
				basedOn.UpdateBasedOn(basedOn3, stylesCollection);
			}
			_baseOnKey = basedOn.StyleKey;
			basedOn2 = basedOn.Style;
		}
		Style style = new Style(Style.TargetType, basedOn2);
		_htPropertyToIndex.Clear();
		if (basedOn != null)
		{
			foreach (Setter item in Style.Setters.OfType<Setter>())
			{
				object setterValue = basedOn.GetSetterValue(item.Property.Name, isFixInHeritage);
				bool flag;
				if (setterValue is Brush brush)
				{
					flag = ((object)brush).ToString() != item.Value.ToString();
				}
				else if (setterValue is double value)
				{
					flag = !Math.Round(value, 3).Equals(Math.Round((double)item.Value, 3));
				}
				else
				{
					flag = ((!(setterValue is TextDecorationCollection textDecorationCollection)) ? (setterValue != null && !setterValue.Equals(item.Value)) : (textDecorationCollection.Count != ((TextDecorationCollection)item.Value).Count));
				}
				if (((setterValue == null) | flag) || !isFixInHeritage)
				{
					style.Setters.Add(new Setter(item.Property, item.Value));
					_htPropertyToIndex[item.Property.Name] = style.Setters.Count - 1;
					UpdateMemberValue(item.Property.Name, item.Value);
				}
			}
		}
		UpdateBasedOnMembersValue(style.BasedOn);
		Style = style;
	}

	protected void ClearHeritageProperties()
	{
		if (Style.BasedOn == null)
		{
			return;
		}
		foreach (Setter item in Style.BasedOn.Setters.OfType<Setter>())
		{
			if (!_htPropertyToIndex.ContainsKey(item.Property.Name))
			{
				UpdateMemberValue(item.Property.Name, null);
			}
		}
	}

	protected void UpdateMemberValue(string propertyName, object value)
	{
		if (propertyName == null)
		{
			return;
		}
		switch (propertyName.Length)
		{
		case 10:
			switch (propertyName[2])
			{
			case 'n':
				if (!(propertyName == "FontWeight"))
				{
					if (propertyName == "FontFamily")
					{
						_fontFamily = (FontFamily)value;
					}
				}
				else
				{
					_fontWeight = (FontWeight?)value;
				}
				break;
			case 'c':
				if (propertyName == "Background")
				{
					_background = (Brush)value;
				}
				break;
			case 'r':
				if (propertyName == "Foreground")
				{
					_foreground = (Brush)value;
				}
				break;
			case 'x':
				if (propertyName == "TextIndent")
				{
					_textIndent = (double?)value;
				}
				break;
			}
			break;
		case 8:
			switch (propertyName[0])
			{
			case 'F':
				if (propertyName == "FontSize")
				{
					_fontSize = (double?)value;
				}
				break;
			case 'V':
				if (propertyName == "Variants")
				{
					_fontVariants = (FontVariants?)value;
				}
				break;
			}
			break;
		case 9:
			if (propertyName == "FontStyle")
			{
				_fontStyle = (FontStyle?)value;
			}
			break;
		case 20:
			if (propertyName == "TextEffectCollection")
			{
				_textEffectCollection = (TextEffectCollection)value;
			}
			break;
		case 15:
			if (propertyName == "TextDecorations")
			{
				_textDecorationCollection = (TextDecorationCollection)value;
			}
			break;
		case 17:
			if (propertyName == "BaselineAlignment")
			{
				_baselineAlignment = (BaselineAlignment)value;
			}
			break;
		case 13:
			if (propertyName == "TextAlignment")
			{
				_textAlignment = (TextAlignment?)value;
			}
			break;
		case 11:
			if (propertyName == "MarkerStyle")
			{
				_markerStyle = value as TextMarkerStyle?;
			}
			break;
		case 6:
			if (propertyName == "Margin")
			{
				_margin = (Thickness?)value;
			}
			break;
		case 7:
		case 12:
		case 14:
		case 16:
		case 18:
		case 19:
			break;
		}
	}

	protected void UpdateBasedOnMembersValue(Style style)
	{
		if (style == null)
		{
			return;
		}
		UpdateBasedOnMembersValue(style.BasedOn);
		foreach (Setter item in style.Setters.OfType<Setter>())
		{
			if (!_htPropertyToIndex.ContainsKey(item.Property.Name))
			{
				UpdateMemberValue(item.Property.Name, item.Value);
			}
		}
	}

	protected void CloneSetters(SetterBaseCollection setters, Style style)
	{
		foreach (Setter item in setters.OfType<Setter>())
		{
			style.Setters.Add(new Setter(item.Property, item.Value));
			_htPropertyToIndex[item.Property.Name] = style.Setters.Count - 1;
			_htDeletedPropertyToIndex.Remove(item.Property.Name);
			UpdateMemberValue(item.Property.Name, item.Value);
		}
	}

	public bool IsDeletedProperty(string propertyName, object value)
	{
		if (_htDeletedPropertyToIndex.ContainsKey(propertyName) && value != null)
		{
			return _htOldPropertyToIndex[propertyName].ToString().Equals(value.ToString());
		}
		return false;
	}

	public bool IsModifyProperty(string propertyName, object value)
	{
		if (value != null && _htOldPropertyToIndex.ContainsKey(propertyName) && !_htOldPropertyToIndex[propertyName].Equals(value))
		{
			return true;
		}
		return false;
	}

	public bool IsModifyPropertyCollection(string propertyName, ICollection value)
	{
		if (value != null && _htOldPropertyToIndex.ContainsKey(propertyName) && ((ICollection)_htOldPropertyToIndex[propertyName]).Count != value.Count)
		{
			return true;
		}
		return false;
	}

	public bool IsModifyPropertyString(string propertyName, object value)
	{
		if (value != null && _htOldPropertyToIndex.ContainsKey(propertyName) && !_htOldPropertyToIndex[propertyName].ToString().Equals(value.ToString()))
		{
			return true;
		}
		return false;
	}

	public bool IsModifyProperty(string propertyName, double value, double tolerance)
	{
		if (_htOldPropertyToIndex.ContainsKey(propertyName))
		{
			return Math.Abs(double.Parse(_htOldPropertyToIndex[propertyName].ToString()) - value) > tolerance;
		}
		return false;
	}

	protected void Update(string propertyName, object value)
	{
		Style = CloneStyleAndSetters(Style);
		SetSetterValue(propertyName, value);
		UpdateMemberValue(propertyName, GetSetterValue(propertyName, isFixInHeritage: true));
	}

	public FieldInfo GetDependencyProperties(Type type, string propertyName)
	{
		IEnumerable<FieldInfo> source = from p in type.GetFields(BindingFlags.Static | BindingFlags.Public)
			where p.Name == propertyName + "Property"
			select p;
		if (source.Count() <= 0)
		{
			return null;
		}
		return source.FirstOrDefault();
	}

	public object GetSetterValue(string propertyName, bool isFixInHeritage = false)
	{
		if (_htPropertyToIndex[propertyName] != null)
		{
			return ((Setter)Style.Setters[(int)_htPropertyToIndex[propertyName]]).Value;
		}
		if (isFixInHeritage)
		{
			return GetBasedOnSetterValue(Style, propertyName);
		}
		return null;
	}

	public static object GetBasedOnSetterValue(Style style, string propertyName)
	{
		if (style?.BasedOn != null)
		{
			Style basedOn = style.BasedOn;
			do
			{
				object setterValue = GetSetterValue(basedOn, propertyName);
				if (setterValue != null)
				{
					return setterValue;
				}
				basedOn = basedOn.BasedOn;
			}
			while (basedOn != null);
		}
		return null;
	}

	public static object GetSetterValue(Style style, string propertyName)
	{
		if (style != null)
		{
			Setter setter = (Setter)style.Setters.FirstOrDefault((SetterBase prop) => ((Setter)prop).Property.Name == propertyName);
			if (setter != null)
			{
				return setter.Value;
			}
		}
		return null;
	}

	public void SetSetterValue(string propertyName, object value)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		if (value == null)
		{
			if (_htPropertyToIndex.ContainsKey(propertyName))
			{
				Style.Setters.RemoveAt((int)_htPropertyToIndex[propertyName]);
				_htPropertyToIndex.Remove(propertyName);
			}
			return;
		}
		if (_htPropertyToIndex.ContainsKey(propertyName))
		{
			((Setter)Style.Setters[(int)_htPropertyToIndex[propertyName]]).Value = value;
			return;
		}
		FieldInfo dependencyProperties = GetDependencyProperties(typeof(TextElement), propertyName);
		if (dependencyProperties == null)
		{
			dependencyProperties = GetDependencyProperties(typeof(Inline), propertyName);
		}
		if (dependencyProperties == null)
		{
			dependencyProperties = GetDependencyProperties(typeof(Block), propertyName);
		}
		if (dependencyProperties == null)
		{
			dependencyProperties = GetDependencyProperties(typeof(TextFormat), propertyName);
		}
		if (dependencyProperties == null)
		{
			dependencyProperties = GetDependencyProperties(typeof(Paragraph), propertyName);
		}
		if (dependencyProperties == null)
		{
			dependencyProperties = GetDependencyProperties(typeof(Typography), propertyName);
		}
		if (dependencyProperties != null)
		{
			Style.Setters.Add(new Setter((DependencyProperty)dependencyProperties.GetValue(null), value));
			_htPropertyToIndex[propertyName] = Style.Setters.Count - 1;
		}
	}
}
