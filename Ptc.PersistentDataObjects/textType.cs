using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Xml;
using System.Xml.Serialization;
using MindTouch.IO;
using Ptc.Core;
using Ptc.PersistentData;
using Ptc.Serialization;
using Ptc.Xml;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class textType : RegionCollectionPreSerializer, IMC14AnnotationProvider, IS11NConsumer, IHasS11NProvider, IDeS11NConsumer, IRegionCollectionType, IHasPreSerialize, ITextFormatCreation
{
	private XmlElement anyField;

	private textEmbeddedRegionType[] regionsField;

	private bool istextblockField;

	private string itemidrefField;

	private static readonly Version _lastVerToContainPageGaps = new Version(1, 0, 1, 12);

	private IS11NProvider _s11NProvider;

	private FlowDocument _document;

	private IDeS11NProvider _deS11NProvider;

	private bool _saveInline;

	[XmlAnyElement(Namespace = "http://schemas.microsoft.com/winfx/2006/xaml/presentation", Order = 0)]
	public XmlElement Any
	{
		get
		{
			return anyField;
		}
		set
		{
			anyField = value;
		}
	}

	[XmlArray(Order = 1)]
	[XmlArrayItem("region", IsNullable = false)]
	public textEmbeddedRegionType[] regions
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

	[XmlAttribute("is-text-block")]
	[DefaultValue(false)]
	public bool istextblock
	{
		get
		{
			return istextblockField;
		}
		set
		{
			istextblockField = value;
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
	public IS11NProvider S11NProvider
	{
		get
		{
			return _s11NProvider;
		}
		set
		{
			if (_s11NProvider != value)
			{
				_s11NProvider = value;
				Regions.EmptyIfNull().Each((IRegionType region) =>
				{
					region.S11NProvider = value;
				});
				SetXaml();
			}
		}
	}

	[XmlIgnore]
	public int VisualNumberOfLines { get; set; }

	[XmlIgnore]
	public List<string> FontNames { get; set; }

	[XmlIgnore]
	public FlowDocument Document
	{
		get
		{
			return _document;
		}
		set
		{
			SetDocument(value);
		}
	}

	[XmlIgnore]
	private FlowDocument DocumentWithTextFormat { get; set; }

	[XmlIgnore]
	public bool SaveInline
	{
		get
		{
			return _saveInline;
		}
		set
		{
			if (value != _saveInline)
			{
				if (Document != null)
				{
					DebugTools.DevAssert(false, null);
				}
				else
				{
					_saveInline = value;
				}
			}
		}
	}

	[XmlIgnore]
	public IEnumerable<string> MC14ConversionLossAnnotations => MC14ConversionLossAnnotationsLocal;

	[XmlIgnore]
	public List<string> MC14ConversionLossAnnotationsLocal { get; set; }

	[XmlIgnore]
	public IDeS11NProvider DeS11NProvider
	{
		get
		{
			return _deS11NProvider;
		}
		set
		{
			if (_deS11NProvider == value)
			{
				return;
			}
			_deS11NProvider = value;
			if (DebugTools.DevAssert(Any != null || itemidref != null, null).Passed)
			{
				if (Any != null)
				{
					_document = LoadFlowDocumentFromInnerXml();
				}
				if (itemidref != null)
				{
					_deS11NProvider.UnpackFlowDocument(ref _document, itemidref);
				}
			}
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
			regions = ((value != null) ? value.Cast<textEmbeddedRegionType>().ToArray() : null);
		}
	}

	public textType()
	{
		istextblockField = false;
	}

	private void SetDocument(FlowDocument document)
	{
		DebugTools.DevAssert(_document == null && document != null, null);
		_document = document;
		if (_saveInline)
		{
			DocumentWithTextFormat = document;
		}
		else
		{
			DocumentWithTextFormat = new FlowDocument
			{
				Language = Document.Language
			};
			TextFormat.CopyTextFormat(Document, DocumentWithTextFormat);
		}
		SetXaml();
	}

	private void SerializeFlowDocument(IS11NProvider s11NProvider, string regionId)
	{
		itemidref = (_saveInline ? null : s11NProvider.PackFlowDocument(Document, regionId));
		Any = CreateXamlFromFlowDocument(DocumentWithTextFormat);
	}

	private static XmlElement CreateXamlFromFlowDocument(FlowDocument flowDocument)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (ChunkedMemoryStream chunkedMemoryStream = new ChunkedMemoryStream())
		{
			using (StreamWriter streamWriter = XmlHelper.CreateStreamWriterForXamlCopy(chunkedMemoryStream, leaveOpen: true))
			{
				XamlWriter.Save(flowDocument, streamWriter);
				streamWriter.Flush();
			}
			chunkedMemoryStream.Position = 0L;
			xmlDocument.Load(chunkedMemoryStream);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		if (documentElement != null)
		{
			xmlDocument.RemoveChild(documentElement);
		}
		return documentElement;
	}

	private void SetXaml()
	{
		if (Document != null && S11NProvider != null)
		{
			SerializeFlowDocument(S11NProvider, null);
		}
		else
		{
			Any = null;
		}
	}

	public void AddAnnotation(MC14ConversionAnnotationType annotation)
	{
		this.AddMC14ConversionLossAnnotations(annotation);
	}

	public void AddFontName(string name)
	{
		if (FontNames == null)
		{
			FontNames = new List<string> { name };
		}
		else if (!FontNames.Contains(name))
		{
			FontNames.Add(name);
		}
	}

	private FlowDocument LoadFlowDocumentFromInnerXml()
	{
		XmlNode any = Any;
		XmlNamespaceManager nsManager = TextRegionSerializationHelper.CreateNamespaceManagerForTextRegions(any);
		RemovePageGapContainers(any, nsManager);
		TextRegionSerializationHelper.CopyImagesFromPackageIntoFlowDocument(any, _deS11NProvider, nsManager);
		object obj;
		using (XmlNodeReader reader = new XmlNodeReader(any))
		{
			obj = XamlReader.Load(reader);
		}
		return obj as FlowDocument;
	}

	private void RemovePageGapContainers(XmlNode xmlNode, XmlNamespaceManager nsManager)
	{
		if (!(_deS11NProvider.Helper.FormatVersion == null) && !(_deS11NProvider.Helper.FormatVersion <= _lastVerToContainPageGaps))
		{
			return;
		}
		string xPath = $"//{TextRegionSerializationHelper.PTC_CONTROLS_TEXT_NAMESPACE[0]}:{TextRegionSerializationHelper.PAGE_GAP_CONTAINER_NODE_NAME}";
		foreach (XmlNode item in TextRegionSerializationHelper.SelectNodes(xmlNode, xPath, nsManager))
		{
			XmlNode? parentNode = item.ParentNode;
			DebugTools.DevAssert(parentNode != null, null);
			parentNode.RemoveChild(item);
		}
	}

	public void ApplyTextFormatPropertyValueToControl(DependencyProperty property, object value, Block block = null)
	{
		TextFormat.SetTextFormat(property, value, DocumentWithTextFormat);
	}

	public static TextPointer GetPositionAtOffset(FlowDocument document, int offset)
	{
		return document.ContentStart.GetPositionAtOffset(offset);
	}

	public static int GetOffsetToPosition(FlowDocument document, TextPointer position)
	{
		return document.ContentStart.GetOffsetToPosition(position);
	}
}
