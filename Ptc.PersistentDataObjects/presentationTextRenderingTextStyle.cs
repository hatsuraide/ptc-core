using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/presentation10")]
public class presentationTextRenderingTextStyle
{
	private string fontfamilyField;

	private float fontsizeField;

	private presentationMathRenderingMathStyleFontweight fontweightField;

	private presentationMathRenderingMathStyleFontstyle fontstyleField;

	private string colorField;

	private presentationMathRenderingMathStyleFontstretch fontstretchField;

	private presentationMathRenderingMathStyleVariants variantsField;

	private string underlineField;

	private string overlineField;

	private string strikethroughField;

	private string baselineField;

	private string nameField;

	private string styleKeyField;

	private string basedOnKeyField;

	private string backgroundField;

	private string foregroundField;

	private string marginField;

	private string markerStyleField;

	private string textIndentField;

	private string textAlignmentField;

	[XmlAttribute("font-family")]
	public string fontfamily
	{
		get
		{
			return fontfamilyField;
		}
		set
		{
			fontfamilyField = value;
		}
	}

	[XmlAttribute("font-size")]
	public float fontsize
	{
		get
		{
			return fontsizeField;
		}
		set
		{
			fontsizeField = value;
		}
	}

	[XmlAttribute("font-weight")]
	public presentationMathRenderingMathStyleFontweight fontweight
	{
		get
		{
			return fontweightField;
		}
		set
		{
			fontweightField = value;
		}
	}

	[XmlAttribute("font-style")]
	public presentationMathRenderingMathStyleFontstyle fontstyle
	{
		get
		{
			return fontstyleField;
		}
		set
		{
			fontstyleField = value;
		}
	}

	[XmlAttribute]
	public string color
	{
		get
		{
			return colorField;
		}
		set
		{
			colorField = value;
		}
	}

	[XmlAttribute("font-stretch")]
	[DefaultValue(presentationMathRenderingMathStyleFontstretch.Normal)]
	public presentationMathRenderingMathStyleFontstretch fontstretch
	{
		get
		{
			return fontstretchField;
		}
		set
		{
			fontstretchField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(presentationMathRenderingMathStyleVariants.Normal)]
	public presentationMathRenderingMathStyleVariants variants
	{
		get
		{
			return variantsField;
		}
		set
		{
			variantsField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue("false")]
	public string underline
	{
		get
		{
			return underlineField;
		}
		set
		{
			underlineField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue("false")]
	public string overline
	{
		get
		{
			return overlineField;
		}
		set
		{
			overlineField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue("false")]
	public string strikethrough
	{
		get
		{
			return strikethroughField;
		}
		set
		{
			strikethroughField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue("false")]
	public string baseline
	{
		get
		{
			return baselineField;
		}
		set
		{
			baselineField = value;
		}
	}

	[XmlAttribute]
	public string name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlAttribute("style-key")]
	public string styleKey
	{
		get
		{
			return styleKeyField;
		}
		set
		{
			styleKeyField = value;
		}
	}

	[XmlAttribute("based-on-key")]
	public string basedOnKey
	{
		get
		{
			return basedOnKeyField;
		}
		set
		{
			basedOnKeyField = value;
		}
	}

	[XmlAttribute]
	public string background
	{
		get
		{
			return backgroundField;
		}
		set
		{
			backgroundField = value;
		}
	}

	[XmlAttribute]
	public string foreground
	{
		get
		{
			return foregroundField;
		}
		set
		{
			foregroundField = value;
		}
	}

	[XmlAttribute("margin")]
	[DefaultValue("0,0,0,0")]
	public string margin
	{
		get
		{
			return marginField;
		}
		set
		{
			marginField = value;
		}
	}

	[XmlAttribute("marker-style")]
	public string markerStyle
	{
		get
		{
			return markerStyleField;
		}
		set
		{
			markerStyleField = value;
		}
	}

	[XmlAttribute("text-indent")]
	public string textIndent
	{
		get
		{
			return textIndentField;
		}
		set
		{
			textIndentField = value;
		}
	}

	[XmlAttribute("text-align")]
	public string textAlignment
	{
		get
		{
			return textAlignmentField;
		}
		set
		{
			textAlignmentField = value;
		}
	}

	public presentationTextRenderingTextStyle()
	{
		fontfamilyField = "Tahoma";
		fontsizeField = 11f;
		fontweightField = presentationMathRenderingMathStyleFontweight.Normal;
		fontstyleField = presentationMathRenderingMathStyleFontstyle.Normal;
		colorField = "#FF000000";
		fontstretchField = presentationMathRenderingMathStyleFontstretch.Normal;
		variantsField = presentationMathRenderingMathStyleVariants.Normal;
		underlineField = "false";
		overlineField = "false";
		strikethroughField = "false";
		baselineField = "false";
		backgroundField = "Transparent";
		foregroundField = "Black";
		markerStyleField = "None";
		textIndentField = "0";
		textAlignmentField = "Left";
	}
}
