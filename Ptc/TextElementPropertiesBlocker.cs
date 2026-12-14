using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Documents;

namespace Ptc;

public static class TextElementPropertiesBlocker
{
	private static IList<DependencyProperty> _dependencyPropertiesToFixate;

	static TextElementPropertiesBlocker()
	{
		_dependencyPropertiesToFixate = ReadInheritedDependencyProperties(new Type[2]
		{
			typeof(TextElement),
			typeof(Typography)
		});
	}

	public static void FixatePropertiesValues(DependencyObject objToFixate)
	{
		if (DebugTools.DevAssert(objToFixate != null, null).Failed)
		{
			return;
		}
		foreach (DependencyProperty item in _dependencyPropertiesToFixate)
		{
			try
			{
				objToFixate.SetValue(item, objToFixate.GetValue(item));
			}
			catch (Exception ex)
			{
				DebugTools.FailAssertion(ex.Message);
			}
		}
	}

	private static DependencyProperty[] ReadInheritedDependencyProperties(IEnumerable<Type> typesListToScan)
	{
		List<DependencyProperty> res = new List<DependencyProperty>();
		List<Type> extendedTypesList = new List<Type>(typesListToScan);
		try
		{
			typesListToScan.Each((Type typeToScan) =>
			{
				extendedTypesList.AddRange((from type in Assembly.GetAssembly(typeToScan).GetTypes()
					where type != typeToScan && type.IsSubclassOf(typeToScan)
					select type).ToList());
			});
			extendedTypesList.Each((Type typeToScan) =>
			{
				res.AddRange(ReadInheritedDependencyProperties(typeToScan));
			});
		}
		catch
		{
		}
		return res.Distinct().ToArray();
	}

	private static List<DependencyProperty> ReadInheritedDependencyProperties(Type typeToScan)
	{
		List<DependencyProperty> list = new List<DependencyProperty>();
		foreach (string item in from dp in typeToScan.GetFields(BindingFlags.Static | BindingFlags.Public)
			where dp.FieldType == typeof(DependencyProperty)
			select dp.Name.Substring(0, dp.Name.LastIndexOf("Property")))
		{
			DependencyPropertyDescriptor val = DependencyPropertyDescriptor.FromName(item, typeToScan, typeof(DependencyObject));
			if (val != null)
			{
				DependencyProperty dependencyProperty = val.DependencyProperty;
				if (dependencyProperty.DefaultMetadata is FrameworkPropertyMetadata { AffectsMeasure: not false } frameworkPropertyMetadata && DebugTools.DevAssert(frameworkPropertyMetadata.Inherits && val.IsAttached && !((PropertyDescriptor)(object)val).IsReadOnly, null).Passed)
				{
					list.Add(dependencyProperty);
				}
			}
		}
		return list;
	}
}
