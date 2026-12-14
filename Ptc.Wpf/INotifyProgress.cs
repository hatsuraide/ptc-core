using System;
using System.ComponentModel;

namespace Ptc.Wpf;

public interface INotifyProgress
{
	bool IsTrackingInProgress { get; }

	event ProgressChangedEventHandler ProgressChanged;

	event Action<bool> ProgressStopped;

	void SetProgressAbortTimeout(int msThreshold);

	void StartProgressTracking();

	void AbortProgressTracking();

	bool IsProgressTrackingAborted();
}
