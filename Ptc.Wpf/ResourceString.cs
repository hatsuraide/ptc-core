using System.Windows;
using System.Windows.Markup;

namespace Ptc.Wpf;

[ContentProperty("Value")]
public class ResourceString
{
	[Localizability(LocalizationCategory.Text, Readability = Readability.Readable, Modifiability = Modifiability.Modifiable)]
	public string Value { get; set; }

	[Localizability(LocalizationCategory.Text, Readability = Readability.Readable, Modifiability = Modifiability.Modifiable)]
	public string StringFormat { get; set; }

	public string String => ToString();

	public override string ToString()
	{
		if (!StringFormat.IsNotEmpty())
		{
			return Value;
		}
		return string.Format(StringFormat, Value);
	}
}
