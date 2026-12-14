using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Ptc.Wpf;

namespace Ptc;

public class TextStyleData : DependencyObject
{
	private static readonly Type _typeOfThis = typeof(TextStyleData);

	public static DependencyProperty StyleProperty = DependencyProperty.Register("Style", typeof(Style), _typeOfThis);

	public static DependencyProperty StyleNameProperty = DependencyProperty.Register("StyleName", typeof(string), _typeOfThis);

	private Style _oldStyle;

	public Style OldStyle => _oldStyle;

	public string StyleName
	{
		get
		{
			return GetStyleName((DependencyObject)(object)this);
		}
		set
		{
			SetStyleName((DependencyObject)(object)this, value);
		}
	}

	public string StyleKey { get; private set; }

	public string BaseOnKey { get; set; }

	public Style Style
	{
		get
		{
			return GetStyle((DependencyObject)(object)this);
		}
		set
		{
			SetStyle((DependencyObject)(object)this, value);
		}
	}

	public static event Delegate1<TextStyleData> StyleChanged;

	public void UpdateStyle(string name, Style style, string basedOnKey, Style basedOnOldStyle)
	{
		_oldStyle = TextStyleBase.CloneStyle(Style);
		_oldStyle.BasedOn = basedOnOldStyle;
		Style = style;
		StyleName = name;
		BaseOnKey = basedOnKey;
		StyleChanged?.Invoke(this);
	}

	public override string ToString()
	{
		return StyleName;
	}

	internal static Style GetStyle(DependencyObject element)
	{
		return element.GetValue(StyleProperty) as Style;
	}

	internal static void SetStyle(DependencyObject element, Style value)
	{
		element.SetValue(StyleProperty, (object)value);
	}

	internal static string GetStyleName(DependencyObject element)
	{
		return element.GetValue(StyleNameProperty) as string;
	}

	internal static void SetStyleName(DependencyObject element, string value)
	{
		element.SetValue(StyleNameProperty, (object)value);
	}

	public TextStyleData(string name, string key, Style style, string baseOnKey = null)
	{
		StyleKey = key;
		StyleName = name ?? key;
		Style = style;
		BaseOnKey = baseOnKey;
		StyleChanged += BasedOnStyleChanged;
	}

	private void BasedOnStyleChanged(TextStyleData basedOn)
	{
		if (!(BaseOnKey == basedOn.StyleKey))
		{
			return;
		}
		Style style = new Style(Style.TargetType, basedOn.Style);
		foreach (Setter item in Style.Setters.OfType<Setter>())
		{
			style.Setters.Add(new Setter(item.Property, item.Value));
		}
		Style = style;
	}

	public TextStyleData()
	{
		StyleKey = string.Empty;
		StyleName = string.Empty;
		BaseOnKey = string.Empty;
	}

	public Dictionary<string, TextStylePropertyInfoExt> GetSettersInternal(Style textStyle, Dictionary<string, TextStylePropertyInfoExt> setterCollection, bool isInherited = false)
	{
		if (textStyle.BasedOn != null)
		{
			GetSettersInternal(textStyle.BasedOn, setterCollection, isInherited: true);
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
}
