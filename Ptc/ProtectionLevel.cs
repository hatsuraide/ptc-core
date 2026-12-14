using System;

namespace Ptc;

[Flags]
public enum ProtectionLevel
{
	None = 0,
	Activation = 1,
	Selection = 0x10,
	DisplayState = 0x100
}
