using Ptc.FunctionalitiesLimitation;
using Ptc.License;

namespace Ptc.Services;

public class FunctionalityService : IFunctionalityService
{
	private readonly FunctionalitiesLimitationDictionary _functionalitiesLimitationDictionary;

	private static FunctionalityService _instance;

	public static FunctionalityService Instance => _instance ?? (_instance = new FunctionalityService());

	private FunctionalityService()
	{
		_functionalitiesLimitationDictionary = new FunctionalitiesLimitationDictionary();
	}

	public bool IsFunctionalityEnabled(EnumFunctionalityKey functionality)
	{
		FunctionalityItem functionalityItem = _functionalitiesLimitationDictionary[functionality] as FunctionalityItem;
		if (AssertionE.Failed == (AssertionE)DebugTools.AssertNotNull(functionalityItem, $"FunctionalityItem with the {functionality} key was not found in the Functionality Dictionary."))
		{
			return true;
		}
		if (LicenseManager.Instance == null)
		{
			return true;
		}
		EnumHelper.TryParse<LicenseTypeBitFlags>(LicenseManager.Instance.LicenseType, out var enumValue);
		return (enumValue & functionalityItem.UnsupportedLicenseTypes) == 0;
	}

	public bool IsFunctionalityHasUnsupportedLicenseTypes(EnumFunctionalityKey functionality)
	{
		FunctionalityItem functionalityItem = _functionalitiesLimitationDictionary[functionality] as FunctionalityItem;
		if (AssertionE.Failed == (AssertionE)DebugTools.AssertNotNull(functionalityItem, $"FunctionalityItem with the {functionality} key was not found in the Functionality Dictionary."))
		{
			return true;
		}
		return functionalityItem.UnsupportedLicenseTypes != 0;
	}
}
