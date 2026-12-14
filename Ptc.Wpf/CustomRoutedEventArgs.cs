using System.Windows;

namespace Ptc.Wpf;

public class CustomRoutedEventArgs<T> : RoutedEventArgs
{
	public readonly T Parameter;

	public CustomRoutedEventArgs(RoutedEvent routedEvent, T param)
		: base(routedEvent)
	{
		Parameter = param;
	}
}
