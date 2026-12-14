using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Xml;

namespace Ptc.Serialization;

public abstract class PtcXmlResolver : XmlResolver
{
	protected string _fullSchemaNameFormat;

	public override ICredentials Credentials
	{
		set
		{
			throw new NotImplementedException();
		}
	}

	protected PtcXmlResolver(string fullSchemaNameFormat)
	{
		_fullSchemaNameFormat = fullSchemaNameFormat;
	}

	public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
	{
		return GetStream(SchemaName(absoluteUri));
	}

	public Stream GetStream(string schemaName)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = string.Format(_fullSchemaNameFormat, schemaName);
		return executingAssembly.GetManifestResourceStream(name);
	}

	protected abstract string SchemaName(Uri absoluteUri);
}
