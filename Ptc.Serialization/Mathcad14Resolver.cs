using System;
using System.IO;
using System.Xml;

namespace Ptc.Serialization;

public class Mathcad14Resolver : PtcXmlResolver
{
	public Stream MainStream => GetStream("worksheet30.xsd");

	public Mathcad14Resolver()
		: base("Ptc.Mathcad14.schema.{0}")
	{
	}

	public static void InitializeDocument(XmlDocument xmlMetadata)
	{
		Mathcad14Resolver mathcad14Resolver = new Mathcad14Resolver();
		XmlReaderSettings settings = new XmlReaderSettings
		{
			ProhibitDtd = false
		};
		using XmlReader schemaDocument = XmlReader.Create(mathcad14Resolver.MainStream, settings);
		xmlMetadata.Schemas.XmlResolver = mathcad14Resolver;
		xmlMetadata.Schemas.Add(null, schemaDocument);
		xmlMetadata.Schemas.Compile();
	}

	protected override string SchemaName(Uri absoluteUri)
	{
		string text = absoluteUri.Segments[^1];
		if ("EN" == text)
		{
			text = "XMLSchema.dtd";
		}
		return text;
	}
}
