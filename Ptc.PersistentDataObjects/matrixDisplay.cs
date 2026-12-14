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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/math50")]
public class matrixDisplay
{
	private string offsetField;

	private string sizeField;

	[XmlAttribute]
	public string offset
	{
		get
		{
			return offsetField;
		}
		set
		{
			offsetField = value;
		}
	}

	[XmlAttribute]
	public string size
	{
		get
		{
			return sizeField;
		}
		set
		{
			sizeField = value;
		}
	}
}
