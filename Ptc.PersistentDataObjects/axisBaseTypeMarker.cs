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
[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class axisBaseTypeMarker : valueType
{
	private bool displayField;

	private string colorField;

	private traceLineStyle linestyleField;

	private double lineweightField;

	private double valueField;

	private bool valueFieldSpecified;

	private static readonly Type _typeOfThis = typeof(axisBaseTypeMarker);

	private const string _rootAttributeName = "marker";

	private static XmlSerializer _xmlSerializer;

	[XmlAttribute]
	[DefaultValue(false)]
	public bool display
	{
		get
		{
			return displayField;
		}
		set
		{
			displayField = value;
		}
	}

	[XmlAttribute]
	public string color
	{
		get
		{
			return colorField;
		}
		set
		{
			colorField = value;
		}
	}

	[XmlAttribute("line-style")]
	[DefaultValue(traceLineStyle.Solid)]
	public traceLineStyle linestyle
	{
		get
		{
			return linestyleField;
		}
		set
		{
			linestyleField = value;
		}
	}

	[XmlAttribute("line-weight")]
	[DefaultValue(1.0)]
	public double lineweight
	{
		get
		{
			return lineweightField;
		}
		set
		{
			lineweightField = value;
		}
	}

	[XmlAttribute]
	public double value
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

	[XmlIgnore]
	public bool valueSpecified
	{
		get
		{
			return valueFieldSpecified;
		}
		set
		{
			valueFieldSpecified = value;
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
					_xmlSerializer = new XmlSerializer(_typeOfThis, new XmlRootAttribute("marker")
					{
						Namespace = "http://schemas.mathsoft.com/worksheet50"
					});
				}
			}
			return _xmlSerializer;
		}
	}

	public axisBaseTypeMarker()
	{
		displayField = false;
		linestyleField = traceLineStyle.Solid;
		lineweightField = 1.0;
	}
}
