using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Ptc.IO;
using Ptc.Properties;
using Ptc.Services;
using Ptc.Wpf;

namespace Ptc.License;

public sealed class LicenseManager : INotifyPropertyChanged, ILicenseManager
{
	public static class PropertyNames
	{
		public const string HasValidLicense = "HasValidLicense";

		public const string DaysLeft = "DaysLeft";

		public const string LicenseType = "LicenseType";

		public const string IssueDate = "IssueDate";

		public const string ExpirationDate = "ExpirationDate";

		public const string HostId = "HostId";

		public const string ProductCode = "ProductCode";

		public const string SalesOrderNumber = "SalesOrderNumber";

		public const string CustomerNumber = "CustomerNumber";

		public const string ServiceContractNumber = "ServiceContractNumber";

		public const string IsEngNbPlus = "IsEngNbPlus";

		public const string IsEngNb = "IsEngNb";

		public const string IsEngNotebookLostConnection = "IsEngNotebookLostConnection";

		public const string LicenseMessageText = "LicenseMessageText";

		public const string LicenseBorrowStatus = "LicenseBorrowStatus";

		public const string BorrowedUntil = "BorrowedUntil";
	}

	private const string ENG_NB_VARIANT_ENV = "ENG_NB_VARIANT";

	private const int MaxNumMessages = 30;

	private const int DefaultLicenseRefreshInterval = 3600000;

	private static LicenseManager _instance;

	private ILicenseProvider _provider;

	private int _licenseRefreshInterval = 3600000;

	private readonly Dispatcher _uiThreadDispatcher;

	private Timer _refreshTimer;

	private string _licenseMessageText = string.Empty;

	private readonly List<string> _licenseMessages = new List<string>();

	private readonly ResourceDictionary _licenseMessageDictionary;

	private bool? _hasValidLicense;

	private LicenseType _licenseType;

	private DateTime? _issueDate;

	private DateTime? _expirationDate;

	private string _hostId;

	private readonly LicenseSource _licenseSource;

	private LicenseBorrowStatus _licenseBorrowStatus;

	private DateTime? _borrowedUntil;

	private bool _isEducationalLicense;

	private bool _isUsingReleaseFeature;

	private string _productCode;

	private string _salesOrderNumber;

	private string _customerNumber;

	private string _serviceContractNumber;

	private bool _isEngNbPlus;

	private bool _isEngNb;

	private bool _isEngNotebookLostConnection;

	private static readonly char[] semicolon = new char[1] { ';' };

	private static readonly Regex validServerPortRegex = new Regex("\\d{4}@[^;@]+$", RegexOptions.CultureInvariant);

	private static readonly TimeSpan _oneMonth = new TimeSpan(31, 0, 0, 0);

	private readonly WeakMultiCastDelegate<PropertyChangedEventHandler> _propertyChanged = new WeakMultiCastDelegate<PropertyChangedEventHandler>();

	private readonly WeakMultiCastDelegate<EventHandler> _licenseTypeChanged = new WeakMultiCastDelegate<EventHandler>();

	public static ILicenseManager Instance => _instance;

	public bool HasValidLicense
	{
		get
		{
			LicenseType? iniType = LicenseIni.Read();
			if (iniType.HasValue)
			{
				return iniType.Value != LicenseType.NoLicense;
			}
			return true;
		}
		private set
		{
			if (!_hasValidLicense.HasValue || _hasValidLicense != true)
			{
				_hasValidLicense = true;
				FirePropertyChanged("HasValidLicense");
				FireLicenseStatusChanged();
			}
			if (HasValidLicense && DebugTools.AssertNotNull(_provider, null).Passed)
			{
				UpdateLicenseBorrowStatus();
				UpdateIssueDate();
				UpdateExpirationDate();
				UpdateIsEducationalLicense();
				UpdateProductCodeAndDerivedValues();
				UpdateServiceContractNumber();
			}
			UpdateHostId();
			LicenseType = DetermineLicenseType(HasValidLicense);
		}
	}

	public int LicenseRefreshInterval
	{
		get
		{
			return _licenseRefreshInterval;
		}
		set
		{
			if (value <= 0)
			{
				_licenseRefreshInterval = 3600000;
				_provider.SetFastRefresh(fast: false);
			}
			else
			{
				_licenseRefreshInterval = value * 1000;
				_provider.SetFastRefresh(fast: true);
			}
			ApplyLicenseRefreshInterval();
		}
	}

