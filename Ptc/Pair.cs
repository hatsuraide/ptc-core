namespace Ptc;

public struct Pair<TFirst, TSecond>(TFirst first, TSecond second)
{
	public TFirst First = first;

	public TSecond Second = second;

	public override string ToString()
	{
		return $"First: {First} Second: {Second}";
	}

	public static bool operator ==(Pair<TFirst, TSecond> lhs, Pair<TFirst, TSecond> rhs)
	{
		if (object.Equals(lhs.First, rhs.First))
		{
			return object.Equals(lhs.Second, rhs.Second);
		}
		return false;
	}

	public static bool operator !=(Pair<TFirst, TSecond> lhs, Pair<TFirst, TSecond> rhs)
	{
		return !(lhs == rhs);
	}
}
