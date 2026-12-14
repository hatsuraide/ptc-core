using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;
using Ptc.Xml;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class axes3Type
{
	private xAxis xAxisField;

	private yAxis yAxisField;

	private zAxis zAxisField;

	private static readonly Type _typeOfThis = typeof(axes3Type);

	private const string _rootAttributeName = "axes";

	[XmlIgnore]
	public XmlNode xAxisRaw;

	[XmlIgnore]
	public XmlNode yAxisRaw;

	[XmlIgnore]
	public XmlNode zAxisRaw;

	private static XmlSerializer _xmlSerializer;

	[XmlElement(Order = 0)]
	public xAxis xAxis
	{
		get
		{
			return xAxisField;
		}
		set
		{
			xAxisField = value;
		}
	}

	[XmlElement(Order = 1)]
	public yAxis yAxis
	{
		get
		{
			return yAxisField;
		}
		set
		{
			yAxisField = value;
		}
	}

	[XmlElement(Order = 2)]
	public zAxis zAxis
	{
		get
		{
			return zAxisField;
		}
		set
		{
			zAxisField = value;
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
					_xmlSerializer = new XmlSerializer(_typeOfThis, new XmlRootAttribute("axes")
					{
						Namespace = "http://schemas.mathsoft.com/worksheet50"
					});
				}
			}
			return _xmlSerializer;
		}
	}
}
