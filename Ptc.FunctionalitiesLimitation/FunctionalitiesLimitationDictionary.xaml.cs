using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace Ptc.FunctionalitiesLimitation;

public partial class FunctionalitiesLimitationDictionary : ResourceDictionary
{
	private static readonly FunctionalitiesLimitationDictionary _default = new FunctionalitiesLimitationDictionary();

	public FunctionalitiesLimitationDictionary()
	{
		InitializeComponent();
	}

	public static EnumFunctionalityKey GetParentFunctionalityKey(EnumFunctionalityKey functionalityKey)
	{
		EnumFunctionalityKey result = EnumFunctionalityKey.GlobalCategory;
		if (_default[functionalityKey] is FunctionalityItem { Parent: var parent })
		{
			if (parent != null)
			{
				result = parent.FunctionalityKey;
			}
		}
		else
		{
			DebugTools.DevAssert(false, "FunctionalityItem corresponding the functionality key given was not found in dictionary.");
		}
		return result;
	}
}
