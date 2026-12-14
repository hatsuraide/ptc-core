using System.Windows;
using Ptc.Core;

namespace Ptc;

public class TextStyle : TextStyleBase
{
	public TextStyle(TextStyleData data, bool basedOnValues = true)
		: base(data, basedOnValues)
	{
	}

	public TextStyle(Style style)
		: base(style)
	{
	}

	public TextStyle(string key, TextFormat textFormat, bool reset = false)
		: base(textFormat, reset)
	{
		StyleKey = key ?? StyleKey;
	}

	public TextStyle(string name)
		: base(name)
	{
	}

	public TextStyle(string name, string key)
		: base(name, key)
	{
	}
}
