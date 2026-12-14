using System.Windows;

namespace Ptc.FunctionalitiesLimitation;

public struct DisplayFreemiumAboutBoxCommandParameter
{
	public readonly IPositionProvider LockedItem;

	public readonly EnumFunctionalityKey FunctionalityKey;

	public DisplayFreemiumAboutBoxCommandParameter(IPositionProvider lockedItem, EnumFunctionalityKey functionalityKey)
	{
		LockedItem = lockedItem;
		FunctionalityKey = functionalityKey;
	}

	public DisplayFreemiumAboutBoxCommandParameter(FrameworkElement lockedItem, EnumFunctionalityKey functionalityKey)
	{
		LockedItem = new FrameworkElementPositionWrapper(lockedItem);
		FunctionalityKey = functionalityKey;
	}
}
