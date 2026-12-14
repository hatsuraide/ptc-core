using System.Windows;

namespace Ptc;

public interface ITextStyleObject
{
	string Name { get; set; }

	string StyleKey { get; set; }

	string BasedOnKey { get; set; }

	TextDecorationCollection TextDecorations { get; set; }
}
