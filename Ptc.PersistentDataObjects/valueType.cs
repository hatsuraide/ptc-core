using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class valueType
{
	private int resultRefField;

	private bool resultRefFieldSpecified;

	[XmlAttribute]
	public int resultRef
	{
		get
		{
			return resultRefField;
		}
		set
		{
			resultRefField = value;
		}
	}

	[XmlIgnore]
	public bool resultRefSpecified
	{
		get
		{
			return resultRefFieldSpecified;
		}
		set
		{
			resultRefFieldSpecified = value;
		}
	}

	[XmlAnyElement]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public XmlNode[] InnerXml { get; set; }

	[XmlIgnore]
	[DefaultValue(null)]
	public string[] EquationSExpression { get; set; }
}
