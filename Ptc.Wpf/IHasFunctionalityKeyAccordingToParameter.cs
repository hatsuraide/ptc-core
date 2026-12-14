using Ptc.FunctionalitiesLimitation;

namespace Ptc.Wpf;

public interface IHasFunctionalityKeyAccordingToParameter
{
	EnumFunctionalityKey GetFunctionalityKeyAccordingParameter(object parameter, bool failAssertionIfNotFound = true);
}
