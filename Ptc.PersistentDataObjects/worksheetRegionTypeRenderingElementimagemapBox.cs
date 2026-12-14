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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class worksheetRegionTypeRenderingElementimagemapBox
{
	private string expridrefField;

	private double topField;

	private double leftField;

	private double heightField;

	private bool heightFieldSpecified;

	private double widthField;

	private bool widthFieldSpecified;

	[XmlAttribute("expr-idref", DataType = "nonNegativeInteger")]
	public string expridref
	{
		get
		{
			return expridrefField;
		}
		set
		{
			expridrefField = value;
		}
	}

	[XmlAttribute]
	public double top
	{
		get
		{
			return topField;
		}
		set
		{
			topField = value;
		}
	}

	[XmlAttribute]
	public double left
	{
		get
		{
			return leftField;
		}
		set
		{
			leftField = value;
		}
	}

	[XmlAttribute]
	public double height
	{
		get
		{
			return heightField;
		}
		set
		{
			heightField = value;
		}
	}

	[XmlIgnore]
	public bool heightSpecified
	{
		get
		{
			return heightFieldSpecified;
		}
		set
		{
			heightFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public double width
	{
		get
		{
			return widthField;
		}
		set
		{
			widthField = value;
		}
	}

	[XmlIgnore]
	public bool widthSpecified
	{
		get
		{
			return widthFieldSpecified;
		}
		set
		{
			widthFieldSpecified = value;
		}
	}
}
