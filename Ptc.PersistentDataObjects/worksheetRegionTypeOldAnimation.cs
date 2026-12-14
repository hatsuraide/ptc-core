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
public class worksheetRegionTypeOldAnimation
{
	private string hrefField;

	private bool isinshadowField;

	private float trackbarheightField;

	private float origwidthField;

	private float origheightField;

	[XmlAttribute(DataType = "anyURI")]
	public string href
	{
		get
		{
			return hrefField;
		}
		set
		{
			hrefField = value;
		}
	}

	[XmlAttribute("is-in-shadow")]
	public bool isinshadow
	{
		get
		{
			return isinshadowField;
		}
		set
		{
			isinshadowField = value;
		}
	}

	[XmlAttribute("trackbar-height")]
	public float trackbarheight
	{
		get
		{
			return trackbarheightField;
		}
		set
		{
			trackbarheightField = value;
		}
	}

	[XmlAttribute("orig-width")]
	public float origwidth
	{
		get
		{
			return origwidthField;
		}
		set
		{
			origwidthField = value;
		}
	}

	[XmlAttribute("orig-height")]
	public float origheight
	{
		get
		{
			return origheightField;
		}
		set
		{
			origheightField = value;
		}
	}
}
