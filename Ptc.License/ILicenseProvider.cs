using System;

namespace Ptc.License;

public interface ILicenseProvider
{
	public enum LiAgentSuiteT
	{
		AGENT_SUITE_T_UNKNOWN = -1,
		AGENT_SUITE_T_DEFAULT,
		AGENT_SUITE_T_SAAS,
		AGENT_SUITE_T_ENGNBK
	}

	event Delegate1<LicenseCbArgs> DisplayLicenseMessage;

	void SetFastRefresh(bool fast);

	bool HasBorrows();

	DateTime? GetIssueDate();

	DateTime? GetExpirationDate();

	string GetHostId();

	string GetServiceContractNumber();

	bool HasLicense(LicenseSource licenseSource);

	bool BorrowLicense(DateTime borrowUntil, LicenseSource licenseSource);

	bool ReturnLicense();

	DateTime? BorrowExpirationDate();

	bool ReleaseLicense();

	bool RefreshLicense();

	bool IsAcademicLicense();

	bool IsHomeUseLicense();

	bool IsSubscriptionLicense();

	bool IsUsingReleaseFeature();

	byte[] GetEncryptionKey(EncryptorVersion encryptorVersion);

	byte[] GetEncryptionInitVector(EncryptorVersion encryptorVersion);

	int UpdateApplicationVariant();
}
