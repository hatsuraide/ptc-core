using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;
using Ptc.PersistentData;
using Ptc.Serialization;
using Ptc.Xml;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class worksheetRegionType : regionInWhiteboardBase, IRegionInWhiteboardType, IRegionType, IS11NConsumer, IHasS11NProvider, IS11NProvider, IBaseS11NProvider, IHasPreSerialize
{
	private object itemField;

	private userValueType[] metadataField;

	private worksheetRegionTypeIndexes indexesField;

	private worksheetRegionTypeRendering renderingField;

	private string[] mc14conversionlossannotationsField;

	private static readonly Type _typeOfThis = typeof(worksheetRegionType);

	private static XmlSerializer _xmlSerializerWithOverrides;

	private static XmlSerializer _xmlSerializerDefault;

	public const string RootAttributeName = "region";

	[XmlElement("Area", typeof(AreaType), Order = 0)]
	[XmlElement("ProtectedItem", typeof(ProtectedItemType), Order = 0)]
	[XmlElement("oleObject", typeof(oleObjectRegionType), Order = 0)]
	[XmlElement("chartComponent", typeof(chartComponentType), Order = 0)]
	[XmlElement("excelComponent", typeof(excelComponentType), Order = 0)]
	[XmlElement("math", typeof(mathType), Order = 0)]
	[XmlElement("oldAnimation", typeof(worksheetRegionTypeOldAnimation), Order = 0)]
	[XmlElement("pageBreak", typeof(worksheetRegionTypePageBreak), Order = 0)]
	[XmlElement("picture", typeof(pictureType), Order = 0)]
	[XmlElement("plot", typeof(plotType), Order = 0)]
	[XmlElement("reference", typeof(includeWorksheetType), Order = 0)]
	[XmlElement("solveblock", typeof(solveBlockType), Order = 0)]
	[XmlElement("spec-table", typeof(worksheetRegionTypeSpectable), Order = 0)]
	[XmlElement("text", typeof(textType), Order = 0)]
	public override object Item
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

	[XmlArray(Order = 1)]
	[XmlArrayItem("customValue", IsNullable = false)]
	public userValueType[] metadata
	{
		get
		{
			return metadataField;
		}
		set
		{
			metadataField = value;
		}
	}

	[XmlElement(Order = 2)]
	public worksheetRegionTypeIndexes indexes
	{
		get
		{
			return indexesField;
		}
		set
		{
			indexesField = value;
		}
	}

	[XmlElement(Order = 3)]
	public worksheetRegionTypeRendering rendering
	{
		get
		{
			return renderingField;
		}
		set
		{
			renderingField = value;
		}
	}

	[XmlArray("mc14-conversion-loss-annotations", Order = 4)]
	[XmlArrayItem("annotation", IsNullable = false)]
	public override string[] mc14conversionlossannotations
	{
		get
		{
			return mc14conversionlossannotationsField;
		}
		set
		{
			mc14conversionlossannotationsField = value;
		}
	}

	public XmlSerializer XmlSerializer => GetXmlSerializer(UseOverrides);

	[XmlIgnore]
	public InputControlMemberType InputControlMemberType { get; set; }

	public static XmlSerializer CreateDefaultSerializer(Type typeOfRoot, string rootNodeName)
	{
		using (new XmlSerializerCreationWrapper())
		{
			return new XmlSerializer(typeOfRoot, new XmlRootAttribute(rootNodeName)
			{
				Namespace = "http://schemas.mathsoft.com/worksheet50"
			});
		}
	}

	public static XmlSerializer GetXmlSerializer(bool useOverrides)
	{
		if (useOverrides)
		{
			return _xmlSerializerWithOverrides ?? (_xmlSerializerWithOverrides = CreateSerializerWithOverrides(_typeOfThis, "region"));
		}
		return _xmlSerializerDefault ?? (_xmlSerializerDefault = CreateDefaultSerializer(_typeOfThis, "region"));
	}

	public static XmlSerializer CreateSerializerWithOverrides(Type typeOfRoot, string rootNodeName)
	{
		XmlAttributeOverrides overrides = new XmlAttributeOverrides();
		Type[] typesOf = new Type[4]
		{
			typeof(pictureType),
			typeof(xyPlotType),
			typeof(polarPlotType),
			typeof(plotBaseType)
		};
		regionBase.GetOverrides(overrides, typesOf);
		plotType.GetOverrides(overrides);
		using (new XmlSerializerCreationWrapper())
		{
			return new XmlSerializer(typeOfRoot, overrides, new Type[0], new XmlRootAttribute(rootNodeName)
			{
				Namespace = "http://schemas.mathsoft.com/worksheet50"
			}, "http://schemas.mathsoft.com/worksheet50");
		}
	}

	private bool Serialize(XmlNode regionXmlNode)
	{
		using (XmlNodeWriter xmlWriter = new XmlNodeWriter(regionXmlNode))
		{
			try
			{
				XmlSerializer.Serialize(xmlWriter, this);
			}
			catch (Exception ex)
			{
				DebugTools.DevAssert(false, $"region node serialization failed: {ex.Message}");
			}
		}
		return true;
	}

	public XmlElement Serialize()
	{
		PreSerialize();
		XmlElement xmlElement = XmlContentDocument.CreateElement("dummy", "http://schemas.mathsoft.com/worksheet50");
		if (Serialize(xmlElement) && xmlElement.ChildNodes.Count == 1)
		{
			return xmlElement.ChildNodes[0] as XmlElement;
		}
		return null;
	}

	public static worksheetRegionType Deserialize(XmlElement xmlRoot, bool useOverrides)
	{
		object obj;
		using (XmlNodeReader xmlReader = new XmlNodeReader(xmlRoot))
		{
			obj = GetXmlSerializer(useOverrides).Deserialize(xmlReader);
		}
		return obj as worksheetRegionType;
	}
}
