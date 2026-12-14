using System.Windows;
using Ptc.Wpf;

namespace Ptc.Undo;

public class SetPropertyCommand : IUndoableCommand
{
	protected readonly DependencyObject _dependencyObject;

	private readonly DependencyProperty _dependencyProperty;

	private readonly object _newValue;

	private bool _hasLocalValue;

	private object _oldValue;

	protected virtual object Value
	{
		get
		{
			return _dependencyObject.GetValue(_dependencyProperty);
		}
		set
		{
			_dependencyObject.SetValue(_dependencyProperty, value);
		}
	}

	public string Name => $"set {_dependencyProperty.Name}";

	protected SetPropertyCommand(DependencyObject dependencyObject, DependencyProperty dependencyProperty, object newValue)
	{
		_dependencyObject = dependencyObject;
		_dependencyProperty = dependencyProperty;
		_newValue = newValue;
	}

	public bool Do()
	{
		_hasLocalValue = _dependencyObject.HasLocalValue(_dependencyProperty);
		_oldValue = Value;
		Value = _newValue;
		return true;
	}

	public void Undo()
	{
		if (_hasLocalValue)
		{
			Value = _oldValue;
		}
		else
		{
			ClearValue();
		}
	}

	protected virtual void ClearValue()
	{
		_dependencyObject.ClearValue(_dependencyProperty);
	}

	public void Redo()
	{
		Value = _newValue;
	}

	public static bool Execute(DependencyObject dependencyObject, DependencyProperty dependencyProperty, object newValue)
	{
		return CommandBuffer.Execute(new SetPropertyCommand(dependencyObject, dependencyProperty, newValue));
	}

	public static bool Toggle(DependencyObject dependencyObject, DependencyProperty dependencyProperty)
	{
		return CommandBuffer.Execute(new SetPropertyCommand(dependencyObject, dependencyProperty, !(bool)dependencyObject.GetValue(dependencyProperty)));
	}
}
