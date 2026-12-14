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
public class matrixFormatType
{
	private matrixFormatTypeNestedMatrixFormat[] nestedMatrixFormatsField;

	private bool expandnestedarraysField;

	private string sizeField;

	private string offsetField;

	private bool showindicesField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("nestedMatrixFormat", IsNullable = false)]
	public matrixFormatTypeNestedMatrixFormat[] nestedMatrixFormats
	{
		get
		{
			return nestedMatrixFormatsField;
		}
		set
		{
			nestedMatrixFormatsField = value;
		}
	}

	[XmlAttribute("expand-nested-arrays")]
	[DefaultValue(false)]
	public bool expandnestedarrays
	{
		get
		{
			return expandnestedarraysField;
		}
		set
		{
			expandnestedarraysField = value;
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

	[XmlAttribute("show-indices")]
	[DefaultValue(false)]
	public bool showindices
	{
		get
		{
			return showindicesField;
		}
		set
		{
			showindicesField = value;
		}
	}

	public matrixFormatType()
	{
		expandnestedarraysField = false;
		showindicesField = false;
	}
}
