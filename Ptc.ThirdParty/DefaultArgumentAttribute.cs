using System;

namespace Ptc.ThirdParty;

[AttributeUsage(AttributeTargets.Field)]
public class DefaultArgumentAttribute : ArgumentAttribute
{
	public DefaultArgumentAttribute(ArgumentType type)
		: base(type)
	{
	}
}
