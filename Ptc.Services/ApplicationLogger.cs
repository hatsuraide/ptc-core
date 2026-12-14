using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Ptc.IO;
using Ptc.License;
using Ptc.Xml;

namespace Ptc.Services;

public class ApplicationLogger : IApplicationLogger, IService
{
	private static readonly string _defaultApplicationLogFolderPath;

	protected static readonly string _product;

	private static readonly IFileOperationsProvider _fileOperationsProvider;

	protected string _applicationLogFilePath;

	private const string DatePattern = "yyyyMMdd_HHmmss";

	private const string UnknownBuildId = "Unknown";

	private string _subProduct;

	private string _fullProductName = _product;

	private string _logFolder = _defaultApplicationLogFolderPath;

	public string SubProduct
	{
		get
		{
			return _subProduct;
		}
		set
		{
			_subProduct = value;
			FullProductName = (string.IsNullOrEmpty(value) ? _product : $"{_product}_{value}");
		}
	}

	protected string FullProductName
	{
		get
		{
			return _fullProductName;
		}
		private set
		{
			_fullProductName = (string.IsNullOrEmpty(value) ? _product : value);
		}
	}

	public string LogFolder
	{
		get
		{
			return _logFolder;
		}
		set
		{
			_logFolder = (string.IsNullOrEmpty(value) ? _defaultApplicationLogFolderPath : value);
		}
	}

	public bool IsConnected { get; set; }

	static ApplicationLogger()
	{
		string appConfigFolderPath = ((LicenseManager.Instance != null && ApplicationVariant.IsEngNbPlus == true) ? FileUtils.GetLocalConfigFolderPath() : FileUtils.GetCommonConfigFolderPath());
		_product = (Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly()).GetName().Name;
		_fileOperationsProvider = AppServiceRegistry.GetService<IFileOperationsProvider>() ?? new FileOperationsProvider();
		_defaultApplicationLogFolderPath = GetExceptionLogLocation(appConfigFolderPath);
	}

	public virtual string GetMiscInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string arg = XmlWorksheetData.BuildId ?? "Unknown";
		stringBuilder.AppendLine($"Build Number : {arg}");
		string value = $"System Culture : {CultureInfo.InstalledUICulture}; Current UI Culture : {Thread.CurrentThread.CurrentUICulture}";
		stringBuilder.AppendLine(value);
		stringBuilder.AppendLine($"Architecture: {XmlWorksheetData.Architecture}");
		return stringBuilder.ToString();
	}

	public string GetSystemInfoIfAvailable()
	{
		StringBuilder stringBuilder = new StringBuilder();
		Process process = Process.Start(new ProcessStartInfo("systeminfo.exe")
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		});
		string value;
		using (StreamReader streamReader = process.StandardOutput)
		{
			value = streamReader.ReadToEnd();
		}
		string items;
		using (StreamReader streamReader2 = process.StandardError)
		{
			items = streamReader2.ReadToEnd();
		}
		if (items.IsNullOrEmpty())
		{
			stringBuilder.AppendLine("Output of systeminfo.exe utility: ");
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}

	public string GetApplicationMemoryUsage()
	{
		return $"Memory in use : {(double)Process.GetCurrentProcess().PrivateMemorySize64 / Math.Pow(2.0, 20.0):0.##} MB total, {(double)GC.GetTotalMemory(forceFullCollection: false) / Math.Pow(2.0, 20.0):0.##} MB managed";
	}

	public string GetLastApplicationLogPath()
	{
		return _applicationLogFilePath;
	}

	public string GetApplicationStartTime()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = $"{FullProductName} started at:";
		Process processById = Process.GetProcessById(Process.GetCurrentProcess().Id);
		stringBuilder.AppendLine(value);
		stringBuilder.AppendLine(processById.StartTime.ToString("hh:mm:ss MM/dd/yyyy"));
		return stringBuilder.ToString();
	}

	public string WriteToLog(string logType, string logContents)
	{
		try
		{
			TextWriter textWriter = CreateApplicationLog(logType);
			try
			{
				new string[4]
				{
					GetMiscInfo(),
					logContents,
					GetApplicationStartTime(),
					GetEnvironmentVariablesAndCommandLineArgumentsData()
				}.Each((string data) =>
				{
					WriteToLog(data, textWriter);
				});
			}
			finally
			{
				if (textWriter != null)
				{
					((IDisposable)textWriter).Dispose();
				}
			}
		}
		catch (Exception)
		{
		}
		return _applicationLogFilePath;
	}

	public string GetEnvironmentVariablesAndCommandLineArgumentsData()
	{
		StringBuilder environmentData = new StringBuilder();
		string value = $"{FullProductName} was executed with following command line arguments:";
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		string value2 = $"Dump of system environment variables: ";
		IDictionary environmentVariables = Environment.GetEnvironmentVariables();
		if (commandLineArgs.Length > 1)
		{
			environmentData.AppendLine(value);
			commandLineArgs.Cast<string>().Each((string commandLineArgument) =>
			{
				environmentData.AppendLine(commandLineArgument);
			});
		}
		if (environmentVariables.Count > 0)
		{
			environmentData.AppendLine(value2);
			environmentVariables.Cast<DictionaryEntry>().Each((DictionaryEntry entry) =>
			{
				environmentData.AppendLine($"{entry.Key}={entry.Value}");
			});
		}
		return environmentData.ToString();
	}

	public string GetListOfLoadedModulesData()
	{
		StringBuilder loadedModulesData = new StringBuilder();
		string value = $"The following Modules were loaded by {FullProductName}:";
		string loadedModuleListFormat = string.Join(Environment.NewLine, "Module Name: {0}", "{1}", "Module Memory Size: {2}");
		ProcessModuleCollection modules = Process.GetProcessById(Process.GetCurrentProcess().Id).Modules;
		if (modules.Count > 0)
		{
			loadedModulesData.Append(value);
			modules.Cast<ProcessModule>().Each((ProcessModule module) =>
			{
				loadedModulesData.AppendLine(string.Format(loadedModuleListFormat, module.ModuleName, ReplaceMultiSpaceWithSingleSpace(module.FileVersionInfo.ToString().Replace(Environment.NewLine, "; ")), module.ModuleMemorySize));
			});
		}
		return loadedModulesData.ToString();
	}

	protected void WriteToLog(string msg, TextWriter textWriter)
	{
		if (!string.IsNullOrWhiteSpace(msg))
		{
			textWriter.WriteLine(msg);
			textWriter.WriteLine();
			textWriter.WriteLine();
		}
	}

	protected TextWriter CreateApplicationLog(string logType)
	{
		_applicationLogFilePath = Path.Combine(LogFolder, string.Format("{0}_{1}_{2}.log", FullProductName, logType, DateTime.Now.ToString("yyyyMMdd_HHmmss")));
		TextWriter fileWriter = _fileOperationsProvider.GetFileWriter(_applicationLogFilePath);
		string msg = $"File location : {_applicationLogFilePath}";
		WriteToLog(msg, fileWriter);
		return fileWriter;
	}

	private static string GetExceptionLogLocation(string appConfigFolderPath)
	{
		string text = Path.Combine(appConfigFolderPath, "Logs");
		if (!_fileOperationsProvider.DirectoryExists(text))
		{
			_fileOperationsProvider.CreateDirectory(text);
		}
		return text;
	}

	private static string ReplaceMultiSpaceWithSingleSpace(string stringToReplace)
	{
		return new Regex("\\s+").Replace(stringToReplace, " ");
	}
}
