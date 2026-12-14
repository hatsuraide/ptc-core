using System.Windows;
using System.Windows.Data;

namespace Ptc.Wpf;

public class PropertyBinding
{
	public DependencyProperty TargetProperty;

	public Binding Binding;

	public BindingExpressionBase Set(DependencyObject targetObject)
	{
		return BindingOperations.SetBinding(targetObject, TargetProperty, Binding);
	}

	public void Clear(DependencyObject targetObject)
	{
		BindingOperations.ClearBinding(targetObject, TargetProperty);
	}
}
