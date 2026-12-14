using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using MindTouch.IO;
using Ptc.Serialization;
using Ptc.Xml;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class ProtectedItemType : IS11NConsumer, IHasS11NProvider, IDeS11NConsumer
{
	private string dataidrefField;

	private string itemtypeField;

	private IProtectableDataType _dataToProtect;

	[XmlAttribute("item-type")]
	public string itemtype
	{
		get
		{
			return itemtypeField;
		}
		set
		{
			itemtypeField = value;
		}
	}

	[XmlIgnore]
	public IProtectableDataType DataToProtect
	{
		get
		{
			if (_dataToProtect == null)
			{
				IDeS11NProvider deS11NProvider = DeS11NProvider;
				SchemasManager.SchemaData schemaData = SchemasManager.GetSchemaData((SchemasManager.SchemaData data) => data.SchemaName == SchemasManager.Worksheet50);
				using Stream input = deS11NProvider.UnpackProtectedPart(dataidref);
				XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
				{
					ConformanceLevel = ConformanceLevel.Fragment,
					ValidationType = ValidationType.Schema,
					Schemas = schemaData.CompiledSchemaSet
				});
				XmlSerializer xmlSerializer = ProtectableTypesRegistry.GetXmlSerializer(itemtype, deS11NProvider.UseOverrides);
				_dataToProtect = (IProtectableDataType)xmlSerializer.Deserialize(xmlReader);
			}
			return _dataToProtect;
		}
		set
		{
			_dataToProtect = value;
		}
	}

	[XmlIgnore]
	public IS11NProvider S11NProvider { get; set; }

	[XmlIgnore]
	public IDeS11NProvider DeS11NProvider { get; set; }

	[XmlAttribute("data-idref")]
	public string dataidref
	{
		get
		{
			if (dataidrefField == null)
			{
				IS11NProvider s11NProvider = S11NProvider;
				using Stream stream = new ChunkedMemoryStream();
				XmlSerializer xmlSerializer = DataToProtect.GetXmlSerializer(s11NProvider.UseOverrides);
				DebugTools.DevAssert(ProtectableTypesRegistry.GetXmlSerializer(itemtype, s11NProvider.UseOverrides) == xmlSerializer, null);
				using (XmlWriter xmlWriter = XmlWriter.Create(stream, new XmlWriterSettings()))
				{
					xmlSerializer.Serialize(xmlWriter, DataToProtect);
				}
				dataidrefField = s11NProvider.PackProtectedPart(stream, null, itemtype);
			}
			return dataidrefField;
		}
		set
		{
			dataidrefField = value;
		}
	}
}
