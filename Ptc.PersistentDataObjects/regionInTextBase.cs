using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[XmlInclude(typeof(textEmbeddedRegionType))]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public abstract class regionInTextBase : regionBase, IRegionInTextType, IRegionType, IS11NConsumer, IHasS11NProvider, IS11NProvider, IBaseS11NProvider, IHasPreSerialize
{
	private string textcaretpositionField;

	[XmlAttribute("text-caret-position", DataType = "nonNegativeInteger")]
	public string textcaretposition
	{
		get
		{
			return textcaretpositionField;
		}
		set
		{
			textcaretpositionField = value;
		}
	}
}
