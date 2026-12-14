using System;
using System.Windows.Input;

namespace Ptc.FunctionalitiesLimitation;

public static class FunctionalitiesLimitationCommands
{
	private static readonly Type _typeOfThis = typeof(FunctionalitiesLimitationCommands);

	public static readonly RoutedUICommand DisplayFreemiumAboutBox = new RoutedUICommand("Display Freemium About Box", "DisplayFreemiumAboutBox", _typeOfThis);
}
