using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.PersistentData;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class solveBlockRegionType : regionInWhiteboardBase
{
	private object itemField;

	private string[] mc14conversionlossannotationsField;

	private solveBlockRegionTypeSolveblockcategory solveblockcategoryField;

	private bool solveblockcategoryFieldSpecified;

	public static readonly Type[] SupportedTypes = new Type[7]
	{
		typeof(oleObjectRegionType),
		typeof(mathType),
		typeof(pictureType),
		typeof(plotType),
		typeof(includeWorksheetType),
		typeof(worksheetRegionTypeSpectable),
		typeof(textType)
	};

	[XmlElement("oleObject", typeof(oleObjectRegionType), Order = 0)]
	[XmlElement("math", typeof(mathType), Order = 0)]
	[XmlElement("picture", typeof(pictureType), Order = 0)]
	[XmlElement("plot", typeof(plotType), Order = 0)]
	[XmlElement("reference", typeof(includeWorksheetType), Order = 0)]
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

	[XmlArray("mc14-conversion-loss-annotations", Order = 1)]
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

	[XmlAttribute("solve-block-category")]
	public solveBlockRegionTypeSolveblockcategory solveblockcategory
	{
		get
		{
			return solveblockcategoryField;
		}
		set
		{
			solveblockcategoryField = value;
		}
	}

	[XmlIgnore]
	public bool solveblockcategorySpecified
	{
		get
		{
			return solveblockcategoryFieldSpecified;
		}
		set
		{
			solveblockcategoryFieldSpecified = value;
		}
	}

	public solveBlockRegionType()
	{
	}

	public solveBlockRegionType(worksheetRegionType regionType)
	{
		Item = regionType.Item;
		if (Item is IRegionCollectionType { Regions: not null } regionCollectionType)
		{
			foreach (IRegionType region in regionCollectionType.Regions)
			{
				region.S11NProvider = this;
			}
		}
		convertedfrom = regionType.convertedfrom;
		convertedfromSpecified = regionType.convertedfromSpecified;
		mc14conversionlossannotations = regionType.mc14conversionlossannotations;
		height = regionType.height;
		heightSpecified = regionType.heightSpecified;
		width = regionType.width;
		widthSpecified = regionType.widthSpecified;
		actualHeight = regionType.actualHeight;
		actualHeightSpecified = regionType.actualHeightSpecified;
		actualWidth = regionType.actualWidth;
		actualWidthSpecified = regionType.actualWidthSpecified;
		if (regionType.Tag.IsNotEmpty())
		{
			Tag = regionType.Tag;
		}
		ShowBorder = regionType.ShowBorder;
	}
}
