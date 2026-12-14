using System.Collections.Generic;
using Ptc.Core;

namespace Ptc;

public class TextStyleChangedHandler : ITextStyleChangedHandler
{
	public event Delegate1<ICollection<TextStyleData>> StyleChanged;

	public event Delegate1<TextFormat> StyleCreateRequest;

	public void UpdateStyle(ICollection<TextStyleData> textStyles)
	{
		StyleChanged?.Invoke(textStyles);
	}

	public void CreateNewStyle(TextFormat textFormat)
	{
		StyleCreateRequest?.Invoke(textFormat);
	}
}
