using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class IntegerSizeType
{
	private int widthField;

	private int heightField;

	[XmlAttribute]
	public int width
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
	public int height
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
