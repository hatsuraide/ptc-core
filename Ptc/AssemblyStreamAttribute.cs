using System;

namespace Ptc;

[AttributeUsage(AttributeTargets.Assembly)]
public class AssemblyStreamAttribute : Attribute
{
	public readonly string Stream;

	public AssemblyStreamAttribute(string stream)
	{
		Stream = stream;
	}
}
