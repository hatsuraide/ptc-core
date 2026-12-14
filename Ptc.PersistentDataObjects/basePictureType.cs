using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class basePictureType : IS11NConsumer, IHasS11NProvider
{
	private string itemidrefField;

	private double displaywidthField;

	private bool displaywidthFieldSpecified;

	private double displayheightField;

	private bool displayheightFieldSpecified;

	[XmlAttribute("display-width")]
	public double displaywidth
	{
		get
		{
			return displaywidthField;
		}
		set
		{
			displaywidthField = value;
		}
	}

	[XmlIgnore]
	public bool displaywidthSpecified
	{
		get
		{
			return displaywidthFieldSpecified;
		}
		set
		{
			displaywidthFieldSpecified = value;
		}
	}

	[XmlAttribute("display-height")]
	public double displayheight
	{
		get
		{
			return displayheightField;
		}
		set
		{
			displayheightField = value;
		}
	}

	[XmlIgnore]
	public bool displayheightSpecified
	{
		get
		{
			return displayheightFieldSpecified;
		}
		set
		{
			displayheightFieldSpecified = value;
		}
	}

	[XmlAttribute("item-idref")]
	public string itemidref
	{
		get
		{
			if (string.IsNullOrEmpty(itemidrefField))
			{
				itemidrefField = S11NProvider.PackImageExt(default);
			}
			return itemidrefField;
		}
		set
		{
			itemidrefField = value;
		}
	}

	[XmlIgnore]
	public IS11NProvider S11NProvider { get; set; }
}
