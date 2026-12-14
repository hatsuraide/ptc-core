#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using JetBrains.Annotations;
using Ptc.License;
using Ptc.Properties;
using Ptc.Services;

namespace Ptc;

public static class DebugTools
{
	private enum AssertionOutput
	{
		UI,
		Exception,
		Log
	}

	[Flags]
	private enum AssertionModifiers
	{
		None = 0,
		DoNotThrow = 1
	}

	public const string DEBUG = "DEBUG";

	private static readonly object _loggingLockObj = null;

	private static List<string> _loggingData;

	private static DateTime? _lastLogTime;

	private static readonly Action<bool, string> _assertDelegate = (bool condition, string message) =>
	{
	};

	public static bool ReplaceAssertionWithException { get; set; }

	public static bool IsDebug => false;

	public static bool DebugVerificationsAllowed { get; private set; } = IsDebug;

	[Conditional("DEBUG")]
	public static void StartLogging(ref List<string> prevData)
	{
		if (_loggingLockObj == null)
		{
			return;
		}
		lock (_loggingLockObj)
		{
			prevData = _loggingData;
			_loggingData = new List<string>();
		}
	}

	[Conditional("DEBUG")]
	public static void StopLogging(ref List<string> prevData)
	{
		if (_loggingLockObj == null)
		{
			return;
		}
		lock (_loggingLockObj)
		{
			prevData = _loggingData;
			_loggingData = null;
		}
	}

	public static DateTime? LogData(string line)
	{
		return null;
	}

