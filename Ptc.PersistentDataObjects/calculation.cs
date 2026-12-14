using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.Xml;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "2.0.50727.3038")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10")]
[XmlRoot(Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10", IsNullable = false)]
public class calculation
{
	private calculationBuiltInVariables builtInVariablesField;

	private calculationCalculationBehavior calculationBehaviorField;

	private calculationUnits unitsField;

	private bool cacheworksheetField;

	private static readonly Type _typeOfThis = typeof(calculation);

	public const string RootAttributeName = "calculation";

	private static XmlSerializer _xmlSerializer;

	[XmlElement(Order = 0)]
	public calculationBuiltInVariables builtInVariables
	{
		get
		{
			return builtInVariablesField;
		}
		set
		{
			builtInVariablesField = value;
		}
	}

	[XmlElement(Order = 1)]
	public calculationCalculationBehavior calculationBehavior
	{
		get
		{
			return calculationBehaviorField;
		}
		set
		{
			calculationBehaviorField = value;
		}
	}

	[XmlElement(Order = 2)]
	public calculationUnits units
	{
		get
		{
			return unitsField;
		}
		set
		{
			unitsField = value;
		}
	}

	[XmlAttribute("cache-worksheet")]
	[DefaultValue(false)]
	public bool cacheworksheet
	{
		get
		{
			return cacheworksheetField;
		}
		set
		{
			cacheworksheetField = value;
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
					_xmlSerializer = new XmlSerializer(_typeOfThis, new XmlRootAttribute("calculation")
					{
						Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10"
					});
				}
			}
			return _xmlSerializer;
		}
	}

	public calculation()
	{
		cacheworksheetField = false;
	}
}
