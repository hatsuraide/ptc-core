namespace Ptc.QualityAgentManager;

public interface IQualityAgentManager
{
	bool IsReportSendingEnabled { set; }

	bool SendReport();

	bool SendReport(out IQualityAgentReportData reportedData);
}
