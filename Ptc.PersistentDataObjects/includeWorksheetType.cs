using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.6.1055.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class includeWorksheetType : IMC14AnnotationProvider, ICalculationHideable
{
	private includeWorksheetErrorWarningData[] errorField;

	private includeWorksheetErrorWarningData[] warningField;

	private string hrefField;

	private string lastsaveddateField;

	private bool usedcacheField;

	private bool disablecalcField;

	private string itemidrefField;

	[XmlElement("error", Order = 0)]
	public includeWorksheetErrorWarningData[] error
	{
		get
		{
			return errorField;
		}
		set
		{
			errorField = value;
		}
	}

	[XmlElement("warning", Order = 1)]
	public includeWorksheetErrorWarningData[] warning
	{
		get
		{
			return warningField;
		}
		set
		{
			warningField = value;
		}
	}

	[XmlAttribute]
	public string href
	{
		get
		{
			return hrefField;
		}
		set
		{
			hrefField = value;
		}
	}

	[XmlAttribute("last-saved-date")]
	public string lastsaveddate
	{
		get
		{
			return lastsaveddateField;
		}
		set
		{
			lastsaveddateField = value;
		}
	}

	[XmlAttribute("used-cache")]
	[DefaultValue(true)]
	public bool usedcache
	{
		get
		{
			return usedcacheField;
		}
		set
		{
			usedcacheField = value;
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

	[XmlAttribute("item-idref")]
	public string itemidref
	{
		get
		{
			return itemidrefField;
		}
		set
		{
			itemidrefField = value;
		}
	}

	[XmlIgnore]
	public IEnumerable<string> MC14ConversionLossAnnotations => MC14ConversionLossAnnotationsLocal;

	[XmlIgnore]
	public List<string> MC14ConversionLossAnnotationsLocal { get; set; }

	public bool IsCalculationDisabled => disablecalc;

	public includeWorksheetType()
	{
		usedcacheField = true;
		disablecalcField = false;
	}
}
