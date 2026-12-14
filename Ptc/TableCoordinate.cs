using System.ComponentModel;

namespace Ptc;

[TypeConverter(typeof(TableCoordinateConverter))]
public struct TableCoordinate
{
	private Discrete2DCoordinate _coordinate = Discrete2DCoordinate.Origin;

	public int Row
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

	public int Column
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

	public TableCoordinate(int row, int col)
	{
		Row = row;
		Column = col;
	}

	public override string ToString()
	{
		return _coordinate.ToString();
	}

	public static bool operator ==(TableCoordinate a, TableCoordinate b)
	{
		if (a.Column == b.Column)
		{
			return a.Row == b.Row;
		}
		return false;
	}

	public static bool operator !=(TableCoordinate a, TableCoordinate b)
	{
		return !(a == b);
	}

	public bool Equals(TableCoordinate obj)
	{
		return obj._coordinate.Equals(_coordinate);
	}

	public override bool Equals(object obj)
	{
		if (obj.GetType() != typeof(TableCoordinate))
		{
			return false;
		}
		return Equals((TableCoordinate)obj);
	}

	public override int GetHashCode()
	{
		return _coordinate.GetHashCode();
	}
}
