using Ptc.License;

namespace Ptc.FunctionalitiesLimitation;

public class FunctionalityItem
{
	public EnumFunctionalityKey FunctionalityKey { get; set; }

	public FunctionalityItem Parent { get; set; }

	public EnumFunctionalityRelationType FunctionalityRelationType { get; set; }

	public LicenseTypeBitFlags UnsupportedLicenseTypes { get; set; }
}