	[Conditional("DEBUG")]
	public static void LogData(string line, ref DateTime? refTime)
	{
		if (_loggingLockObj == null || _loggingData == null)
		{
			return;
		}
		lock (_loggingLockObj)
		{
			if (_loggingData != null)
			{
				DateTime now = DateTime.Now;
				if (!refTime.HasValue)
				{
					refTime = now;
				}
				else
				{
					line += $" ({(now - refTime.Value).TotalMilliseconds.Round()} ms elapsed)";
				}
				_loggingData.Add(now.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") + "\t" + (now - (_lastLogTime ?? now)).ToString("mm':'ss'.'fff") + "\t" + line);
				_lastLogTime = now;
			}
		}
	}

	public static TException AssertThrows<TException>(Action action) where TException : Exception
	{
		try
		{
			action();
		}
		catch (TException result)
		{
			return result;
		}
		FailAssertion("Expected exception was not thrown");
		return null;
	}

	[AssertionMethod]
	public static void FailAssertion(Exception ex)
	{
		FailAssertion(1, AssertionModifiers.None, "{0}", ex);
	}

	[AssertionMethod]
	public static void FailAssertionDoNotThrow(Exception ex)
	{
		FailAssertion(1, AssertionModifiers.DoNotThrow, "{0}", ex);
	}

	[AssertionMethod]
	[StringFormatMethod("message")]
	public static void FailAssertion(string message = null, params object[] messageArgs)
	{
		FailAssertion(1, AssertionModifiers.None, message, messageArgs);
	}

	[AssertionMethod]
	[StringFormatMethod("message")]
	public static void FailAssertionDoNotThrow(string message = null, params object[] messageArgs)
	{
		FailAssertion(1, AssertionModifiers.DoNotThrow, message, messageArgs);
	}

	[AssertionMethod]
	[StringFormatMethod("message")]
	private static void FailAssertion(int framesToSkip, AssertionModifiers modifiers, string message = null, params object[] messageArgs)
	{
		DevAssert(condition: false, framesToSkip + 1, modifiers, message, messageArgs);
	}

	[AssertionMethod]
	[StringFormatMethod("message")]
	public static AssertionResult DevAssert([AssertionCondition(AssertionConditionType.IS_TRUE)] bool condition, string message = null, params object[] messageArgs)
	{
		return DevAssert(condition, 1, AssertionModifiers.None, message, messageArgs);
	}

	private static AssertionResult DevAssert(bool condition, int framesToSkip, AssertionModifiers modifiers, string message = null, params object[] messageArgs)
	{
		AssertionOutput assertionOutput = (ReplaceAssertionWithException ? ((!modifiers.HasFlag(AssertionModifiers.DoNotThrow)) ? AssertionOutput.Exception : AssertionOutput.Log) : AssertionOutput.UI);
		if (condition)
		{
			return AssertionResult.PassedResult;
		}
		string text;
		if (string.IsNullOrEmpty(message))
		{
			text = null;
		}
		else
		{
			text = (messageArgs.IsNullOrEmpty() ? message : string.Format(message, messageArgs));
		}
		StackTrace stackTrace = new StackTrace(framesToSkip, fNeedFileInfo: true);
		string logContents = (string.IsNullOrEmpty(text) ? string.Empty : (text + Environment.NewLine)) + $"Assertion output: {assertionOutput}" + Environment.NewLine + stackTrace;
		if ((IsDebug || Settings.Default.CreateAssertionLogs) && NotCalledFromApplicationLogger(stackTrace))
		{
			new ApplicationLogger().WriteToLog("Assertion", logContents);
		}
		switch (assertionOutput)
		{
		case AssertionOutput.UI:
		{
			ILicenseManager instance = LicenseManager.Instance;
			if (instance != null && !instance.IsUsingReleaseFeature() && instance.LicenseSourceInfo.Type == LicenseUriType.FilePath)
			{
			}
			break;
		}
		case AssertionOutput.Exception:
		{
			StackFrame frame = stackTrace.GetFrame(1);
			logContents = $"Assertion in method: {frame.GetMethod().DeclaringType}.{frame.GetMethod().Name}, file: {frame.GetFileName()}, line: {frame.GetFileLineNumber()}" + Environment.NewLine + text;
			throw new DevAssertionException(logContents);
		}
		default:
			Console.WriteLine("DebugTools.DevAssert: unsupported output type '{0}'", assertionOutput);
			break;
		case AssertionOutput.Log:
			break;
		}
		return AssertionResult.FailedResult;
	}

	[Conditional("DEBUG")]
	private static void ReportAssertionFailureOnAnotherThread(string formattedMessageWithStack)
	{
		_assertDelegate(arg1: false, formattedMessageWithStack);
	}

	private static bool NotCalledFromApplicationLogger(StackTrace stackTrace)
	{
		IEnumerable<StackFrame> frames = stackTrace.GetFrames();
		if (frames == null || frames.Count() <= 0)
		{
			return true;
		}
		Type applicationLoggerType = typeof(IApplicationLogger);
		return !frames.Any((StackFrame frame) => applicationLoggerType.IsAssignableFrom(frame.GetMethod().DeclaringType));
	}

	public static AssertionResult LogAssert(bool value, string message = null)
	{
		if (!value)
		{
			LogError(message ?? "Assertion Failed");
		}
		return AssertionResult.Get(value);
	}

	public static void LogError([NotNull] string message)
	{
		Trace.TraceWarning(message);
	}

	public static void LogMessage([NotNull] string message)
	{
		LogError(message);
	}

	public static void AttemptEnablingDebugVerifications(bool value)
	{
		DebugVerificationsAllowed = value && (IsDebug || ReplaceAssertionWithException);
	}

	[AssertionMethod]
	public static AssertionResult AssertNotNull([AssertionCondition(AssertionConditionType.IS_NOT_NULL)] object objectToCheck, string message = null, params object[] messageArgs)
	{
		return DevAssert(objectToCheck != null, 1, AssertionModifiers.None, message, messageArgs);
	}

	[AssertionMethod]
	public static AssertionResult AssertNotNullDoNotThrow([AssertionCondition(AssertionConditionType.IS_NOT_NULL)] object objectToCheck, string message = null, params object[] messageArgs)
	{
		return DevAssert(objectToCheck != null, 1, AssertionModifiers.DoNotThrow, message, messageArgs);
	}
}
