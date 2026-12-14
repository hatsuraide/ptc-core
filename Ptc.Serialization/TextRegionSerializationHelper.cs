using System;
using System.IO;
using System.IO.Packaging;
using System.Windows;
using System.Windows.Documents;
using System.Xml;
using JetBrains.Annotations;
using Ptc.Wpf;

namespace Ptc.Serialization;

public static class TextRegionSerializationHelper
{
	public static readonly string[] PTC_CONTROLS_TEXT_NAMESPACE = new string[2] { "pct", "clr-namespace:Ptc.Controls.Text;assembly=Ptc.Controls.Text" };

	public static readonly string PAGE_GAP_CONTAINER_NODE_NAME = "PageGapContainer";

	private static readonly Version _firstVerToNotPackFlowDocumentImages = new Version(3, 0, 0, 0);

	private static string GetAttributeValueAndRemoveIt(XmlNode xmlNode, string name)
	{
		string result;
		if (xmlNode.Attributes != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes[name];
			if (xmlAttribute != null)
			{
				result = xmlAttribute.Value;
				xmlNode.Attributes.Remove(xmlAttribute);
			}
			else
			{
				result = null;
			}
		}
		else
		{
			result = null;
		}
		return result;
	}

	public static XmlNamespaceManager CreateNamespaceManagerForTextRegions(XmlNode root)
	{
		XmlDocument xmlDocument = (root as XmlDocument) ?? root.OwnerDocument;
		XmlNamespaceManager xmlNamespaceManager;
		if (xmlDocument == null)
		{
			xmlNamespaceManager = null;
		}
		else
		{
			xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("p", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
			xmlNamespaceManager.AddNamespace(PTC_CONTROLS_TEXT_NAMESPACE[0], PTC_CONTROLS_TEXT_NAMESPACE[1]);
		}
		return xmlNamespaceManager;
	}

	public static void SaveTextRangeAsXamlPackage(TextRangeExtended src, Stream stream)
	{
		src.Save(stream, DataFormats.XamlPackage, preserveTextElements: true);
	}

	public static TextRangeExtended GetTextRangeFromStartToEnd(FlowDocument flowDocument)
	{
		return new TextRangeExtended(flowDocument.ContentStart, flowDocument.ContentEnd);
	}

	public static void CopyImagesFromPackageIntoFlowDocument(XmlNode flowDocumentXaml, IDeS11NProvider d11NProvider, XmlNamespaceManager nsManager)
	{
		if (!(d11NProvider.Helper.FormatVersion == null) && !(d11NProvider.Helper.FormatVersion < _firstVerToNotPackFlowDocumentImages))
		{
			return;
		}
		string xPath = string.Format("//{0}:{1}", "p", "Image");
		foreach (XmlNode item in SelectNodes(flowDocumentXaml, xPath, nsManager))
		{
			string attributeValueAndRemoveIt = GetAttributeValueAndRemoveIt(item, "item-idref");
			if (DebugTools.DevAssert(!string.IsNullOrEmpty(attributeValueAndRemoveIt), null).Passed)
			{
				PackageRelationship relationship = d11NProvider.PackagePart.GetRelationship(attributeValueAndRemoveIt);
				string value = ImageUtils.CopyImageToTempBitmap(PackUriHelper.Create(new Uri(Path.GetFullPath(d11NProvider.FilePath), UriKind.Absolute), relationship.TargetUri)).ToString();
				if (DebugTools.DevAssert(!string.IsNullOrEmpty(value), null).Passed)
				{
					((XmlElement)item).SetAttribute("Source", value);
				}
			}
		}
	}

	[NotNull]
	public static XmlNodeList SelectNodes(XmlNode parentNode, string xPath, XmlNamespaceManager namespaceManager)
	{
		return parentNode.SelectNodes(xPath, namespaceManager);
	}
}
