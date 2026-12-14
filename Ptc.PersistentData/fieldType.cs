using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class fieldType
{
	private object textField;

	private object itemField;

	private ItemChoiceType1 itemElementNameField;

	[XmlElement("text", typeof(textType), Order = 0)]
	public object text
	{
		get
		{
			return textField;
		}
		set
		{
			textField = value;
		}
	}

	[XmlElement("dateSaved", typeof(fieldTypeDateSaved), Order = 1)]
	[XmlElement("fileName", typeof(object), Order = 1)]
	[XmlElement("filePath", typeof(object), Order = 1)]
	[XmlElement("pageNumber", typeof(fieldTypePageNumber), Order = 1)]
	[XmlChoiceIdentifier("ItemElementName")]
	public object Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}

	[XmlElement(Order = 2)]
	[XmlIgnore]
	public ItemChoiceType1 ItemElementName
	{
		get
		{
			return itemElementNameField;
		}
		set
		{
			itemElementNameField = value;
		}
	}
}
