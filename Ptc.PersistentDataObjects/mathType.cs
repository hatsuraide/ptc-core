using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;
using Ptc.Serialization;
using Ptc.Xml;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class mathType : IMC14AnnotationProvider, ICalculationHideable
{
	private resultFormatType resultFormatField;

	private mathFormattingType formattingOverrideField;

	private bool optimizeField;

	private bool disablecalcField;

	private string errorField;

	private bool pushdownField;

	private int resultRefField;

	private bool resultRefFieldSpecified;

	private bool showLhsOfDefinitionField;

	private LhsOfDefinitionVisibility visibilityLhsOfDefinitionField;

	private bool symbolicEvalKeywordsVisibilityStateField;

	[XmlElement(Order = 1)]
	public resultFormatType resultFormat
	{
		get
		{
			return resultFormatField;
		}
		set
		{
			resultFormatField = value;
		}
	}

	[XmlElement(Order = 2)]
	public mathFormattingType formattingOverride
	{
		get
		{
			return formattingOverrideField;
		}
		set
		{
			formattingOverrideField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(false)]
	public bool optimize
	{
		get
		{
			return optimizeField;
		}
		set
		{
			optimizeField = value;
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

	[XmlAttribute]
	public string error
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

	[XmlAttribute("push-down")]
	[DefaultValue(false)]
	public bool pushdown
	{
		get
		{
			return pushdownField;
		}
		set
		{
			pushdownField = value;
		}
	}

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

	[XmlAttribute]
	[DefaultValue(true)]
	public bool showLhsOfDefinition
	{
		get
		{
			return showLhsOfDefinitionField;
		}
		set
		{
			showLhsOfDefinitionField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(LhsOfDefinitionVisibility.Visible)]
	public LhsOfDefinitionVisibility visibilityLhsOfDefinition
	{
		get
		{
			return visibilityLhsOfDefinitionField;
		}
		set
		{
			visibilityLhsOfDefinitionField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(true)]
	public bool symbolicEvalKeywordsVisibilityState
	{
		get
		{
			return symbolicEvalKeywordsVisibilityStateField;
		}
		set
		{
			symbolicEvalKeywordsVisibilityStateField = value;
		}
	}

	[XmlAnyElement(Order = 0)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public XmlNode[] InnerXml { get; set; }

	[Obsolete("Must not be used except by SpecTableModel!")]
	[XmlIgnore]
	[TypeConverter(typeof(XmlConverter))]
	public XmlNode[] InnerXmlForXamlSerialization { get; set; }

	[XmlIgnore]
	public IEnumerable<string> MC14ConversionLossAnnotations => MC14ConversionLossAnnotationsLocal;

	[XmlIgnore]
	public List<string> MC14ConversionLossAnnotationsLocal { get; set; }

	[XmlIgnore]
	public string[] EquationSExpression { get; set; }

	public bool IsCalculationDisabled => disablecalc;

	public mathType()
	{
		optimizeField = false;
		disablecalcField = false;
		pushdownField = false;
		showLhsOfDefinitionField = true;
		visibilityLhsOfDefinitionField = LhsOfDefinitionVisibility.Visible;
		symbolicEvalKeywordsVisibilityStateField = true;
	}

	public void SetXmlNodeOrSExpression(Action<XmlNode> setXmlNode, Action<string> setSExpression)
	{
		if (EquationSExpression != null && EquationSExpression.Length != 0)
		{
			setSExpression(EquationSExpression[0]);
		}
		else if (InnerXml != null && InnerXml.Length != 0)
		{
			XmlNode xmlNode = InnerXml[0];
			XmlDocument ownerDocument = xmlNode.OwnerDocument;
			if (ownerDocument != null)
			{
				XmlElement xmlElement = ownerDocument.CreateElement("math", XmlWorksheetData.McdxNameSpaceManager.LookupNamespace(string.Empty));
				xmlElement.AppendChild(xmlNode);
				setXmlNode(xmlElement);
			}
		}
	}
}
