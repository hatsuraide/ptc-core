using System.IO;

namespace Ptc.IO;

public class FileIsUsedByAnotherProcessException : IOException
{
	public FileIsUsedByAnotherProcessException(IOException innerException)
		: base("File Is Used By Another Process", innerException)
	{
	}
}
