using System.ComponentModel;

namespace Ptc.Core;

public interface ICurrentTextFormatProperty : INotifyPropertyChanged
{
	TextFormat CurrentTextFormat { get; set; }
}
