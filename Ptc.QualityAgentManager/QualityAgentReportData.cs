using System;
using System.Globalization;
using Ptc.License;

namespace Ptc.QualityAgentManager;

public struct QualityAgentReportData : IQualityAgentReportData
{
	private const string DateTimeReportFormat = "R";

	private readonly DateTime? _licenseIssueDate;

	private readonly LicenseType _licenseType;

	private readonly DateTime _startTime;

	private readonly DateTime _endTime;

	private readonly TimeZoneInfo _timeZone;

	private readonly Version _mathcadReleaseVersion;

	private readonly CultureInfo _currentCulture;

	private readonly CultureInfo _currentUiCulture;

	public string HostID { get; private set; }

	public string DomainName { get; private set; }

	public string InstallationDate { get; private set; }

	public string LicenseDate
	{
		get
		{
			if (!(_licenseIssueDate is DateTime))
			{
				return string.Empty;
			}
			return _licenseIssueDate.Value.ToString("R");
		}
	}

	public string LicenseType => _licenseType.ToString();

	public string Scn { get; private set; }

	public string StartTime => _startTime.ToString("R");

	public string EndTime => _endTime.ToString("R");

	public string TimeZone
	{
		get
		{
			if (_timeZone == null)
			{
				return string.Empty;
			}
			return _timeZone.ToString();
		}
	}

	public string Checksum { get; private set; }

	public string MathcadVersion { get; private set; }

	public string MathcadReleaseVersion => _mathcadReleaseVersion.ToString(2);

	public string CurrentCulture
	{
		get
		{
			if (_currentCulture == null)
			{
				return string.Empty;
			}
			return _currentCulture.ToString();
		}
	}

	public string CurrentUICulture
	{
		get
		{
			if (_currentUiCulture == null)
			{
				return string.Empty;
			}
			return _currentUiCulture.ToString();
		}
	}

	public string InstallSource { get; private set; }

	public string Bitness { get; private set; }

	public QualityAgentReportData(string hostId, string domainName, string installationDate, DateTime? licenseIssueDate, LicenseType licenseType, string scn, DateTime startTime, DateTime endTime, TimeZoneInfo timeZone, string md5Checksum, string mathcadVersion, Version mathcadReleaseVersion, CultureInfo currentCulture, CultureInfo currentUiCulture, string installSource, string bitness)
	{
		this = default;
		HostID = hostId;
		DomainName = domainName;
		InstallationDate = installationDate;
		_licenseIssueDate = licenseIssueDate;
		_licenseType = licenseType;
		Scn = scn;
		_startTime = startTime;
		_endTime = endTime;
		_timeZone = timeZone;
		Checksum = md5Checksum;
		MathcadVersion = mathcadVersion;
		_mathcadReleaseVersion = mathcadReleaseVersion;
		_currentCulture = currentCulture;
		_currentUiCulture = currentUiCulture;
		InstallSource = installSource;
		Bitness = bitness;
	}
}
