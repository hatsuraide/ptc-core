namespace Ptc;

public struct DirectionalPair<TLeft, TRight>
{
	private Pair<TLeft, TRight> _pair;

	public TLeft Left;

	public TRight Right;

	public DirectionalPair(TLeft left, TRight right)
	{
		_pair = new Pair<TLeft, TRight>(left, right);
		Left = _pair.First;
		Right = _pair.Second;
	}

	public override string ToString()
	{
		return $"Left: {Left} Right: {Right}";
	}
}
