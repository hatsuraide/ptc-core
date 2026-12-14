using System;

namespace Ptc.IO;

public class FileFormatBlockedByFreemiumException : ApplicationException
{
	public FileFormatBlockedByFreemiumException()
		: base("The file cannot be saved in Express version, since this format is a Premium feature of PTC Mathcad.")
	{
	}
}
