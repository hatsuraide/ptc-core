using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Ptc.License;
using Ptc.Services;
using Ptc.VCard;
using Ptc.Wpf;
using Ptc.Xml;

namespace Ptc.QualityAgentManager;

public class QualityAgentManager : IQualityAgentManager
{
	private const string ProdDcuExe = "prod_dcu.exe";

	private readonly string _mathcadPrimeInstallPath;

	private IQualityAgentReportData _reportData;

	private readonly DateTime _startupTime;

	private readonly string _mathcadPrimeVersion;

	private readonly Task _computeCheckSumOperationState;

	private readonly Action _checkSumDelegate;

	private string _mathcadPrimeChecksum;

	private const string Dummy = "1234567890123456789012345678901234567890123456789012345678901234";

	private ILicenseManager LicenseManagerInstance => LicenseManager.Instance;

	public bool IsReportSendingEnabled { private get; set; }

	public QualityAgentManager(string mathcadPrimeInstallationPath)
	{
		_mathcadPrimeInstallPath = mathcadPrimeInstallationPath ?? string.Empty;
		_startupTime = DateTime.Now;
		_mathcadPrimeVersion = GetMathcadPrimeVersion();
		IsReportSendingEnabled = ApplicationVariant.IsEngNbPlus != true && ApplicationVariant.IsEngNb != true;
		_checkSumDelegate = ComputeCheckSum;
		_computeCheckSumOperationState = Task.Run(() =>
		{
			_checkSumDelegate();
		});
	}

	public bool SendReport()
	{
		if (!IsReportSendingEnabled)
		{
			return false;
		}
		return SendReportHelper();
	}

	public bool SendReport(out IQualityAgentReportData reportedData)
	{
		bool result = SendReportHelper();
		reportedData = _reportData;
		return result;
	}

	private bool SendReportHelper()
	{
		try
		{
			string prodDcuPath = GetProdDcuPath(_mathcadPrimeInstallPath);
			if (string.IsNullOrEmpty(prodDcuPath))
			{
				return false;
			}
			string commandLine = GetCommandLine();
			if (string.IsNullOrEmpty(commandLine))
			{
				return false;
			}
			return new Process
			{
				StartInfo = 
				{
					FileName = prodDcuPath,
					Arguments = commandLine,
					WindowStyle = ProcessWindowStyle.Hidden,
					UseShellExecute = false,
					CreateNoWindow = true
				}
			}.Start();
		}
		catch
		{
			return false;
		}
	}

	private string GetCommandLine()
	{
		string commandLine = string.Empty;
		ILicenseManager licenseManagerInstance = LicenseManagerInstance;
		if (licenseManagerInstance != null)
		{
			string domainName = IPGlobalProperties.GetIPGlobalProperties().DomainName;
			_reportData = new QualityAgentReportData(licenseManagerInstance.HostId, domainName, GetMathcadPrimeInstallationDate(), licenseManagerInstance.IssueDate, licenseManagerInstance.LicenseType, licenseManagerInstance.ServiceContractNumber, _startupTime, DateTime.Now, TimeZoneInfo.Local, GetMathcadPrimeChecksum(), _mathcadPrimeVersion, XmlWorksheetData.CurrentAppVersion, CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture, VCardFactory.GetInstance().Url, GetMathcadPrimeBitness());
			commandLine = " ";
			commandLine += "Mathcad_Prime";
			AddArgument(ref commandLine, "AlwaysSend");
			AddArgument(ref commandLine, "NoUserFilters");
			AddArgument(ref commandLine, "HideUserInfo");
			AddArgument(ref commandLine, "XML_NAME", "Mathcad_Prime");
			AddArgument(ref commandLine, "HostID", _reportData.HostID);
			AddArgument(ref commandLine, "Domain_Name", _reportData.DomainName);
			AddArgument(ref commandLine, "InstallationDate", _reportData.InstallationDate);
			AddArgument(ref commandLine, "LicenseDate", _reportData.LicenseDate);
			AddArgument(ref commandLine, "LicenseType", _reportData.LicenseType);
			AddArgument(ref commandLine, "SCN", _reportData.Scn);
			AddArgument(ref commandLine, "StartTime", _reportData.StartTime);
			AddArgument(ref commandLine, "EndTime", _reportData.EndTime);
			AddArgument(ref commandLine, "TimeZone", _reportData.TimeZone);
			AddArgument(ref commandLine, "Checksum", _reportData.Checksum);
			AddArgument(ref commandLine, "MathcadVersion", _reportData.MathcadVersion);
			AddArgument(ref commandLine, "Release", _reportData.MathcadReleaseVersion);
			AddArgument(ref commandLine, "CurrentCulture", _reportData.CurrentCulture);
			AddArgument(ref commandLine, "CurrentUICulture", _reportData.CurrentUICulture);
			AddArgument(ref commandLine, "InstallSource", _reportData.InstallSource);
			AddArgument(ref commandLine, "Bitness", _reportData.Bitness);
		}
		return commandLine;
	}

