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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/extended-properties")]
public class propertiesTypeSerializationVersion
{
	private propertiesTypeSerializationVersionArchitecture architectureField;

	private bool architectureFieldSpecified;

	private string cultureField;

	private string uiCultureField;

	private string valueField;

	[XmlAttribute]
	public propertiesTypeSerializationVersionArchitecture architecture
	{
		get
		{
			return architectureField;
		}
		set
		{
			architectureField = value;
		}
	}

	[XmlIgnore]
	public bool architectureSpecified
	{
		get
		{
			return architectureFieldSpecified;
		}
		set
		{
			architectureFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string Culture
	{
		get
		{
			return cultureField;
		}
		set
		{
			cultureField = value;
		}
	}

	[XmlAttribute]
	public string UiCulture
	{
		get
		{
			return uiCultureField;
		}
		set
		{
			uiCultureField = value;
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
