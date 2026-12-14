using System;
using System.ComponentModel;
using System.Windows.Controls;

namespace Ptc.Wpf.Printing;

public class PrintDialog : System.Windows.Controls.PrintDialog, IPrintDialogOptions
{
	[Flags]
	public enum RangeSelectionOptions
	{
		NoneEnabled = 0,
		CurrentPageEnabled = 1,
		SelectedPagesEnabled = 2,
		UserPageRangeEnabled = 4,
		AllButSelection = CurrentPageEnabled | UserPageRangeEnabled,
		AllEnabled = AllButSelection | SelectedPagesEnabled
	}

	public Win32PrintRange PrintRange
	{
		get
		{
			switch (PageRangeSelection)
			{
			case PageRangeSelection.AllPages:
				return Win32PrintRange.AllPages;
			case PageRangeSelection.UserPages:
				return Win32PrintRange.SomePages;
			case PageRangeSelection.CurrentPage:
				return Win32PrintRange.CurrentPage;
			case PageRangeSelection.SelectedPages:
				return Win32PrintRange.Selection;
			default:
				DebugTools.DevAssert(false, $"Unexpected PageRangeSelection value {PageRangeSelection}");
				return Win32PrintRange.AllPages;
			}
		}
		set
		{
			switch (value)
			{
			case Win32PrintRange.AllPages:
				PageRangeSelection = PageRangeSelection.AllPages;
				return;
			case Win32PrintRange.SomePages:
				PageRangeSelection = PageRangeSelection.UserPages;
				return;
			case Win32PrintRange.CurrentPage:
				PageRangeSelection = PageRangeSelection.CurrentPage;
				return;
			case Win32PrintRange.Selection:
				PageRangeSelection = PageRangeSelection.SelectedPages;
				return;
			}
			DebugTools.DevAssert(false, $"{value} PrintRange is not supported");
		}
	}

	[Description("Print to file check box checked.")]
	[Category("Behavior")]
	[DefaultValue(false)]
	public bool PrintToFile => false;

	[Description("File name for print to file.")]
	[Category("Behavior")]
	[DefaultValue("")]
	public string FileName => string.Empty;

	public new PageIndexRange PageRange => new PageIndexRange(base.PageRange);

	public PrintDialog(RangeSelectionOptions rangeSelectionOptions)
	{
		CurrentPageEnabled = rangeSelectionOptions.HasFlag(RangeSelectionOptions.CurrentPageEnabled);
		SelectedPagesEnabled = rangeSelectionOptions.HasFlag(RangeSelectionOptions.SelectedPagesEnabled);
		UserPageRangeEnabled = rangeSelectionOptions.HasFlag(RangeSelectionOptions.UserPageRangeEnabled);
	}
}
