using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class excelComponentType : mathBoardType, IMC14AnnotationProvider, IRegionCollectionType
{
	private excelComponentRegionType[] regionsField;

	private oleComponentSectionType inputSectionField;

	private oleComponentSectionType outputSectionField;

	private int resultRefField;

	private bool resultRefFieldSpecified;

	[XmlArray(Order = 0)]
	[XmlArrayItem("region", IsNullable = false)]
	public excelComponentRegionType[] regions
	{
		get
		{
			return regionsField;
		}
		set
		{
			regionsField = value;
		}
	}

	[XmlElement(Order = 1)]
	public oleComponentSectionType InputSection
	{
		get
		{
			return inputSectionField;
		}
		set
		{
			inputSectionField = value;
		}
	}

	[XmlElement(Order = 2)]
	public oleComponentSectionType OutputSection
	{
		get
		{
			return outputSectionField;
		}
		set
		{
			outputSectionField = value;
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

	[XmlIgnore]
	public override IEnumerable<IRegionType> Regions
	{
		get
		{
			return regions;
		}
		set
		{
			regions = value.Cast<excelComponentRegionType>().ToArray();
		}
	}

	[XmlIgnore]
	public double HeightAfterConversion { get; set; }

	[XmlIgnore]
	public IEnumerable<string> MC14ConversionLossAnnotations => MC14ConversionLossAnnotationsLocal;

	[XmlIgnore]
	public List<string> MC14ConversionLossAnnotationsLocal { get; set; }
}
