using Ptc.FunctionalitiesLimitation;

namespace Ptc.Services;

public interface IFunctionalityService
{
	bool IsFunctionalityEnabled(EnumFunctionalityKey functionality);

	bool IsFunctionalityHasUnsupportedLicenseTypes(EnumFunctionalityKey functionality);
}
