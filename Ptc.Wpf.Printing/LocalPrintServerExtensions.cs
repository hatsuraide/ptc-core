using System.Collections.Generic;
using System.Linq;
using System.Printing;

namespace Ptc.Wpf.Printing;

public static class LocalPrintServerExtensions
{
	public static IEnumerable<PrintQueue> GetLocalNonRedirectedPrintQueues(this LocalPrintServer server)
	{
		server = server ?? new LocalPrintServer();
		List<string> redirectedNames = (from queue in server.GetPrintQueues(new EnumeratedPrintQueueTypes[1] { EnumeratedPrintQueueTypes.TerminalServer })
			select queue.FullName).ToList();
		return from queue in server.GetPrintQueues(new EnumeratedPrintQueueTypes[1] { EnumeratedPrintQueueTypes.Local })
			where !redirectedNames.Contains(queue.FullName)
			select queue;
	}
}
