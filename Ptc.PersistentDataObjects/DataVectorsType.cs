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
[XmlType(Namespace = "http://schemas.mathsoft.com/math50")]
public class DataVectorsType
{
	private string countField;

	private ValuesTypeEnum valuesTypeField;

	private string vectorLengthField;

	private VectorsTypeEnum vectorsTypeField;

	private string valueField;

	[XmlAttribute(DataType = "positiveInteger")]
	public string Count
	{
		get
		{
			return countField;
		}
		set
		{
			countField = value;
		}
	}

	[XmlAttribute]
	public ValuesTypeEnum ValuesType
	{
		get
		{
			return valuesTypeField;
		}
		set
		{
			valuesTypeField = value;
		}
	}

	[XmlAttribute(DataType = "positiveInteger")]
	public string VectorLength
	{
		get
		{
			return vectorLengthField;
		}
		set
		{
			vectorLengthField = value;
		}
	}

	[XmlAttribute]
	public VectorsTypeEnum VectorsType
	{
		get
		{
			return vectorsTypeField;
		}
		set
		{
			vectorsTypeField = value;
		}
	}

	[XmlText]
	public string Value
	{
		get
		{
			return valueField;
		}
		set
		{
			valueField = value;
		}
	}
}
