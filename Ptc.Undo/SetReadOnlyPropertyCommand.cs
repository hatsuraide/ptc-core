using System.Windows;

namespace Ptc.Undo;

public class SetReadOnlyPropertyCommand : SetPropertyCommand
{
	private readonly DependencyPropertyKey _dependencyPropertyKey;

	protected override object Value
	{
		get
		{
			return base.Value;
		}
		set
		{
			_dependencyObject.SetValue(_dependencyPropertyKey, value);
		}
	}

	public SetReadOnlyPropertyCommand(DependencyObject dependencyObject, DependencyPropertyKey dependencyPropertyKey, object newValue)
		: base(dependencyObject, dependencyPropertyKey.DependencyProperty, newValue)
	{
		_dependencyPropertyKey = dependencyPropertyKey;
	}

	protected override void ClearValue()
	{
		_dependencyObject.ClearValue(_dependencyPropertyKey);
	}
}
