using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;
using Ptc.Serialization;
using Ptc.Xml;

namespace Ptc.Core.Serialization;

public class ApplicationPropertiesXmlSerializable : IXmlSerializable, IShouldValidate
{
	private readonly ISerializationHelper _helper;

	public bool ShouldValidateOnWrite => true;

	public bool ShouldValidateOnRead => true;

	public ApplicationPropertiesXmlSerializable(ISerializationHelper helper)
	{
		_helper = helper;
	}

	public XmlSchema GetSchema()
	{
		return SchemasManager.App.Schema;
	}

	public void ReadXml(XmlReader reader)
	{
		propertiesType propertiesType2 = (propertiesType)propertiesType.XmlSerializer.Deserialize(reader);
		_helper.ApplicationName = propertiesType2.application;
		_helper.AppVersion = new Version(propertiesType2.appVersion.Value);
		_helper.Release = propertiesType2.appVersion.release;
		_helper.FormatVersion = new Version(propertiesType2.serializationVersion.Value);
		_helper.EngineVersion = propertiesType2.engineVersion;
		if (!(XmlWorksheetData.CurrentFormatVersion >= new Version(propertiesType2.serializationVersion.Value)))
		{
			throw new IncompatibleFormatWorksheetException();
		}
		if (propertiesType2.schemaPropertiesList == null)
		{
			return;
		}
		schemaPropertiesType[] schemaPropertiesList = propertiesType2.schemaPropertiesList;
		foreach (schemaPropertiesType schemaPropertiesType2 in schemaPropertiesList)
		{
			if (EnumHelper.TryParse<SchemasManager.SchemaNameEnum>(schemaPropertiesType2.name, out var enumValue))
			{
				_helper.SerializedSchemaVersions.Add(enumValue, new Version(schemaPropertiesType2.version));
			}
		}
	}

	public void WriteXml(XmlWriter writer)
	{
		List<schemaPropertiesType> list = new List<schemaPropertiesType>();
		foreach (KeyValuePair<SchemasManager.SchemaNameEnum, Version> serializedSchemaVersion in _helper.SerializedSchemaVersions)
		{
			list.Add(new schemaPropertiesType
			{
				name = serializedSchemaVersion.Key.ToString(),
				version = serializedSchemaVersion.Value.ToString()
			});
		}
		propertiesType o = new propertiesType
		{
			application = _helper.ApplicationName,
			appVersion = new propertiesTypeAppVersion
			{
				Value = _helper.AppVersion.ToString(),
				release = _helper.Release
			},
			serializationVersion = new propertiesTypeSerializationVersion
			{
				Value = _helper.FormatVersion.ToString(),
				architecture = XmlWorksheetData.Architecture,
				architectureSpecified = true,
				Culture = CultureInfo.CurrentCulture.ToString(),
				UiCulture = CultureInfo.CurrentUICulture.ToString()
			},
			engineVersion = _helper.EngineVersion,
			build = XmlWorksheetData.BuildId,
			schemaPropertiesList = list.ToArray()
		};
		propertiesType.XmlSerializer.Serialize(writer, o);
	}
}
