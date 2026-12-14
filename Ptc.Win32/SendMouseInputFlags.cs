using System;

namespace Ptc.Win32;

[Flags]
public enum SendMouseInputFlags
{
	Move = 1,
	LeftDown = 2,
	LeftUp = 4,
	RightDown = 8,
	RightUp = 0x10,
	MiddleDown = 0x20,
	MiddleUp = 0x40,
	XDown = 0x80,
	XUp = 0x100,
	Wheel = 0x800,
	Absolute = 0x8000,
	VirtualDesk = 0x4000
}
