using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class oleComponentSectionType
{
	private OleComponentSectionVisibility visibilityField;

	private double heightField;

	private bool heightFieldSpecified;

	[XmlAttribute]
	[DefaultValue(OleComponentSectionVisibility.Visible)]
	public OleComponentSectionVisibility Visibility
	{
		get
		{
			return visibilityField;
		}
		set
		{
			visibilityField = value;
		}
	}

	[XmlAttribute]
	public double Height
	{
		get
		{
			return heightField;
		}
		set
		{
			heightField = value;
		}
	}

	[XmlIgnore]
	public bool HeightSpecified
	{
		get
		{
			return heightFieldSpecified;
		}
		set
		{
			heightFieldSpecified = value;
		}
	}

	public oleComponentSectionType()
	{
		visibilityField = OleComponentSectionVisibility.Visible;
	}
}
