using System;
using Ptc.FunctionalitiesLimitation;
using Ptc.License;
using Ptc.Wpf;

namespace Ptc.Services;

public class FunctionalityServiceWrapper
{
	private readonly FunctionalityService _funcService;

	private static FunctionalityServiceWrapper _instance;

	private LicenseType _currentAppLicenseType;

	private readonly WeakMultiCastDelegate<EventHandler> _functionalityServiceLicenseTypeChanged = new WeakMultiCastDelegate<EventHandler>();

	public static FunctionalityServiceWrapper Instance => _instance ?? (_instance = new FunctionalityServiceWrapper());

	public LicenseType CurrentAppLicenseType
	{
		get
		{
			return _currentAppLicenseType;
		}
		set
		{
			_currentAppLicenseType = value;
			FireFunctionalityServiceLicenseTypeChanged(EventArgs.Empty);
		}
	}

	public event EventHandler FunctionalityServiceLicenseTypeChanged
	{
		add
		{
			_functionalityServiceLicenseTypeChanged.Combine(value);
		}
		remove
		{
			_functionalityServiceLicenseTypeChanged.Remove(value);
		}
	}

	private FunctionalityServiceWrapper()
	{
		_funcService = FunctionalityService.Instance;
		if (LicenseManager.Instance != null)
		{
			CurrentAppLicenseType = LicenseManager.Instance.LicenseType;
			LicenseManager.Instance.LicenseTypeChanged += OnLicenseTypeChanged;
		}
	}

	private void OnLicenseTypeChanged(object sender, EventArgs e)
	{
		CurrentAppLicenseType = LicenseManager.Instance.LicenseType;
	}

	private void FireFunctionalityServiceLicenseTypeChanged(EventArgs args)
	{
		if (_functionalityServiceLicenseTypeChanged != null)
		{
			_functionalityServiceLicenseTypeChanged.Invoke(new object[2] { this, args });
		}
	}

	public bool IsFunctionalityEnabled(EnumFunctionalityKey functionality)
	{
		return _funcService.IsFunctionalityEnabled(functionality);
	}

	public EnumFunctionalityBehaviorKey GetFunctionalityBehaviorKey(EnumFunctionalityKey functionality)
	{
		if (_funcService.IsFunctionalityEnabled(functionality))
		{
			if (_funcService.IsFunctionalityHasUnsupportedLicenseTypes(functionality) && CurrentAppLicenseType == LicenseType.Trial)
			{
				return EnumFunctionalityBehaviorKey.TrialBehavior;
			}
			return EnumFunctionalityBehaviorKey.FullBehavior;
		}
		return EnumFunctionalityBehaviorKey.FreemiumBehavior;
	}
}
