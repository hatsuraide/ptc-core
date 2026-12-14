using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Markup;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using MindTouch.IO;

namespace Ptc.Xml;

public static class XmlHelper
{
	public static XmlAttribute AddAttribute(XmlElement node, string name, string value)
	{
		XmlAttribute xmlAttribute = node.OwnerDocument.CreateAttribute(name);
		xmlAttribute.Value = value;
		node.Attributes.Append(xmlAttribute);
		return xmlAttribute;
	}

	public static XmlElement AddChild(XmlElement node, string name, string innerText, bool nonPrintableExpected)
	{
		XmlElement xmlElement = node.OwnerDocument.CreateElement(name);
		xmlElement.InnerText = ReplaceNonPrintableCharacters(innerText);
		if (!nonPrintableExpected)
		{
			DebugTools.DevAssert(innerText.Length == xmlElement.InnerText.Length, null);
		}
		node.AppendChild(xmlElement);
		return xmlElement;
	}

	public static string ReplaceNonPrintableCharacters(string text)
	{
		if (text.IsNullOrEmpty())
		{
			return text;
		}
		return Regex.Replace(text, "[\0-\b]|[\v-\f]|[\u000e-\u001f]", (Match m) =>
		{
			string value = m.Groups[0].Value;
			return $"&#x{(int)value[0]:x4};";
		});
	}

	public static void SearchForNodesInXml(XmlNode root, string nodeName, Delegate1<XmlNode> action)
	{
		foreach (XmlNode childNode in root.ChildNodes)
		{
			if (childNode.Name.Equals(nodeName))
			{
				action(childNode);
			}
			else if (childNode.HasChildNodes)
			{
				SearchForNodesInXml(childNode, nodeName, action);
			}
		}
	}

	public static void UpdateToLowerCase(IEnumerable<XElement> elements, IEnumerable<string> names)
	{
		foreach (XElement element in elements)
		{
			foreach (string name in names)
			{
				XAttribute xAttribute = element.Attribute(XName.Get(name, ""));
				if (xAttribute != null)
				{
					xAttribute.Value = xAttribute.Value.ToLowerInvariant();
				}
			}
		}
	}

	public static XElement XmlNodeToXElement(XmlNode source)
	{
		XDocument xDocument = new XDocument();
		using (XmlWriter w = xDocument.CreateWriter())
		{
			source.WriteTo(w);
		}
		return xDocument.Root;
	}

	public static XmlNode XElementToXmlNode(XElement source)
	{
		using XmlReader xmlReader = source.CreateReader();
		XmlDocument xmlDocument = new XmlDocument(xmlReader.NameTable);
		xmlDocument.Load(xmlReader);
		return xmlDocument;
	}

	public static void UpdateNameSpace(IEnumerable<XElement> elements, string newNameSpaceName)
	{
		if (elements == null)
		{
			return;
		}
		foreach (XElement element in elements)
		{
			if (string.IsNullOrEmpty(element.Name.Namespace.NamespaceName))
			{
				element.Name = XName.Get(element.Name.LocalName, newNameSpaceName);
				if (element.HasElements)
				{
					UpdateNameSpace(element.Elements(), newNameSpaceName);
				}
			}
		}
	}

	public static StreamWriter CreateStreamWriterForXamlCopy(Stream stream, bool leaveOpen)
	{
		return new StreamWriter(stream, Encoding.UTF8, 1024, leaveOpen);
	}

	public static object CreateXamlCopy(object source)
	{
		using ChunkedMemoryStream chunkedMemoryStream = new ChunkedMemoryStream();
		using (StreamWriter streamWriter = CreateStreamWriterForXamlCopy(chunkedMemoryStream, leaveOpen: true))
		{
			XamlWriter.Save(source, streamWriter);
			streamWriter.Flush();
		}
		chunkedMemoryStream.Position = 0L;
		return XamlReader.Load(chunkedMemoryStream);
	}

	public static XmlElement GetXmlElementIfLocalNameIsSuitable(XmlNode element, string expectedLocalName)
	{
		if (element == null || !(element.LocalName == expectedLocalName))
		{
			return null;
		}
		return element as XmlElement;
	}

	public static List<string> GetNodeValueFromXml(string xmlPath, string xPathExpr)
	{
		List<string> list = new List<string>();
		FileStream fileStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read);
		if (fileStream.CanRead)
		{
			XPathDocument xPathDocument = new XPathDocument(fileStream) ?? throw new ArgumentNullException("xPathDocument");
			XPathExpression expr = XPathExpression.Compile(xPathExpr);
			XPathNodeIterator xPathNodeIterator = xPathDocument.CreateNavigator().Select(expr);
			for (int i = 0; i < xPathNodeIterator.Count; i++)
			{
				if (xPathNodeIterator.MoveNext())
				{
					list.Add(xPathNodeIterator.Current.Value);
				}
			}
		}
		return list;
	}
}
