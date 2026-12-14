using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Packaging;
using System.Reflection;
using System.Windows.Documents;
using System.Xml;
using System.Xml.Serialization;
using Ptc.PersistentData;
using Ptc.Serialization;
using Ptc.Wpf;

namespace Ptc.PersistentDataObjects;

[Serializable]
[XmlInclude(typeof(regionInTextBase))]
[XmlInclude(typeof(textEmbeddedRegionType))]
[XmlInclude(typeof(regionInWhiteboardBase))]
[XmlInclude(typeof(cachedWorksheetRegionType))]
[XmlInclude(typeof(headerFooterRegionType))]
[XmlInclude(typeof(chartComponentRegionType))]
[XmlInclude(typeof(excelComponentRegionType))]
[XmlInclude(typeof(solveBlockRegionType))]
[XmlInclude(typeof(worksheetRegionType))]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public abstract class regionBase : IRegionType, IS11NConsumer, IHasS11NProvider, IS11NProvider, IBaseS11NProvider, IHasPreSerialize
{
	private string regionidField;

	private bool mc14conversionlossField;

	private applicationVersionType convertedfromField;

	private bool convertedfromFieldSpecified;

	private double heightField;

	private bool heightFieldSpecified;

	private double widthField;

	private bool widthFieldSpecified;

	private double actualWidthField;

	private bool actualWidthFieldSpecified;

	private double actualHeightField;

	private bool actualHeightFieldSpecified;

	private double alignxField;

	private bool alignxFieldSpecified;

	private double alignyField;

	private bool alignyFieldSpecified;

	private string tagField;

	private bool showBorderField;

	public const float PageUnitsConvertionFactor = 1.3333334f;

	[XmlAttribute("region-id", DataType = "nonNegativeInteger")]
	public string regionid
	{
		get
		{
			return regionidField;
		}
		set
		{
			regionidField = value;
		}
	}

	[XmlAttribute("tag")]
	public string Tag
	{
		get
		{
			return tagField;
		}
		set
		{
			tagField = value;
		}
	}

	[XmlAttribute("mc14-conversion-loss")]
	[DefaultValue(false)]
	public bool mc14conversionloss
	{
		get
		{
			return mc14conversionlossField;
		}
		set
		{
			mc14conversionlossField = value;
		}
	}

	[XmlAttribute("converted-from")]
	public applicationVersionType convertedfrom
	{
		get
		{
			return convertedfromField;
		}
		set
		{
			convertedfromField = value;
		}
	}

	[XmlIgnore]
	public bool convertedfromSpecified
	{
		get
		{
			return convertedfromFieldSpecified;
		}
		set
		{
			convertedfromFieldSpecified = value;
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
	public double actualWidth
	{
		get
		{
			return actualWidthField;
		}
		set
		{
			actualWidthField = value;
		}
	}

	[XmlIgnore]
	public bool actualWidthSpecified
	{
		get
		{
			return actualWidthFieldSpecified;
		}
		set
		{
			actualWidthFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public double actualHeight
	{
		get
		{
			return actualHeightField;
		}
		set
		{
			actualHeightField = value;
		}
	}

	[XmlIgnore]
	public bool actualHeightSpecified
	{
		get
		{
			return actualHeightFieldSpecified;
		}
		set
		{
			actualHeightFieldSpecified = value;
		}
	}

	[XmlAttribute("align-x")]
	public double alignx
	{
		get
		{
			return alignxField;
		}
		set
		{
			alignxField = value;
		}
	}

	[XmlIgnore]
	public bool alignxSpecified
	{
		get
		{
			return alignxFieldSpecified;
		}
		set
		{
			alignxFieldSpecified = value;
		}
	}

	[XmlAttribute("align-y")]
	public double aligny
	{
		get
		{
			return alignyField;
		}
		set
		{
			alignyField = value;
		}
	}

	[XmlIgnore]
	public bool alignySpecified
	{
		get
		{
			return alignyFieldSpecified;
		}
		set
		{
			alignyFieldSpecified = value;
		}
	}

	[XmlAttribute("show-border")]
	[DefaultValue(false)]
	public bool ShowBorder
	{
		get
		{
			return showBorderField;
		}
		set
		{
			showBorderField = value;
		}
	}

	[XmlIgnore]
	public abstract object Item { get; set; }

	[XmlIgnore]
	public ITextStyleChangedHandler TextStyleChangedHandler { get; }

	[XmlIgnore]
	public abstract string[] mc14conversionlossannotations { get; set; }

	public bool ConvertedFromMC14
	{
		get
		{
			if (convertedfromSpecified)
			{
				return convertedfrom == applicationVersionType.Mathcad14;
			}
			return false;
		}
	}

	public bool UseOverrides => S11NProvider.UseOverrides;

	[XmlIgnore]
	public XmlDocument XmlContentDocument => S11NProvider.XmlContentDocument;

	[XmlIgnore]
	public PackagePart PackagePart => S11NProvider.PackagePart;

	[XmlIgnore]
	public ISerializationHelper Helper => S11NProvider.Helper;

	[XmlIgnore]
	public XmlNamespaceManager NameSpaceManager => S11NProvider.NameSpaceManager;

	[XmlIgnore]
	public IS11NProvider S11NProvider { get; set; }

	[XmlIgnore]
	public SolveBlockMemberType SolveBlockMemberType { get; set; }

	public regionBase()
	{
		mc14conversionlossField = false;
		showBorderField = false;
	}

	private void CollectAllAnnotations()
	{
		List<string> list = ((mc14conversionlossannotations == null) ? new List<string>() : new List<string>(mc14conversionlossannotations));
		if (Item is IMC14AnnotationProvider { MC14ConversionLossAnnotations: { } mC14ConversionLossAnnotations })
		{
			list.AddRange(mC14ConversionLossAnnotations);
		}
		mc14conversionlossannotations = ((list.Count > 0) ? list.ToArray() : null);
	}

	public void PreSerialize()
	{
		if (string.IsNullOrEmpty(regionid))
		{
			regionid = Helper.GetNextRegionId().ToString();
		}
		CollectAllAnnotations();
		if (Item is IS11NConsumer iS11NConsumer)
		{
			iS11NConsumer.S11NProvider = this;
		}
		if (Item is IHasPreSerialize)
		{
			(Item as IHasPreSerialize).PreSerialize();
		}
	}

	public static void GetOverrides(XmlAttributeOverrides overrides, Type[] typesOf)
	{
		foreach (Type type in typesOf)
		{
			XmlAttributes attributes = new XmlAttributes
			{
				XmlIgnore = true
			};
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			foreach (PropertyInfo propertyInfo in properties)
			{
				propertyInfo.GetCustomAttributes(inherit: false);
				if (propertyInfo.IsDefined(typeof(XmlArrayAttribute), inherit: false) || propertyInfo.IsDefined(typeof(XmlElementAttribute), inherit: false))
				{
					overrides.Add(type, propertyInfo.Name, attributes);
				}
			}
			attributes = new XmlAttributes
			{
				XmlIgnore = false
			};
			XmlAnyElementAttribute attribute = new XmlAnyElementAttribute
			{
				Order = 0
			};
			attributes.XmlAnyElements.Add(attribute);
			overrides.Add(type, "InnerXml", attributes);
		}
	}

	public void SetHeight(double newHeight)
	{
		height = newHeight;
		heightSpecified = true;
	}

	public void SetWidth(double newWidth)
	{
		width = newWidth;
		widthSpecified = true;
	}

	public string PackExternalObject(string sourceFileName, string uniqueId, ExternalObjectType objectType)
	{
		return S11NProvider.PackExternalObjectExt(sourceFileName, uniqueId ?? regionid, objectType);
	}

	public string PackIncludedWorksheet(string fullFilePath, DateTime lastSavedDate, string uniqueId, Func<Package, string, PackagePart> writePackagePart)
	{
		return S11NProvider.PackIncludedWorksheet(fullFilePath, lastSavedDate, uniqueId ?? regionid, writePackagePart);
	}

	public string PackFlowDocument(FlowDocument flowDocument, string flowDocumentRegionId)
	{
		return S11NProvider.PackFlowDocument(flowDocument, string.IsNullOrWhiteSpace(flowDocumentRegionId) ? regionid : flowDocumentRegionId);
	}

	public string PackProtectedPart(Stream content, string uniqueId, string regionType)
	{
		return S11NProvider.PackProtectedPart(content, string.IsNullOrWhiteSpace(uniqueId) ? regionid : uniqueId, regionType);
	}

	public string PackImage(ImagePackagingInformation pictureInfo)
	{
		if (pictureInfo.ImageId == null)
		{
			pictureInfo.ImageId = regionid;
		}
		return S11NProvider.PackImageExt(pictureInfo);
	}
}
