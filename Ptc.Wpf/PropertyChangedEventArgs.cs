using System.ComponentModel;

namespace Ptc.Wpf;

public sealed class PropertyChangedEventArgs<TProperty> : PropertyChangedEventArgs, IPropertyChangedEventArgsExtended
{
	public TProperty OldValue { get; private set; }

	public TProperty NewValue { get; private set; }

	object IPropertyChangedEventArgsExtended.OldValue => OldValue;

	object IPropertyChangedEventArgsExtended.NewValue => NewValue;

	public PropertyChangedEventArgs(string propertyName, TProperty oldValue, TProperty newValue)
		: base(propertyName)
	{
		OldValue = oldValue;
		NewValue = newValue;
	}
}
