namespace Ptc;

public struct TextStylePropertyInfoExt(bool isInherited, object value)
{
	public object Value = value;

	public bool IsInherited = isInherited;
}
