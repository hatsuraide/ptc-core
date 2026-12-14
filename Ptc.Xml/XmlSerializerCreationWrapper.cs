using System;
using System.Collections;

namespace Ptc.Xml;

public class XmlSerializerCreationWrapper : IDisposable
{
	private readonly Hashtable _duplicatedEnvVars = new Hashtable();

	public XmlSerializerCreationWrapper()
	{
		Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
		foreach (DictionaryEntry environmentVariable in Environment.GetEnvironmentVariables())
		{
			string text = environmentVariable.Key.ToString();
			string value = environmentVariable.Value.ToString();
			if (hashtable.ContainsKey(text))
			{
				_duplicatedEnvVars.Add(text, value);
				Environment.SetEnvironmentVariable(text, null);
			}
			else
			{
				hashtable.Add(text, value);
			}
		}
	}

	public void Dispose()
	{
		foreach (DictionaryEntry duplicatedEnvVar in _duplicatedEnvVars)
		{
			Environment.SetEnvironmentVariable(duplicatedEnvVar.Key.ToString(), duplicatedEnvVar.Value.ToString());
		}
	}
}
