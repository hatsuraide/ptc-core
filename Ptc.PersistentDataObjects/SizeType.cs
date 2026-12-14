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
public class SizeType
{
	private double widthField;

	private double heightField;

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
}
