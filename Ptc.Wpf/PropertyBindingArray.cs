using System.Windows;

namespace Ptc.Wpf;

public class PropertyBindingArray
{
	private PropertyBinding[] _propertyBindings;

	public PropertyBindingArray(params PropertyBinding[] propertyBindings)
	{
		_propertyBindings = propertyBindings;
	}

	public void Set(DependencyObject dependencyObject)
	{
		PropertyBinding[] propertyBindings = _propertyBindings;
		for (int i = 0; i < propertyBindings.Length; i++)
		{
			propertyBindings[i].Set(dependencyObject);
		}
	}

	public void Clear(DependencyObject dependencyObject)
	{
		PropertyBinding[] propertyBindings = _propertyBindings;
		for (int i = 0; i < propertyBindings.Length; i++)
		{
			propertyBindings[i].Clear(dependencyObject);
		}
	}
}
