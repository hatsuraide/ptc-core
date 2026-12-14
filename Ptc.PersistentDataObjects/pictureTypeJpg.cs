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
public class pictureTypeJpg : basePictureType
{
	private string qualityField;

	[XmlAttribute(DataType = "integer")]
	[DefaultValue("75")]
	public string quality
	{
		get
		{
			return qualityField;
		}
		set
		{
			qualityField = value;
		}
	}

	public pictureTypeJpg()
	{
		qualityField = "75";
	}
}
