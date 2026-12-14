using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;

namespace Ptc.Wpf;

public class ResourceProvider<TDictionary> where TDictionary : ResourceDictionary, new()
{
	private static TDictionary _dictionary;

	public static TDictionary Instance
	{
		get
		{
			if (_dictionary == null)
			{
				_dictionary = new TDictionary();
				VerifyResources(_dictionary);
			}
			return _dictionary;
		}
	}

	private ResourceProvider()
	{
	}

	public static void VerifyResources(ResourceDictionary dictionary, params Type[] keysOwnerTypes)
	{
		if (keysOwnerTypes.IsNullOrEmpty())
		{
			FieldInfo field = dictionary.GetType().GetField("KeysOwnerTypes", BindingFlags.Static | BindingFlags.Public);
			keysOwnerTypes = ((field != null) ? ((Type[])field.GetValue(null)) : new Type[1] { dictionary.GetType() });
		}
		Type[] array = keysOwnerTypes;
		foreach (Type type in array)
		{
			Dictionary<object, string> dictionary2 = new Dictionary<object, string>();
			if (type.IsEnum)
			{
				foreach (object value in Enum.GetValues(type))
				{
					dictionary2.Add(value, value.ToString());
				}
			}
			else
			{
				FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public);
				foreach (FieldInfo fieldInfo in fields)
				{
					dictionary2.Add(fieldInfo.GetValue(null), fieldInfo.Name);
				}
			}
			DebugTools.DevAssert(dictionary2.IsNotEmpty(), null);
			foreach (KeyValuePair<object, string> item in dictionary2)
			{
				object obj = null;
				try
				{
					obj = dictionary[item.Key];
				}
				catch
				{
				}
				DebugTools.DevAssert(obj != null, $"No resource found for {type.Name}.{item.Value}");
			}
		}
	}
}
