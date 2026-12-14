using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class fieldTypePageNumber
{
	private pageNumberTemplate templateField;

	private bool templateFieldSpecified;

	private static Dictionary<string, string> _enumSerializationValues;

	[XmlAttribute]
	public pageNumberTemplate template
	{
		get
		{
			return templateField;
		}
		set
		{
			templateField = value;
		}
	}

	[XmlIgnore]
	public bool templateSpecified
	{
		get
		{
			return templateFieldSpecified;
		}
		set
		{
			templateFieldSpecified = value;
		}
	}

	public static Dictionary<string, string> EnumSerializationValues
	{
		get
		{
			if (_enumSerializationValues == null)
			{
				_enumSerializationValues = GetEnumSerializationValues(typeof(pageNumberTemplate));
			}
			return _enumSerializationValues;
		}
	}

	private static Dictionary<string, string> GetEnumSerializationValues(Type enumType)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		FieldInfo[] fields = enumType.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(XmlEnumAttribute), inherit: false);
			string text = null;
			if (customAttributes.Length != 0)
			{
				text = ((XmlEnumAttribute)customAttributes[0]).Name;
			}
			if (text != null)
			{
				dictionary.Add(fieldInfo.Name, text);
			}
			else
			{
				dictionary.Add(fieldInfo.Name, fieldInfo.Name);
			}
		}
		return dictionary;
	}
}
