namespace Ptc;

public struct Discrete2DCoordinate
{
	public static Discrete2DCoordinate Origin;

	public int First;

	public int Second;

	public override string ToString()
	{
		return $"{First},{Second}";
	}
}
