using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.Xml;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/extended-properties")]
[XmlRoot("properties", Namespace = "http://schemas.mathsoft.com/extended-properties", IsNullable = false)]
public class propertiesType
{
	private string applicationField;

	private propertiesTypeAppVersion appVersionField;

	private propertiesTypeSerializationVersion serializationVersionField;

	private string engineVersionField;

	private string buildField;

	private schemaPropertiesType[] schemaPropertiesListField;

	private propertiesTypeNewData newDataField;

	private static readonly Type _typeOfThis = typeof(propertiesType);

	private static XmlSerializer _xmlSerializer;

	[XmlElement(Order = 0)]
	[DefaultValue("MathcadPrime")]
	public string application
	{
		get
		{
			return applicationField;
		}
		set
		{
			applicationField = value;
		}
	}

	[XmlElement(Order = 1)]
	public propertiesTypeAppVersion appVersion
	{
		get
		{
			return appVersionField;
		}
		set
		{
			appVersionField = value;
		}
	}

	[XmlElement(Order = 2)]
	public propertiesTypeSerializationVersion serializationVersion
	{
		get
		{
			return serializationVersionField;
		}
		set
		{
			serializationVersionField = value;
		}
	}

	[XmlElement(Order = 3)]
	public string engineVersion
	{
		get
		{
			return engineVersionField;
		}
		set
		{
			engineVersionField = value;
		}
	}

	[XmlElement(Order = 4)]
	public string build
	{
		get
		{
			return buildField;
		}
		set
		{
			buildField = value;
		}
	}

	[XmlArray(Order = 5)]
	[XmlArrayItem("schemaProperties", IsNullable = false)]
	public schemaPropertiesType[] schemaPropertiesList
	{
		get
		{
			return schemaPropertiesListField;
		}
		set
		{
			schemaPropertiesListField = value;
		}
	}

	[XmlElement(Order = 6)]
	public propertiesTypeNewData NewData
	{
		get
		{
			return newDataField;
		}
		set
		{
			newDataField = value;
		}
	}

	public static XmlSerializer XmlSerializer
	{
		get
		{
			if (_xmlSerializer == null)
			{
				using (new XmlSerializerCreationWrapper())
				{
					_xmlSerializer = new XmlSerializer(_typeOfThis);
				}
			}
			return _xmlSerializer;
		}
	}

	public propertiesType()
	{
		applicationField = "MathcadPrime";
	}
}
