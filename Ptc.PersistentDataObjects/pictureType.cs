using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Packaging;
using System.Windows.Documents;
using System.Xml;
using System.Xml.Serialization;
using Ptc.Serialization;
using Ptc.Wpf;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class pictureType : IS11NConsumer, IHasS11NProvider, IS11NProvider, IBaseS11NProvider
{
	private basePictureType itemField;

	private ItemChoiceType itemElementNameField;

	[XmlElement("bmp", typeof(basePictureType), Order = 0)]
	[XmlElement("gif", typeof(basePictureType), Order = 0)]
	[XmlElement("ico", typeof(basePictureType), Order = 0)]
	[XmlElement("jpg", typeof(pictureTypeJpg), Order = 0)]
	[XmlElement("png", typeof(basePictureType), Order = 0)]
	[XmlElement("tiff", typeof(basePictureType), Order = 0)]
	[XmlElement("unknown", typeof(basePictureType), Order = 0)]
	[XmlElement("wdp", typeof(basePictureType), Order = 0)]
	[XmlChoiceIdentifier("ItemElementName")]
	public basePictureType Item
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

	[XmlElement(Order = 1)]
	[XmlIgnore]
	public ItemChoiceType ItemElementName
	{
		get
		{
			return itemElementNameField;
		}
		set
		{
			itemElementNameField = value;
		}
	}

	[XmlIgnore]
	public ITextStyleChangedHandler TextStyleChangedHandler { get; }

	[XmlIgnore]
	private Uri PictureSourceUri { get; set; }

	public bool UseOverrides => S11NProvider.UseOverrides;

	[XmlIgnore]
	public PackagePart PackagePart => S11NProvider.PackagePart;

	[XmlIgnore]
	public ISerializationHelper Helper => S11NProvider.Helper;

	[XmlIgnore]
	public XmlNamespaceManager NameSpaceManager => S11NProvider.NameSpaceManager;

	[XmlIgnore]
	public XmlDocument XmlContentDocument => S11NProvider.XmlContentDocument;

	[XmlIgnore]
	public IS11NProvider S11NProvider { get; set; }

	[XmlIgnore]
	public XmlNode[] InnerXml { get; set; }

	public pictureType()
	{
	}

	public pictureType(Uri sourceUri)
	{
		PictureSourceUri = sourceUri;
	}

	public string PackImage(ImagePackagingInformation pictureInfo)
	{
		pictureInfo.ImageExtension = Enum.GetName(typeof(ItemChoiceType), ItemElementName);
		pictureInfo.ImageSourceUri = PictureSourceUri;
		pictureInfo.Image = ImageUtils.CreateBitmapImageWithCacheOptions(PictureSourceUri);
		return S11NProvider.PackImageExt(pictureInfo);
	}

	public string PackExternalObject(string sourceFileName, string uniqueId, ExternalObjectType objectType)
	{
		throw new NotImplementedException();
	}

	public string PackIncludedWorksheet(string fullFilePath, DateTime lastSavedDate, string uniqueId, Func<Package, string, PackagePart> writePackagePart)
	{
		throw new NotImplementedException();
	}

	public string PackFlowDocument(FlowDocument flowDocument, string regionId)
	{
		throw new NotImplementedException();
	}

	public string PackProtectedPart(Stream content, string uniqueId, string regionType)
	{
		throw new NotImplementedException();
	}
}
