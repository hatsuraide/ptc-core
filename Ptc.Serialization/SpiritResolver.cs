using System;
using System.Text;
using System.Xml;
using Ptc.Xml;

namespace Ptc.Serialization;

public class SpiritResolver : PtcXmlResolver
{
	private static SpiritResolver _instance;

	public static SpiritResolver Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SpiritResolver();
			}
			return _instance;
		}
	}

	private SpiritResolver()
		: base("Ptc.Schemas.{0}")
	{
	}

	public static void InitializeDocument(XmlDocument xmlDoc, string schemaName)
	{
		SchemasManager.SchemaData schemaData = SchemasManager.GetSchemaData((SchemasManager.SchemaData data) => data.SchemaName == schemaName);
		if (schemaData == null)
		{
			schemaData = new SchemasManager.SchemaData(schemaName);
			SchemasManager.RuntimeSchemaDatas.Add(schemaData);
		}
		xmlDoc.Schemas = schemaData.CompiledSchemaSet;
	}

	public static string SimpleXpathCreator(string prefix, string ns, params string[] parameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(prefix);
		foreach (string text in parameters)
		{
			stringBuilder.Append(ns + ":" + text + "/");
		}
		stringBuilder.Remove(stringBuilder.ToString().LastIndexOf("/"), 1);
		return stringBuilder.ToString();
	}

	public static XmlNode WorksheetRootNode(XmlNode xmlContentDocument, XmlNamespaceManager nameSpaceManager, string rootNodeName)
	{
		string xpath = "//ws:" + rootNodeName;
		return xmlContentDocument.SelectSingleNode(xpath, nameSpaceManager);
	}

	protected override string SchemaName(Uri absoluteUri)
	{
		string[] segments = absoluteUri.Segments;
		int num = segments.Length - 1;
		string text = segments[num];
		string text2 = string.Empty;
		if ("EN" == text)
		{
			text = "XMLSchema.dtd";
			num = 0;
		}
		else if ("datatypes.dtd" == text)
		{
			num = 0;
		}
		else if ("Math50.xsd" == text || "units10.xsd" == text || "provenance10.xsd" == text || "worksheet50.xsd" == text || "SimpleTypes.xsd" == text || "calculation10.xsd" == text)
		{
			text2 = "Mathcad";
		}
		if (string.Empty == text2)
		{
			if (num > 0)
			{
				text2 = segments[num - 1].Trim("/".ToCharArray());
			}
			else
			{
				DebugTools.DevAssert(false, "Unknown schema filename - if new schema file was added, add its path here...");
				text2 = "W3C";
			}
		}
		return $"{text2}.{text}";
	}
}
