namespace Ptc.PersistentData;

public interface IAreaType
{
	bool IsCollapsed { get; set; }

	bool IsBorderVisible { get; set; }

	ProtectionData ProtectionDataWrapper { get; set; }
}
