using System.Collections.Generic;
using Ptc.Core;

namespace Ptc;

public interface ITextStyleChangedHandler
{
	event Delegate1<ICollection<TextStyleData>> StyleChanged;

	event Delegate1<TextFormat> StyleCreateRequest;

	void UpdateStyle(ICollection<TextStyleData> textStyles);

	void CreateNewStyle(TextFormat textFormat);
}