	private static void AddArgument(ref string commandLine, string name)
	{
		commandLine += $" -{name}";
	}

	private static void AddArgument(ref string commandLine, string name, string data)
	{
		commandLine += $" -{name} \"{data}\"";
	}

	private static string GetProdDcuPath(string mathcadPrimeInstallPath)
	{
		if (!string.IsNullOrEmpty(mathcadPrimeInstallPath))
		{
			return Path.Combine(mathcadPrimeInstallPath, "prod_dcu.exe");
		}
		return string.Empty;
	}

	private static string GetMathcadPrimeVersion()
	{
		return $"{WpfUtils.ApplicationName}".Replace(" ", "_");
	}

	private static string GetMathcadPrimeBitness()
	{
		string text = BuildArchitectureToBitnessConverter.Instance.Convert(XmlWorksheetData.Architecture, typeof(string), null, null).ToString();
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return string.Empty;
	}

	private static string GetMathcadPrimeInstallationDate()
	{
		return MsiHelper.GetProductInfo(MsiHelper.MathcadCurrentReleaseProductCode, MsiHelper.InstallProperty.InstallDate);
	}

	private string GetMathcadPrimeChecksum()
	{
		if (!_computeCheckSumOperationState.IsCompleted)
		{
			_computeCheckSumOperationState.Wait();
		}
		return _mathcadPrimeChecksum;
	}

	private void ComputeCheckSum()
	{
		if (!Directory.Exists(_mathcadPrimeInstallPath))
		{
			_mathcadPrimeChecksum = "1234567890123456789012345678901234567890123456789012345678901234";
			return;
		}
		try
		{
			byte[] array;
			using (HashAlgorithm hashAlgorithm = AppServiceRegistry.GetService<IHashAlgorithmProvider>().GetDisposableHash())
			{
				List<byte> list = new List<byte>();
				AddHashesForFileExt(list, hashAlgorithm, "*.exe");
				AddHashesForFileExt(list, hashAlgorithm, "*.dll");
				hashAlgorithm.Initialize();
				array = hashAlgorithm.ComputeHash(list.ToArray());
			}
			StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.Append(b.ToString("X2"));
			}
			_mathcadPrimeChecksum = stringBuilder.ToString();
		}
		catch
		{
			_mathcadPrimeChecksum = "1234567890123456789012345678901234567890123456789012345678901234";
		}
	}

	private void AddHashesForFileExt(List<byte> hashesList, HashAlgorithm hashAlgorithm, string filesFilter)
	{
		string[] files = Directory.GetFiles(_mathcadPrimeInstallPath, filesFilter);
		foreach (string path in files)
		{
			hashAlgorithm.Initialize();
			using FileStream inputStream = File.OpenRead(path);
			hashesList.AddRange(hashAlgorithm.ComputeHash(inputStream));
		}
	}
}
