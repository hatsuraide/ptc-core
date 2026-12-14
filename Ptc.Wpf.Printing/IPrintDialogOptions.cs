using System.Printing;

namespace Ptc.Wpf.Printing;

public interface IPrintDialogOptions
{
	Win32PrintRange PrintRange { get; }

	PageIndexRange PageRange { get; }

	bool PrintToFile { get; }

	string FileName { get; }

	PrintQueue PrintQueue { get; }

	PrintTicket PrintTicket { get; }
}
