namespace Ptc.Services;

public interface IApplicationBehaviorOptions : IService
{
	int CollectInputOutputStatesTimeout { get; set; }

	int DelayRecalculationInMsecAfterCloseExcel { get; set; }
}
