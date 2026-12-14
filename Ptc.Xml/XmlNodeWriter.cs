using System;
using System.Xml;

namespace Ptc.Xml;

public class XmlNodeWriter : XmlWriter
{
	private readonly XmlNode _xmlNode;

	private WriteState _writeState;

	private XmlNode _currentNode;

	private readonly XmlDocument _xmlDocument;

	public override WriteState WriteState => _writeState;

	public XmlNodeWriter(XmlNode node)
	{
		_xmlNode = node;
		if (node is XmlDocument)
		{
			_xmlDocument = node as XmlDocument;
		}
		else
		{
			_xmlDocument = node.OwnerDocument;
		}
		_writeState = WriteState.Start;
		_currentNode = node;
	}

	public override void WriteStartDocument()
	{
	}

	public override void WriteStartDocument(bool standalone)
	{
		throw new NotImplementedException();
	}

	public override void WriteEndDocument()
	{
	}

	public override void WriteDocType(string name, string pubid, string sysid, string subset)
	{
		throw new NotImplementedException();
	}

	public override void WriteStartElement(string prefix, string localName, string ns)
	{
		if (string.IsNullOrEmpty(ns))
		{
			ns = _xmlNode.NamespaceURI;
		}
		_currentNode = _currentNode.AppendChild(_xmlDocument.CreateElement(prefix, localName, ns));
	}

	public override void WriteEndElement()
	{
		_currentNode = _currentNode.ParentNode;
	}

	public override void WriteFullEndElement()
	{
		_currentNode = _currentNode.ParentNode;
	}

	public override void WriteStartAttribute(string prefix, string localName, string ns)
	{
		_currentNode = _currentNode.Attributes.Append(_xmlDocument.CreateAttribute(prefix, localName, ns));
	}

	public override void WriteEndAttribute()
	{
		_currentNode = ((XmlAttribute)_currentNode).OwnerElement;
	}

	public override void WriteCData(string text)
	{
		throw new NotImplementedException();
	}

	public override void WriteComment(string text)
	{
		throw new NotImplementedException();
	}

	public override void WriteProcessingInstruction(string name, string text)
	{
		throw new NotImplementedException();
	}

	public override void WriteEntityRef(string name)
	{
		throw new NotImplementedException();
	}

	public override void WriteCharEntity(char ch)
	{
		throw new NotImplementedException();
	}

	public override void WriteWhitespace(string ws)
	{
	}

	public override void WriteString(string text)
	{
		_currentNode.AppendChild(_xmlDocument.CreateTextNode(text));
	}

	public override void WriteSurrogateCharEntity(char lowChar, char highChar)
	{
		throw new NotImplementedException();
	}

	public override void WriteChars(char[] buffer, int index, int count)
	{
		throw new NotImplementedException();
	}

	public override void WriteRaw(char[] buffer, int index, int count)
	{
		throw new NotImplementedException();
	}

	public override void WriteRaw(string data)
	{
		_currentNode.AppendChild(_xmlDocument.CreateTextNode(data));
	}

	public override void WriteBase64(byte[] buffer, int index, int count)
	{
		_currentNode.AppendChild(_xmlDocument.CreateTextNode(Convert.ToBase64String(buffer, index, count, Base64FormattingOptions.None)));
	}

	public override void Close()
	{
		_currentNode = null;
	}

	public override void Flush()
	{
	}

	public override string LookupPrefix(string ns)
	{
		return ns;
	}
}
