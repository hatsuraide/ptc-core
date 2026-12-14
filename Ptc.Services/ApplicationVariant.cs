using Ptc.License;

namespace Ptc.Services;

public sealed class ApplicationVariant
{
	public enum ApplicationType
	{
		MathcadOnPrem,
		EngNBPlus,
		EngNB
	}

	public static ApplicationVariant Instance;

	private static bool? _isEngNbPlus;

	private static bool? _isEngNb;

	public static ApplicationType CurrentApplicationType { get; set; }

	public static bool? IsEngNbPlus
	{
		get
		{
			return _isEngNbPlus;
		}
		private set
		{
			bool? isEngNbPlus = _isEngNbPlus;
			if (!isEngNbPlus.HasValue)
			{
				_isEngNbPlus = value;
			}
		}
	}

	public static bool? IsEngNb
	{
		get
		{
			return _isEngNb;
		}
		private set
		{
			bool? isEngNb = _isEngNb;
			if (!isEngNb.HasValue)
			{
				_isEngNb = value;
			}
		}
	}

	public static void CreateInstance()
	{
		Instance = new ApplicationVariant();
		ApplyIsEngNbVariants();
	}

	public static void ApplyIsEngNbVariants()
	{
		IsEngNbPlus = LicenseManager.Instance != null && LicenseManager.Instance.IsEngNbPlus;
		IsEngNb = LicenseManager.Instance != null && LicenseManager.Instance.IsEngNb;
		CurrentApplicationType = ((IsEngNbPlus == true) ? ApplicationType.EngNBPlus : ((IsEngNb == true) ? ApplicationType.EngNB : ApplicationType.MathcadOnPrem));
	}
}
