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
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class mathFormattingType
{
	private string fontFamilyField;

	private double fontSizeField;

	private bool fontSizeFieldSpecified;

	private bool boldField;

	private bool boldFieldSpecified;

	private bool italicField;

	private bool italicFieldSpecified;

	private bool underlineField;

	private bool underlineFieldSpecified;

	private string foregroundColorField;

	private string backgroundColorField;

	[XmlAttribute]
	public string FontFamily
	{
		get
		{
			return fontFamilyField;
		}
		set
		{
			fontFamilyField = value;
		}
	}

	[XmlAttribute]
	public double FontSize
	{
		get
		{
			return fontSizeField;
		}
		set
		{
			fontSizeField = value;
		}
	}

	[XmlIgnore]
	public bool FontSizeSpecified
	{
		get
		{
			return fontSizeFieldSpecified;
		}
		set
		{
			fontSizeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool Bold
	{
		get
		{
			return boldField;
		}
		set
		{
			boldField = value;
		}
	}

	[XmlIgnore]
	public bool BoldSpecified
	{
		get
		{
			return boldFieldSpecified;
		}
		set
		{
			boldFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool Italic
	{
		get
		{
			return italicField;
		}
		set
		{
			italicField = value;
		}
	}

	[XmlIgnore]
	public bool ItalicSpecified
	{
		get
		{
			return italicFieldSpecified;
		}
		set
		{
			italicFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public bool Underline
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

	[XmlIgnore]
	public bool UnderlineSpecified
	{
		get
		{
			return underlineFieldSpecified;
		}
		set
		{
			underlineFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string ForegroundColor
	{
		get
		{
			return foregroundColorField;
		}
		set
		{
			foregroundColorField = value;
		}
	}

	[XmlAttribute]
	public string BackgroundColor
	{
		get
		{
			return backgroundColorField;
		}
		set
		{
			backgroundColorField = value;
		}
	}
}
