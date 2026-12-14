using System.ComponentModel;

namespace Ptc.Core;

public interface IHelpSettings : INotifyPropertyChanged
{
	bool DocOptionsEnabled { get; set; }

	bool IsHelpDefault { get; set; }

	string HelpPath { get; set; }
}
