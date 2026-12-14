using System;
using System.Reflection;

namespace Ptc.Core.Mcp;

/// <summary>
/// Bridge from the in-process MCP server to Mathcad's own automation subject.
///
/// MathcadPrime.dll registers the COM class factory with
/// <c>Spirit.MathcadPrimeComServerManager.Instance</c> at startup and the
/// factory wraps a public <c>Spirit.CMathcadPrimeApplication</c> in
/// <c>Ptc.MathcadPrime.Automation.Application</c>.  We wait for the manager's
/// shell-ready flag and then construct the same real subject directly.
/// Worksheet objects come from <c>CMathcadPrimeApplication.Worksheets.Item(i)</c>
/// and are the same <c>Spirit.CMathcadPrimeWorksheet</c> objects the COM server
/// hands out.  All subject methods marshal to the WPF dispatcher through
/// <c>MathcadPrimeComServerManager.InvokeDelegate</c>.
/// </summary>
internal static class McpHost
{
	public const int ToolTimeoutMs = 15000;

	private static readonly object Sync = new object();

	private static Assembly _mathcadAssembly;

	private static Type _managerType;

	private static Type _appType;

	private static object _app;

	private static volatile bool _shellReady;

	public static bool IsShellReady()
	{
		if (_shellReady)
		{
			return true;
		}
		try
		{
			if (!EnsureTypes())
			{
				return false;
			}
			object manager = GetManager();
			if (manager == null)
			{
				return false;
			}
			// App.ShowWindowAndInitializeComServer sets this static flag after the
			// main window is shown and the start page has been opened.  Read the
			// field rather than IsInitialized() so the poll stays off the WPF
			// dispatcher thread until the shell is actually ready.
			FieldInfo readyField = _managerType.GetField("_isComServerReady", BindingFlags.NonPublic | BindingFlags.Static);
			if (readyField == null || !(readyField.GetValue(null) is bool ready) || !ready)
			{
				return false;
			}
			_shellReady = true;
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static object App()
	{
		lock (Sync)
		{
			if (_app != null)
			{
				return _app;
			}
			if (!EnsureTypes())
			{
				throw new McpToolException("MathcadPrime.dll is not loaded");
			}
			_app = Activator.CreateInstance(_appType);
			return _app;
		}
	}

	private static bool EnsureTypes()
	{
		if (_appType != null && _managerType != null)
		{
			return true;
		}
		if (_mathcadAssembly == null)
		{
			foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				if (string.Equals(assembly.GetName().Name, "MathcadPrime", StringComparison.OrdinalIgnoreCase))
				{
					_mathcadAssembly = assembly;
					break;
				}
			}
			if (_mathcadAssembly == null)
			{
				_mathcadAssembly = Assembly.Load("MathcadPrime");
			}
		}
		_managerType ??= _mathcadAssembly.GetType("Spirit.MathcadPrimeComServerManager", throwOnError: false);
		_appType ??= _mathcadAssembly.GetType("Spirit.CMathcadPrimeApplication", throwOnError: false);
		return _managerType != null && _appType != null;
	}

	private static object GetManager()
	{
		PropertyInfo instance = _managerType.GetProperty("Instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
		return instance?.GetValue(null);
	}
}
