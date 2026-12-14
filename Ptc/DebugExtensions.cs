using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;

namespace Ptc;

public static class DebugExtensions
{
	private static Dictionary<Type, string[]> _types;

	[Conditional("DEBUG")]
	[DebuggerStepThrough]
	public static void VerifyPropertyName(this INotifyPropertyChanged obj, string propertyName)
	{
		DebugTools.DevAssert(VerifyPropertyName(obj.GetType(), propertyName), "Invalid property name: {0}", propertyName);
	}

	private static bool VerifyPropertyName(Type type, string propertyName)
	{
		if (_types == null)
		{
			_types = new Dictionary<Type, string[]>();
		}
		if (!_types.TryGetValue(type, out var value))
		{
			value = (from prop in TypeDescriptor.GetProperties(type).OfType<PropertyDescriptor>()
				select prop.Name).ToArray();
			Array.Sort(value);
			_types.Add(type, value);
		}
		return Array.BinarySearch(value, propertyName) > -1;
	}
}
