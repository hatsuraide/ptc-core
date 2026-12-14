using System;

namespace Ptc.ThirdParty;

[Flags]
public enum ArgumentType
{
	Required = 1,
	Unique = 2,
	Multiple = 4,
	AtMostOnce = 0,
	LastOccurenceWins = Multiple,
	MultipleUnique = Unique | Multiple
}
