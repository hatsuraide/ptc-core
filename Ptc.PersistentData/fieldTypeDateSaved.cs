using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class fieldTypeDateSaved
{
	private dateSavedTemplate templateField;

	private bool templateFieldSpecified;

	[XmlAttribute]
	public dateSavedTemplate template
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
}
