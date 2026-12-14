using System.ComponentModel;
using System.Windows;

namespace Ptc.Core;

public interface ITextFormatOwner : ICurrentTextFormatProperty, INotifyPropertyChanged, ITextFormatCreation
{
	void SetTextFormatPropertyValue(DependencyProperty property, object value, bool isUndoRedo);
}
