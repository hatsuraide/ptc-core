using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Schema;
using Ptc.Serialization;

namespace Ptc.Xml;

public static class SchemasManager
{
	public enum SchemaNameEnum
	{
		App,
		Worksheet,
		Math,
		Presentation,
		Calculation,
		Integration,
		Provenance,
		Units,
		Result,
		SimpleTypes
	}

	public class SchemaData
	{
		private XmlSchema _schema;

		private XmlSchemaSet _schemaSet;

		public string SchemaName { get; private set; }

		public XmlSchema Schema
		{
			get
			{
				if (_schema == null)
				{
					Stream stream = SpiritResolver.Instance.GetStream(SchemaName);
					_schema = XmlSchema.Read(stream, null);
				}
				return _schema;
			}
		}

		public XmlSchemaSet CompiledSchemaSet
		{
			get
			{
				if (_schemaSet == null)
				{
					_schemaSet = new XmlSchemaSet
					{
						XmlResolver = SpiritResolver.Instance
					};
					_schemaSet.Add(Schema);
					_schemaSet.Compile();
				}
				return _schemaSet;
			}
		}

		public SchemaData(string name)
		{
			SchemaName = name;
		}

		public static implicit operator string(SchemaData data)
		{
			return data?.SchemaName;
		}
	}

	public static readonly Dictionary<SchemaNameEnum, SchemaData> ConstantSchemaDatas = new Dictionary<SchemaNameEnum, SchemaData>
	{
		{
			SchemaNameEnum.App,
			new SchemaData("Mathcad.app.xsd")
		},
		{
			SchemaNameEnum.Worksheet,
			new SchemaData("Mathcad.worksheet50.xsd")
		},
		{
			SchemaNameEnum.Math,
			new SchemaData("Mathcad.Math50.xsd")
		},
		{
			SchemaNameEnum.Presentation,
			new SchemaData("Mathcad.presentation10.xsd")
		},
		{
			SchemaNameEnum.Calculation,
			new SchemaData("Mathcad.calculation10.xsd")
		},
		{
			SchemaNameEnum.Integration,
			new SchemaData("Mathcad.integration10.xsd")
		},
		{
			SchemaNameEnum.Provenance,
			new SchemaData("Mathcad.provenance10.xsd")
		},
		{
			SchemaNameEnum.Units,
			new SchemaData("Mathcad.units10.xsd")
		},
		{
			SchemaNameEnum.Result,
			new SchemaData("Mathcad.result10.xsd")
		},
		{
			SchemaNameEnum.SimpleTypes,
			new SchemaData("Mathcad.SimpleTypes.xsd")
		}
	};

	public static List<SchemaData> RuntimeSchemaDatas = new List<SchemaData>();

	public static SchemaData App => ConstantSchemaDatas[SchemaNameEnum.App];

	public static SchemaData Worksheet50 => ConstantSchemaDatas[SchemaNameEnum.Worksheet];

	public static SchemaData Math50 => ConstantSchemaDatas[SchemaNameEnum.Math];

	public static SchemaData Presentation10 => ConstantSchemaDatas[SchemaNameEnum.Presentation];

	public static SchemaData Calculation10 => ConstantSchemaDatas[SchemaNameEnum.Calculation];

	public static SchemaData Integration10 => ConstantSchemaDatas[SchemaNameEnum.Integration];

	public static SchemaData Provenance10 => ConstantSchemaDatas[SchemaNameEnum.Provenance];

	public static SchemaData Units10 => ConstantSchemaDatas[SchemaNameEnum.Units];

	public static SchemaData Result10 => ConstantSchemaDatas[SchemaNameEnum.Result];

	public static SchemaData SimpleTypes => ConstantSchemaDatas[SchemaNameEnum.SimpleTypes];

	public static SchemaData GetSchemaData(Func<SchemaData, bool> compareFunc)
	{
		SchemaData schemaData = null;
		foreach (SchemaData value in ConstantSchemaDatas.Values)
		{
			if (compareFunc(value))
			{
				schemaData = value;
				break;
			}
		}
		if (schemaData == null)
		{
			foreach (SchemaData runtimeSchemaData in RuntimeSchemaDatas)
			{
				if (compareFunc(runtimeSchemaData))
				{
					schemaData = runtimeSchemaData;
					break;
				}
			}
		}
		return schemaData;
	}
}