	public LicenseType LicenseType
	{
		get
		{
			return _licenseType;
		}
		private set
		{
			if (_licenseType != value)
			{
				_licenseType = value;
				FirePropertyChanged("LicenseType");
				OnLicenseTypeChanged(EventArgs.Empty);
			}
		}
	}

	public DateTime? IssueDate
	{
		get
		{
			return _issueDate;
		}
		private set
		{
			if (_issueDate != value)
			{
				_issueDate = value;
				FirePropertyChanged("IssueDate");
			}
		}
	}

	public DateTime? ExpirationDate
	{
		get
		{
			return _expirationDate;
		}
		private set
		{
			if (_expirationDate != value)
			{
				_expirationDate = value;
				FirePropertyChanged("ExpirationDate");
				FirePropertyChanged("DaysLeft");
			}
		}
	}

	public int? DaysLeft
	{
		get
		{
			if (!ExpirationDate.HasValue)
			{
				return null;
			}
			return (ExpirationDate.Value - DateTime.Now).Days;
		}
	}

	public string HostId
	{
		get
		{
			return _hostId;
		}
		private set
		{
			if (_hostId != value)
			{
				_hostId = value;
				FirePropertyChanged("HostId");
			}
		}
	}

	public string ProductCode
	{
		get
		{
			return _productCode;
		}
		private set
		{
			if (_productCode != value)
			{
				_productCode = value;
				FirePropertyChanged("ProductCode");
			}
		}
	}

	public string SalesOrderNumber
	{
		get
		{
			return _salesOrderNumber;
		}
		private set
		{
			if (_salesOrderNumber != value)
			{
				_salesOrderNumber = value;
				FirePropertyChanged("SalesOrderNumber");
			}
		}
	}

	public string CustomerNumber
	{
		get
		{
			return _customerNumber;
		}
		private set
		{
			if (_customerNumber != value)
			{
				_customerNumber = value;
				FirePropertyChanged("CustomerNumber");
			}
		}
	}

	public string ServiceContractNumber
	{
		get
		{
			return _serviceContractNumber;
		}
		private set
		{
			if (_serviceContractNumber != value)
			{
				_serviceContractNumber = value;
				FirePropertyChanged("ServiceContractNumber");
			}
		}
	}

	public bool IsEngNbPlus
	{
		get
		{
			return _isEngNbPlus;
		}
		private set
		{
			if (_isEngNbPlus != value)
			{
				_isEngNbPlus = value;
				FirePropertyChanged("IsEngNbPlus");
			}
		}
	}

	public bool IsNeededDisableLicenseTab
	{
		get
		{
			if (ApplicationVariant.IsEngNb != true)
			{
				return ApplicationVariant.IsEngNbPlus == true;
			}
			return true;
		}
	}

	public bool IsEngNb
	{
		get
		{
			return _isEngNb;
		}
		private set
		{
			if (_isEngNb != value)
			{
				_isEngNb = value;
				FirePropertyChanged("IsEngNb");
			}
		}
	}

	public bool IsEngNotebookLostConnection
	{
		get
		{
			return _isEngNotebookLostConnection;
		}
		private set
		{
			if (_isEngNotebookLostConnection != value)
			{
				_isEngNotebookLostConnection = value;
				FireEngNotebookConnectionStatusChanged();
			}
		}
	}

	public LicenseSource LicenseSourceInfo => _licenseSource;

	public string LicenseMessageText
	{
		get
		{
			return _licenseMessageText;
		}
		private set
		{
			if (value != _licenseMessageText)
			{
				_licenseMessageText = value;
				FirePropertyChanged("LicenseMessageText");
			}
		}
	}

	public LicenseBorrowStatus LicenseBorrowStatus
	{
		get
		{
			return _licenseBorrowStatus;
		}
		private set
		{
			if (_licenseBorrowStatus != value)
			{
				_licenseBorrowStatus = value;
				FirePropertyChanged("LicenseBorrowStatus");
			}
			UpdateBorrowedUntil(value);
		}
	}

	public DateTime? BorrowedUntil
	{
		get
		{
			return _borrowedUntil;
		}
		private set
		{
			if (_borrowedUntil != value)
			{
				_borrowedUntil = value;
				FirePropertyChanged("BorrowedUntil");
			}
		}
	}

