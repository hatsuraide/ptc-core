using System;

namespace Ptc;

[AttributeUsage(AttributeTargets.Assembly)]
public class AssemblyBuildIdAttribute : Attribute
{
	public readonly string BuildId;

	public AssemblyBuildIdAttribute(string buildId)
	{
		BuildId = buildId;
	}
}
