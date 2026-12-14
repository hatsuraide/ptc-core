using System.ComponentModel;

namespace Ptc;

[TypeConverter(typeof(DiscretePointConverter))]
public struct DiscretePoint
{
	private Discrete2DCoordinate _coordinate;

	public int X
	{
		get
		{
			return _coordinate.First;
		}
		set
		{
			_coordinate.First = value;
		}
	}

	public int Y
	{
		get
		{
			return _coordinate.Second;
		}
		set
		{
			_coordinate.Second = value;
		}
	}

	public DiscretePoint(Discrete2DCoordinate coordinate)
	{
		_coordinate = coordinate;
	}

	public DiscretePoint(int x, int y)
	{
		_coordinate = Discrete2DCoordinate.Origin;
		X = x;
		Y = y;
	}

	public override string ToString()
	{
		return _coordinate.ToString();
	}
}
