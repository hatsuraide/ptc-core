namespace Ptc.VCard;

public struct Telephone
{
	public enum Types
	{
		Work,
		Home,
		Cell
	}

	public string Number { get; set; }

	public Types Type { get; set; }

	public bool IsFax { get; set; }

	public bool IsVoice { get; set; }
}
