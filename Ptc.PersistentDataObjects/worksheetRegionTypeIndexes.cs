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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class worksheetRegionTypeIndexes
{
	private string[] phraseField;

	[XmlElement("phrase", Order = 0)]
	public string[] phrase
	{
		get
		{
			return phraseField;
		}
		set
		{
			phraseField = value;
		}
	}
}
