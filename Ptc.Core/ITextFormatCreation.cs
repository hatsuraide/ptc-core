using System.Windows;
using System.Windows.Documents;

namespace Ptc.Core;

public interface ITextFormatCreation
{
	void ApplyTextFormatPropertyValueToControl(DependencyProperty property, object value, Block block = null);
}
