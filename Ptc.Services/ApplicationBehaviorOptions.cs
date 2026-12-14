namespace Ptc.Services;

public class ApplicationBehaviorOptions : IApplicationBehaviorOptions, IService
{
	private int _collectInputOutputStatesTimeout = -1;

	private int _delayRecalculationInMsecAfterCloseExcel;

	public int CollectInputOutputStatesTimeout
	{
		get
		{
			return _collectInputOutputStatesTimeout;
		}
		set
		{
			_collectInputOutputStatesTimeout = value;
		}
	}

	public bool IsConnected { get; set; }

	public int DelayRecalculationInMsecAfterCloseExcel
	{
		get
		{
			return _delayRecalculationInMsecAfterCloseExcel;
		}
		set
		{
			_delayRecalculationInMsecAfterCloseExcel = ((value >= 0) ? value : 0);
		}
	}
}