	public bool IsEducationalLicense
	{
		get
		{
			return _isEducationalLicense;
		}
		private set
		{
			if (_isEducationalLicense != value)
			{
				_isEducationalLicense = value;
				FirePropertyChanged("IsEducationalLicense");
			}
		}
	}

	public event Action LicenseStatusChanged;

	public event Action EngNotebookConnectionStatusChanged;

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			_propertyChanged.Combine(value);
		}
		remove
		{
			_propertyChanged.Remove(value);
		}
	}

	public event EventHandler LicenseTypeChanged
	{
		add
		{
			_licenseTypeChanged.Combine(value);
		}
		remove
		{
			_licenseTypeChanged.Remove(value);
		}
	}

	public static void CreateInstance(ILicenseProvider provider, ResourceDictionary licenseMessageDictionary)
	{
		_instance = new LicenseManager(provider, licenseMessageDictionary);
	}

	private LicenseManager(ILicenseProvider provider, ResourceDictionary licenseMessageDictionary)
	{
		_licenseMessageDictionary = licenseMessageDictionary;
		_provider = provider;
		_provider.DisplayLicenseMessage += OnDisplayLicenseMessage;
		_isUsingReleaseFeature = _provider.IsUsingReleaseFeature();
		_uiThreadDispatcher = Dispatcher.CurrentDispatcher;
		_licenseSource = new LicenseSource();
	}

	public bool IsUsingReleaseFeature()
	{
		return _isUsingReleaseFeature;
	}

	private bool HasBorrows()
	{
		return _provider.HasBorrows();
	}

	private void UpdateIssueDate()
	{
		IssueDate = _provider.GetIssueDate();
	}

	private void UpdateExpirationDate()
	{
		ExpirationDate = _provider.GetExpirationDate();
	}

	private void UpdateHostId()
	{
		HostId = _provider?.GetHostId();
	}

	private void UpdateServiceContractNumber()
	{
		ServiceContractNumber = _provider.GetServiceContractNumber();
	}

	private void UpdateIsEducationalLicense()
	{
		LicenseType? iniType = LicenseIni.Read();
		if (iniType.HasValue)
		{
			LicenseType value = iniType.Value;
			IsEducationalLicense = value == LicenseType.Education || value == LicenseType.EducationSub || value == LicenseType.EducationTerm;
			return;
		}
		IsEducationalLicense = _provider.IsAcademicLicense();
	}

	private void UpdateProductCodeAndDerivedValues()
	{
		ProductCode productCode;
		if (LicenseSourceInfo.Type == LicenseUriType.FilePath)
		{
			try
			{
				string filePath = LicenseSourceInfo.FilePath;
				string text = (File.Exists(filePath) ? LicenseConfigProvider.GetProductCode(GetLicenseHashCodesFromFile(filePath)) : null);
				productCode = (text.IsNullOrEmpty() ? null : new ProductCode
				{
					Code = text
				});
			}
			catch (Exception ex)
			{
				productCode = null;
				DebugTools.FailAssertion(ex.Message);
			}
		}
		else
		{
			productCode = null;
		}
		string productCode2 = null;
		string customerNumber = null;
		string salesOrderNumber = null;
		if (productCode != null && DebugTools.DevAssert(productCode.IsValid, null).Passed)
		{
			productCode2 = productCode.ToString();
			salesOrderNumber = productCode.SON;
			customerNumber = productCode.CustomerNumber;
		}
		ProductCode = productCode2;
		SalesOrderNumber = salesOrderNumber;
		CustomerNumber = customerNumber;
	}

	public void UpdateApplicationVariant()
	{
		int num = _provider.UpdateApplicationVariant();
		IsEngNbPlus = num == 1;
		IsEngNb = num == 2;
		ApplicationVariant.CreateInstance();
	}

	public static IList<string> GetLicenseHashCodesFromText(string licenseText)
	{
		if (licenseText.IsNullOrEmpty())
		{
			return null;
		}
		MatchCollection matchCollection = Regex.Matches(licenseText, "\\bSIGN2=\"([\\w\\s\\\\]+)\"", RegexOptions.IgnoreCase | RegexOptions.Multiline);
		int count = matchCollection.Count;
		List<string> list;
		if (count == 0)
		{
			list = null;
		}
		else
		{
			list = new List<string>(count);
			for (int i = 0; i < count; i++)
			{
				Match match = matchCollection[i];
				if (DebugTools.DevAssert(match.Success, null).Passed)
				{
					string flatHash = Regex.Replace(match.Groups[1].Value.Replace("\\", string.Empty), "\\s+", " ", RegexOptions.Multiline);
					if (!string.IsNullOrWhiteSpace(flatHash) && !list.Any((string code) => LicenseConfigProvider.HashCodesEqual(code, flatHash)))
					{
						list.Add(flatHash);
					}
				}
			}
		}
		return list;
	}

	public static IList<string> GetLicenseHashCodesFromFile(string filePath)
	{
		try
		{
			return File.Exists(filePath) ? GetLicenseHashCodesFromText(File.ReadAllText(filePath)) : null;
		}
		catch (Exception ex)
		{
			DebugTools.FailAssertion(ex.Message);
			return null;
		}
	}

	private void UpdateBorrowedUntil(LicenseBorrowStatus borrowStatus)
	{
		BorrowedUntil = ((borrowStatus == LicenseBorrowStatus.Borrowed) ? _provider.BorrowExpirationDate() : ((DateTime?)null));
	}

	private void FireLicenseStatusChanged()
	{
		LicenseStatusChanged?.Invoke();
	}

	public void FireEngNotebookConnectionStatusChanged()
	{
		EngNotebookConnectionStatusChanged?.Invoke();
	}

	[HandleProcessCorruptedStateExceptions]
	private bool IsValidLicense()
	{
		bool flag;
		try
		{
			flag = _provider.HasLicense(_licenseSource);
			if (!flag)
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			DebugTools.DevAssert(ex is AccessViolationException, "Exception of unknown type occured in license validation.");
			OnDisplayLicenseMessage(new LicenseCbArgs(LicenseMessageName.LicenseRequestFailedE, null, null));
			return false;
		}
		return flag;
	}

	private static bool IsValidFileName(string fileName)
	{
		return !string.IsNullOrEmpty(fileName);
	}

	private void ClearLicenseProperties(bool keepLicenseLocation = false)
	{
		_licenseMessages.Clear();
		HasValidLicense = false;
		LicenseType = LicenseType.NoLicense;
		IssueDate = null;
		ExpirationDate = null;
		LicenseBorrowStatus = LicenseBorrowStatus.CannotBorrow;
		BorrowedUntil = null;
		ProductCode = null;
		ServiceContractNumber = null;
		CustomerNumber = null;
		SalesOrderNumber = null;
		IsEducationalLicense = false;
		if (!keepLicenseLocation)
		{
			_licenseSource.Clear();
		}
	}

	public bool SetLicenseFile(string fileName)
	{
		LicenseMessageName messageName = LicenseMessageName.ApplyInvalidInputE;
		bool flag = IsValidFileName(fileName);
		if (flag && !File.Exists(fileName))
		{
			flag = false;
			messageName = LicenseMessageName.LicenseFileNotFoundE;
		}
		if (flag)
		{
			ClearLicenseProperties();
			_licenseSource.FilePath = fileName;
			UpdateLicenseStatus();
		}
		else
		{
			OnDisplayLicenseMessage(new LicenseCbArgs(messageName, null, null));
		}
		return flag;
	}

	public bool SetLicenseSourceList(string licenseSourceList)
	{
		if (!string.IsNullOrWhiteSpace(licenseSourceList))
		{
			licenseSourceList = licenseSourceList.Trim();
			if (licenseSourceList.Split(semicolon, StringSplitOptions.RemoveEmptyEntries).All((string source) => validServerPortRegex.IsMatch(source) || File.Exists(source)))
			{
				ClearLicenseProperties();
				_licenseSource.SourceList = licenseSourceList;
				UpdateLicenseStatus();
				return true;
			}
		}
		OnDisplayLicenseMessage(new LicenseCbArgs(LicenseMessageName.ApplyInvalidInputE, null, null));
		return false;
	}

	public bool SetEnterpriseLicenseServer(string host, uint port)
	{
		if (string.IsNullOrEmpty(host) || port == 0)
		{
			OnDisplayLicenseMessage(new LicenseCbArgs(LicenseMessageName.ApplyInvalidInputE, null, null));
			return false;
		}
		ClearLicenseProperties();
		_licenseSource.Host = host;
		_licenseSource.Port = port;
		UpdateLicenseStatus();
		return true;
	}

	public void SetNoLicense()
	{
		ClearLicenseProperties();
		UpdateLicenseStatus();
	}

	private LicenseType DetermineLicenseType(bool hasValidLicense)
	{
		LicenseType? iniType = LicenseIni.Read();
		if (iniType.HasValue)
		{
			return iniType.Value;
		}
		if (!hasValidLicense)
		{
			return LicenseType.NoLicense;
		}
		if (_provider == null)
		{
			return LicenseType.Commercial;
		}
		bool flag = !ExpirationDate.HasValue;
		bool flag2 = _provider.IsHomeUseLicense();
		if (_provider.IsSubscriptionLicense())
		{
			return IsEducationalLicense ? LicenseType.EducationSub : LicenseType.CommercialSub;
		}
		if (flag2)
		{
			return IsEducationalLicense ? LicenseType.EducationTerm : LicenseType.CommercialTerm;
		}
		if (flag)
		{
			return IsEducationalLicense ? LicenseType.Education : LicenseType.Commercial;
		}
		DateTime? expirationDate = ExpirationDate;
		DateTime? issueDate = IssueDate;
		if ((expirationDate.HasValue & issueDate.HasValue) && expirationDate.GetValueOrDefault() >= issueDate.GetValueOrDefault() && ExpirationDate - IssueDate <= _oneMonth)
		{
			return LicenseType.Trial;
		}
		DebugTools.FailAssertion("IssueDate: {0}, ExpirationDate: {1}, isAcademic: {2}", IssueDate, ExpirationDate, IsEducationalLicense);
		return IsEducationalLicense ? LicenseType.EducationTerm : LicenseType.CommercialTerm;
	}

	private void UpdateLicenseBorrowStatus()
	{
		LicenseBorrowStatus licenseBorrowStatus = LicenseBorrowStatus.CannotBorrow;
		if (HasBorrows())
		{
			licenseBorrowStatus = LicenseBorrowStatus.Borrowed;
		}
		else if (_licenseSource.Type == LicenseUriType.ServerAndPort || _licenseSource.Type == LicenseUriType.SourceList)
		{
			licenseBorrowStatus = LicenseBorrowStatus.CanBorrow;
		}
		LicenseBorrowStatus = licenseBorrowStatus;
	}

	public bool BorrowLicense(DateTime returnDate)
	{
		if (LicenseBorrowStatus == LicenseBorrowStatus.CanBorrow)
		{
			UpdateLicenseStatusAndRefreshTimer(_provider.BorrowLicense(returnDate, _licenseSource));
			return true;
		}
		return false;
	}

	public bool ReturnLicense()
	{
		bool flag = false;
		if (LicenseBorrowStatus == LicenseBorrowStatus.Borrowed)
		{
			flag = _provider.ReturnLicense();
			if (flag)
			{
				UpdateLicenseStatus();
			}
		}
		return flag;
	}

	private void FirePropertyChanged(string propertyName)
	{
		if (_propertyChanged != null)
		{
			_propertyChanged.Invoke(new object[2]
			{
				this,
				new PropertyChangedEventArgs(propertyName)
			});
		}
	}

	private void UpdateLicenseStatus()
	{
		UpdateLicenseStatusAndRefreshTimer(IsValidLicense());
		_licenseSource.Save(LicenseType);
	}

	private void UpdateLicenseStatusAndRefreshTimer(bool hasValidLicense)
	{
		HasValidLicense = hasValidLicense;
		if (HasValidLicense && DebugTools.AssertNotNull(_provider, null).Passed)
		{
			if (_refreshTimer == null)
			{
				_refreshTimer = new Timer(DispatchedRefreshCallback);
			}
			ApplyLicenseRefreshInterval();
		}
		else if (_refreshTimer != null)
		{
			_refreshTimer.Dispose();
			_refreshTimer = null;
		}
	}

	public void InitLicense()
	{
		ClearLicenseProperties();
		UpdateApplicationVariant();
		_licenseSource.Load();
		UpdateLicenseStatus();
	}

	public void ReapplyLicense()
	{
		ClearLicenseProperties(keepLicenseLocation: true);
		UpdateLicenseStatus();
	}

	private void DispatchedRefreshCallback(object state)
	{
		_uiThreadDispatcher.BeginInvoke((Delegate)new DelegateFunction0<bool>(RefreshLicense), (DispatcherPriority)4, Array.Empty<object>());
	}

	public void ReleaseLicense(bool isClosingWindow)
	{
		ILicenseProvider provider = _provider;
		if (isClosingWindow)
		{
			_provider = null;
		}
		UpdateLicenseStatusAndRefreshTimer(hasValidLicense: false);
		provider.ReleaseLicense();
		_provider = provider;
	}

	public void ResetLicenseSettings()
	{
		Settings.Default.Reset();
		InitLicense();
	}

	public bool RefreshLicense()
	{
		bool flag = _provider.RefreshLicense();
		if (ApplicationVariant.IsEngNbPlus == true && !flag)
		{
			IsEngNotebookLostConnection = true;
		}
		return flag;
	}

	private void LaunchExternalLicenseProcess(string relativePath, string args)
	{
		string text = null;
		try
		{
			text = Path.Combine(FileUtils.GetAssemblyFolder(typeof(LicenseManager).Assembly), relativePath);
			Process process = new Process();
			process.EnableRaisingEvents = true;
			process.StartInfo.FileName = text;
			process.StartInfo.Arguments = args;
			process.Start();
			process.WaitForExit();
			InitLicense();
		}
		catch (Exception ex)
		{
			DebugTools.FailAssertion("Error running \"{0}\" :\n{1}", text, ex.Message);
		}
	}

	public void LaunchLicenseWizard()
	{
		string args = string.Format("/culture:{0} /hostId:{1} {2}", CultureInfo.CurrentUICulture.Name, HostId, (LicenseType == LicenseType.Trial) ? " /t-" : " /l:trial");
		LaunchExternalLicenseProcess("LicenseWizard.exe", args);
	}

	public void LaunchLicenseWizardAtStartupIfNeeded()
	{
		if (Settings.Default.LicensePathForm == LicenseUriType.Unset)
		{
			LaunchLicenseWizard();
			if (Settings.Default.LicensePathForm == LicenseUriType.Unset)
			{
				Settings.Default.LicensePathForm = LicenseUriType.None;
				Settings.Default.Save();
			}
		}
	}

	public byte[] GetEncryptionKey(EncryptorVersion ver)
	{
		return _provider.GetEncryptionKey(ver);
	}

	public byte[] GetEncryptionInitVector(EncryptorVersion ver)
	{
		return _provider.GetEncryptionInitVector(ver);
	}

	private void OnDisplayLicenseMessage(LicenseCbArgs cbArgs)
	{
		if (cbArgs.LicenseIsValid.HasValue)
		{
			UpdateLicenseStatusAndRefreshTimer(cbArgs.LicenseIsValid.Value);
		}
		string text = (string.IsNullOrEmpty(cbArgs.Message) ? null : (Environment.NewLine + cbArgs.Message.Trim()));
		string text2 = string.Empty;
		string text3;
		if (cbArgs.MessageName != LicenseMessageName.MessageNoneE)
		{
			text3 = _licenseMessageDictionary[cbArgs.MessageName] as string;
			string text4 = text;
			if (!string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
			{
				text3 += text4;
			}
		}
		else
		{
			text3 = text;
		}
		if (!string.IsNullOrEmpty(text3))
		{
			if (_licenseMessages.Count == 30)
			{
				_licenseMessages.RemoveAt(0);
			}
			string item = DateTime.Now.ToString() + " : " + text3;
			_licenseMessages.Add(item);
		}
		for (int num = _licenseMessages.Count - 1; num >= 0; num--)
		{
			text2 += string.Format("{0}{1}{1}", _licenseMessages[num], Environment.NewLine);
		}
		LicenseMessageText = text2;
	}

	private static string GetLicensePathSettingFromHostAndPort(string licenseHost, uint? licensePort)
	{
		if (!licensePort.HasValue || string.IsNullOrEmpty(licenseHost))
		{
			return string.Empty;
		}
		uint? num = licensePort;
		return num + "@" + licenseHost;
	}

	private void ApplyLicenseRefreshInterval()
	{
		if (_refreshTimer != null)
		{
			_refreshTimer.Change(LicenseRefreshInterval, LicenseRefreshInterval);
		}
	}

	private void OnLicenseTypeChanged(EventArgs args)
	{
		if (_licenseTypeChanged != null)
		{
			_licenseTypeChanged.Invoke(new object[2] { this, args });
		}
	}
}
