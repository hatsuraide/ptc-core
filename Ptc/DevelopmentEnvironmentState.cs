using System;
using System.Collections.Generic;

namespace Ptc;

public static class DevelopmentEnvironmentState
{
	public const string EnableRtEnvValue = "true";

	private static readonly Dictionary<string, bool> RtStateCache = new Dictionary<string, bool>();

	public static readonly Dictionary<string, Func<bool>> RtNameToWrapperFuncMap = new Dictionary<string, Func<bool>>();

	public static List<string> FelinesRtEnvs { get; set; }

	public static bool CheckRtEnvState(string env)
	{
		try
		{
			string environmentVariable = Environment.GetEnvironmentVariable(env, EnvironmentVariableTarget.Process);
			return !string.IsNullOrEmpty(environmentVariable) && environmentVariable.Equals("true", StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
		}
		return false;
	}

	public static bool CheckRtEnvStateCached(string env)
	{
		if (!RtStateCache.ContainsKey(env))
		{
			RtStateCache[env] = CheckRtEnvState(env);
		}
		return RtStateCache[env];
	}

	public static void ClearRtStateCache()
	{
		RtStateCache.Clear();
	}

	public static void EnableRtInCache(string env)
	{
		RtStateCache[env] = true;
	}
}
