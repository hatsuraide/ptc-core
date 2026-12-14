namespace Ptc;

public static class ProtectionDataExtension
{
	public static ProtectionLevel ProtectionLevel(this ProtectionData protectionData)
	{
		return protectionData?.ProtectionLevel ?? Ptc.ProtectionLevel.None;
	}

	public static bool IsProtected(this ProtectionLevel protectionLevel)
	{
		return protectionLevel != Ptc.ProtectionLevel.None;
	}

	public static bool IsActivationProtected(this ProtectionLevel protectionLevel)
	{
		return protectionLevel.HasFlag(Ptc.ProtectionLevel.Activation);
	}

	public static bool IsSelectionProtected(this ProtectionLevel protectionLevel)
	{
		return protectionLevel.HasFlag(Ptc.ProtectionLevel.Selection);
	}

	public static bool IsDisplayStateProtected(this ProtectionLevel protectionLevel)
	{
		return protectionLevel.HasFlag(Ptc.ProtectionLevel.DisplayState);
	}
}
