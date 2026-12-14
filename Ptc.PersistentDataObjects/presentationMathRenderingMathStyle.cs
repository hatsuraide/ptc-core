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
public class presentationMathRenderingMathStyle
{
	private string nameField;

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

	[XmlAttribute("font-family")]
	[DefaultValue("Tahoma")]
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
	[DefaultValue(typeof(float), "11")]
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
	[DefaultValue(presentationMathRenderingMathStyleFontweight.Normal)]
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
	[DefaultValue(presentationMathRenderingMathStyleFontstyle.Normal)]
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
	[DefaultValue("#FF000000")]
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

	public presentationMathRenderingMathStyle()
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
	}
}
