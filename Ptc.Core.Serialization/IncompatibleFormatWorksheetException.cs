using System;

namespace Ptc.Core.Serialization;

public class IncompatibleFormatWorksheetException : ApplicationException
{
	internal IncompatibleFormatWorksheetException()
		: base("This file is not compatible with your current version of Mathcad, because it is from a more recent version of Mathcad.")
	{
	}
}
