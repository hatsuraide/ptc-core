using System;
using System.Windows.Input;
using Ptc.FunctionalitiesLimitation;

namespace Ptc.Wpf;

public class RoutedUICommandWithFunctionalityKey : RoutedUICommand, IHasFunctionalityKey
{
	public EnumFunctionalityKey FunctionalityKey { get; protected set; }

	public RoutedUICommandWithFunctionalityKey()
	{
	}

	public RoutedUICommandWithFunctionalityKey(string text, string name, Type ownerType, EnumFunctionalityKey key)
		: base(text, name, ownerType)
	{
		FunctionalityKey = key;
	}
}
