using System;
using System.Collections.Generic;
using System.Linq;

namespace Ptc.Matrices;

public class SparseMatrix<TItem> : IMatrix<TItem>
{
	public delegate void SparseMatrixChangedEventHandler(object sender, SparseMatrixItemChangedEventArgs e);

	public class SparseMatrixItemChangedEventArgs : EventArgs
	{
		public TItem OldItem;

		public TItem NewItem;

		public TableCoordinate Position { get; set; }

		public SparseMatrixItemChangedEventArgs(TableCoordinate position, TItem oldItem, TItem newItem)
		{
			Position = position;
			OldItem = oldItem;
			NewItem = newItem;
		}
	}

	protected Dictionary<TableCoordinate, TItem> _itemMap = new Dictionary<TableCoordinate, TItem>();

	private TItem _emptyPosition;

	private EqualityComparer<TItem> _itemEqualityComparer = EqualityComparer<TItem>.Default;

	public TItem EmptyPosition
	{
		get
		{
			return _emptyPosition;
		}
		set
		{
			TItem emptyPosition = _emptyPosition;
			_emptyPosition = value;
			FireChanged(new SparseMatrixItemChangedEventArgs(new TableCoordinate(-1, -1), emptyPosition, value));
		}
	}

	public int PopulatedCount => _itemMap.Count;

	public IEnumerable<TableCoordinate> PopulatedPositions => _itemMap.Keys;

	public TableSize Size => new TableSize
	{
		Rows = Rows,
		Columns = Columns
	};

	public int Rows
	{
		get
		{
			if (PopulatedCount == 0)
			{
				return 0;
			}
			return PopulatedPositions.Max((TableCoordinate coord) => coord.Row) + 1;
		}
	}

	public int Columns
	{
		get
		{
			if (PopulatedCount == 0)
			{
				return 0;
			}
			return PopulatedPositions.Max((TableCoordinate coord) => coord.Column) + 1;
		}
	}

	public TItem this[int r, int c]
	{
		get
		{
			return this[new TableCoordinate
			{
				Row = r,
				Column = c
			}];
		}
		set
		{
			this[new TableCoordinate
			{
				Row = r,
				Column = c
			}] = value;
		}
	}

	public TItem this[TableCoordinate position]
	{
		get
		{
			PositionCheck(position);
			if (_itemMap.TryGetValue(position, out var value))
			{
				return value;
			}
			return EmptyPosition;
		}
		set
		{
			PositionCheck(position);
			TItem oldItem = this[position];
			if (_itemEqualityComparer.Equals(value, EmptyPosition))
			{
				_itemMap.Remove(position);
			}
			else
			{
				_itemMap[position] = value;
			}
			FireChanged(new SparseMatrixItemChangedEventArgs(position, oldItem, value));
		}
	}

	public event SparseMatrixChangedEventHandler Changed;

	private void PositionCheck(TableCoordinate position)
	{
		if (position.Row < 0 || position.Column < 0)
		{
			throw new ArgumentOutOfRangeException("position", "The position row and column values must be 0 or greater.");
		}
	}

	private void FireChanged(SparseMatrixItemChangedEventArgs e)
	{
		if (Changed != null)
		{
			Changed(this, e);
		}
	}
}
