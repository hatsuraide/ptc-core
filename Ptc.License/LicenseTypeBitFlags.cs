using System;

namespace Ptc.License;

[Flags]
public enum LicenseTypeBitFlags
{
	NoLicense = 1,
	Trial = 2,
	EducationSub = 4,
	EducationTerm = 8,
	Education = 0x10,
	CommercialSub = 0x20,
	CommercialTerm = 0x40,
	Commercial = 0x80
}
