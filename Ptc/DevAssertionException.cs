using System;

namespace Ptc;

public class DevAssertionException : Exception
{
	public DevAssertionException(string message)
		: base(message)
	{
	}

	public DevAssertionException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
