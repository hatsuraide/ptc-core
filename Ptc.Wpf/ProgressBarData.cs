namespace Ptc.Wpf;

public class ProgressBarData
{
	public string MessageFormat { get; private set; }

	public INotifyProgress ProgressNotifier { get; private set; }

	public ProgressBarData(string messageFormat, INotifyProgress progressNotifier)
	{
		MessageFormat = messageFormat;
		ProgressNotifier = progressNotifier;
	}
}
