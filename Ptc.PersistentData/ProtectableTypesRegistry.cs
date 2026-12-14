using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Ptc.PersistentData;

public static class ProtectableTypesRegistry
{
	private static readonly Dictionary<string, Type> _map;

	static ProtectableTypesRegistry()
	{
		_map = new Dictionary<string, Type>();
		Register("Area", AreaType.TypeOfThis);
	}

	private static void Register(string rootElementName, Type typeToProtect)
	{
		if (!DebugTools.DevAssert(typeof(IProtectableDataType).IsAssignableFrom(typeToProtect) && typeToProtect.IsClass, null).Failed && !DebugTools.DevAssert(!_map.ContainsKey(rootElementName) && !_map.Values.Contains(typeToProtect), null).Failed)
		{
			_map.Add(rootElementName, typeToProtect);
		}
	}

	public static XmlSerializer GetXmlSerializer(string rootElementName, bool useOverrides)
	{
		if (DebugTools.DevAssert(_map.ContainsKey(rootElementName), null).Failed)
		{
			return null;
		}
		return ((IProtectableDataType)Activator.CreateInstance(_map[rootElementName])).GetXmlSerializer(useOverrides);
	}
}
