namespace Ptc.Wpf;

public interface ICustomFontSizeOwner
{
	double FontSizeForReport { get; }

	double? FontSizeToRestore { set; }
}
