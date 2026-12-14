using System.Windows.Forms;
using Microsoft.Win32;
using Ptc.Services;

namespace Ptc.Wpf;

public interface IDialogManager : IService
{
	bool IsDialogOpen { get; set; }

	DialogResult ShowDialog(System.Windows.Forms.FileDialog fileDialog);

	bool? ShowDialog(Microsoft.Win32.FileDialog fileDialog);
}
