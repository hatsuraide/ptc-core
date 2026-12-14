namespace Ptc.Services;

public interface IApplicationLogger : IService
{
	string LogFolder { get; set; }

	string WriteToLog(string logType, string logContents);

	string GetListOfLoadedModulesData();

	string GetEnvironmentVariablesAndCommandLineArgumentsData();

	string GetLastApplicationLogPath();

	string GetApplicationStartTime();

	string GetMiscInfo();

	string GetSystemInfoIfAvailable();
}
