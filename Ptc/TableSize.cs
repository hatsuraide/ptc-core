using System.ComponentModel;

namespace Ptc;

[TypeConverter(typeof(TableSizeConverter))]
public struct TableSize
{
	private Discrete2DCoordinate _coordinate = Discrete2DCoordinate.Origin;

	public int Rows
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

	public int Columns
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

	public TableSize(int rows, int columns)
	{
		Rows = rows;
		Columns = columns;
	}

	public override string ToString()
	{
		return _coordinate.ToString();
	}

	public static bool operator ==(TableSize a, TableSize b)
	{
		if (a.Columns == b.Columns)
		{
			return a.Rows == b.Rows;
		}
		return false;
	}

	public static bool operator !=(TableSize a, TableSize b)
	{
		return !(a == b);
	}

	public bool Equals(TableSize obj)
	{
		return obj._coordinate.Equals(_coordinate);
	}

	public override bool Equals(object obj)
	{
		if (obj.GetType() != typeof(TableSize))
		{
			return false;
		}
		return Equals((TableSize)obj);
	}

	public override int GetHashCode()
	{
		return _coordinate.GetHashCode();
	}
}
