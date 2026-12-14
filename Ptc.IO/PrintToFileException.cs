using System;

namespace Ptc.IO;

public class PrintToFileException : ApplicationException
{
	public readonly PrintFileErrorCode ErrorCode;

	public readonly object[] MessageArgs;

	public PrintToFileException(string message, Exception innerException, PrintFileErrorCode errorCode, params object[] messageMessageArgs)
		: base(message, innerException)
	{
		ErrorCode = errorCode;
		MessageArgs = messageMessageArgs ?? new object[0];
	}
}
