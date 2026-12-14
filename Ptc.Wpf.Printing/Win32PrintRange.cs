using System;

namespace Ptc.Wpf.Printing;

[Serializable]
public enum Win32PrintRange : uint
{
	AllPages = 0u,
	CurrentPage = 4194304u,
	Selection = 1u,
	SomePages = 2u
}
