using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class plotType : IMC14AnnotationProvider, ICalculationHideable
{
	private object itemField;

	private bool disablecalcField;

	private BackgroundType backgroundtypeField;

	private bool originpositioningField;

	private bool showaxisexpressionsField;

	private double widthField;

	private bool widthFieldSpecified;

	private double heightField;

	private bool heightFieldSpecified;

	private textType titleField;

	[XmlElement("contourPlot", typeof(contourPlotType), Order = 0)]
	[XmlElement("plot3D", typeof(Plot3DType), Order = 0)]
	[XmlElement("polarPlot", typeof(polarPlotType), Order = 0)]
	[XmlElement("xyPlot", typeof(xyPlotType), Order = 0)]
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

	[XmlElement("title", typeof(textType), Order = 1)]
	public textType title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	[XmlAttribute("disable-calc")]
	[DefaultValue(false)]
	public bool disablecalc
	{
		get
		{
			return disablecalcField;
		}
		set
		{
			disablecalcField = value;
		}
	}

	[XmlAttribute("background-type")]
	[DefaultValue(BackgroundType.paper)]
	public BackgroundType backgroundtype
	{
		get
		{
			return backgroundtypeField;
		}
		set
		{
			backgroundtypeField = value;
		}
	}

	[XmlAttribute("origin-positioning")]
	[DefaultValue(false)]
	public bool originpositioning
	{
		get
		{
			return originpositioningField;
		}
		set
		{
			originpositioningField = value;
		}
	}

	[XmlAttribute("show-axis-expressions")]
	[DefaultValue(true)]
	public bool showaxisexpressions
	{
		get
		{
			return showaxisexpressionsField;
		}
		set
		{
			showaxisexpressionsField = value;
		}
	}

	[XmlAttribute]
	public double width
	{
		get
		{
			return widthField;
		}
		set
		{
			widthField = value;
		}
	}

	[XmlIgnore]
	public bool widthSpecified
	{
		get
		{
			return widthFieldSpecified;
		}
		set
		{
			widthFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public double height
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
	public bool heightSpecified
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

	[XmlIgnore]
	public IEnumerable<string> MC14ConversionLossAnnotations
	{
		get
		{
			List<string> list = ((MC14ConversionLossAnnotationsLocal == null) ? new List<string>() : new List<string>(MC14ConversionLossAnnotationsLocal));
			if (Item is IMC14AnnotationProvider { MC14ConversionLossAnnotations: { } mC14ConversionLossAnnotations })
			{
				list.AddRange(mC14ConversionLossAnnotations);
			}
			if (list.Count <= 0)
			{
				return null;
			}
			return list;
		}
	}

	[XmlIgnore]
	public List<string> MC14ConversionLossAnnotationsLocal { get; set; }

	public bool IsCalculationDisabled => disablecalc;

	public plotType()
	{
		disablecalcField = false;
		backgroundtypeField = BackgroundType.paper;
		originpositioningField = false;
		showaxisexpressionsField = true;
	}

	public static void GetOverrides(XmlAttributeOverrides overrides)
	{
		int order = 100;
		OverridePropertySerializationToRawXmlNode(overrides, typeof(axes3Type), "xAxis", "xAxisRaw", "xAxis", order++);
		OverridePropertySerializationToRawXmlNode(overrides, typeof(axes3Type), "yAxis", "yAxisRaw", "yAxis", order++);
		OverridePropertySerializationToRawXmlNode(overrides, typeof(axes3Type), "zAxis", "zAxisRaw", "zAxis", order++);
		OverridePropertySerializationToRawXmlNode(overrides, typeof(contourPlotType), "plotEquation", "plotEquationRaw", "plotEquation", order);
	}

	private static void OverridePropertySerializationToRawXmlNode(XmlAttributeOverrides overiddes, Type propertyOwnerType, string oldPropertyName, string newPropertyName, string elementName, int order)
	{
		OverridePropertySerializationToRawXmlNode(overiddes, propertyOwnerType, oldPropertyName, newPropertyName, elementName, "http://schemas.mathsoft.com/worksheet50", order);
	}

	private static void OverridePropertySerializationToRawXmlNode(XmlAttributeOverrides overiddes, Type propertyOwnerType, string oldPropertyName, string newPropertyName, string elementName, string namespaceUri, int order)
	{
		XmlAttributes attributes = new XmlAttributes
		{
			XmlIgnore = true
		};
		overiddes.Add(propertyOwnerType, oldPropertyName, attributes);
		XmlAttributes xmlAttributes = new XmlAttributes
		{
			XmlIgnore = false
		};
		XmlAnyElementAttribute attribute = new XmlAnyElementAttribute(elementName, namespaceUri)
		{
			Order = order
		};
		xmlAttributes.XmlAnyElements.Add(attribute);
		overiddes.Add(propertyOwnerType, newPropertyName, xmlAttributes);
	}
}
