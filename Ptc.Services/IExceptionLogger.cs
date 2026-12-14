using System;
using System.Collections.Generic;

namespace Ptc.Services;

public interface IExceptionLogger : IApplicationLogger, IService
{
	string LogException(Exception exception);

	string GetExceptionInfo(IEnumerable<Exception> exceptions);

	string LogExceptions(IEnumerable<Exception> exceptions);
}
