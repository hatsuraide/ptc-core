using System;
using System.Runtime.InteropServices;

namespace Ptc.PersistentData;

[ComImport]
[Guid("0000010c-0000-0000-c000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IPersist
{
	Guid GetClassID();
}
