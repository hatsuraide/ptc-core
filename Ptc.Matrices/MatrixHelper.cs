using System;
using System.Collections.Generic;

namespace Ptc.Matrices;

public class MatrixHelper
{
	public static T[] SwapRowsColumns<T>(int rows, int columns, IEnumerable<T> elements)
	{
		T[] array = new T[rows * columns];
		int num = 0;
		foreach (T element in elements)
		{
			array[num++] = element;
		}
		if (array.Length > num)
		{
			throw new ArgumentException("Too few elements passed in");
		}
		return SwapRowsColumns(rows, columns, array);
	}

	public static T[] SwapRowsColumns<T>(int rows, int columns, T[] elements)
	{
		T[] array = new T[elements.Length];
		for (int i = 0; i < elements.Length; i++)
		{
			array[SwapIndex(i, rows, columns)] = elements[i];
		}
		return array;
	}

	public static int SwapIndex(int index, int rows, int columns)
	{
		int column = index / columns;
		return IndexOf(index % columns, column, rows);
	}

	public static int IndexOf(int row, int column, int numOfColumns)
	{
		if (!DebugTools.DevAssert(0 <= column && column < numOfColumns, null).Passed)
		{
			return -1;
		}
		return row * numOfColumns + column;
	}

	public static int RowOf(int index, int columns)
	{
		return index / columns;
	}

	public static int ColumnOf(int index, int columns)
	{
		return index % columns;
	}

	public static T[] AddRow<T>(int rowToAdd, int rows, int cols, T[] elements, DelegateFunction0<T> createDefaultElement)
	{
		if (rowToAdd < 0 || rowToAdd > rows)
		{
			throw new ArgumentException($"rowToAdd({rowToAdd}) must be in the range 0 - # of rows({rows})");
		}
		if (rows * cols != elements.Length)
		{
			throw new ArgumentException($"There must be exactly rows x cols ({rows * cols}) but there were {elements.Length}");
		}
		T[] array = new T[(rows + 1) * cols];
		int num = IndexOf(rowToAdd, 0, cols);
		if (num > 0)
		{
			Array.Copy(elements, 0, array, 0, num);
		}
		if (createDefaultElement != null)
		{
			for (int i = num; i < num + cols; i++)
			{
				array[i] = createDefaultElement();
			}
		}
		if (num < elements.Length)
		{
			Array.Copy(elements, num, array, num + cols, elements.Length - num);
		}
		return array;
	}

	public static T[] AddColumn<T>(int colToAdd, int rows, int cols, T[] elements, DelegateFunction0<T> createDefaultElement)
	{
		if (colToAdd < 0 || colToAdd > cols)
		{
			throw new ArgumentException($"colToAdd({colToAdd}) must be in the range 0 - # of columns({cols})");
		}
		if (rows * cols != elements.Length)
		{
			throw new ArgumentException($"There must be exactly rows x cols ({rows * cols}) but there were {elements.Length}");
		}
		T[] array = new T[rows * (cols + 1)];
		for (int i = 0; i < rows; i++)
		{
			if (colToAdd > 0)
			{
				Array.Copy(elements, IndexOf(i, 0, cols), array, IndexOf(i, 0, cols + 1), colToAdd);
			}
			if (createDefaultElement != null)
			{
				array[IndexOf(i, colToAdd, cols + 1)] = createDefaultElement();
			}
			if (colToAdd < cols)
			{
				Array.Copy(elements, IndexOf(i, colToAdd, cols), array, IndexOf(i, colToAdd + 1, cols + 1), cols - colToAdd);
			}
		}
		return array;
	}

	public static T[] DeleteRow<T>(int rowToDelete, int rows, int cols, T[] elements)
	{
		if (rowToDelete < 0 || rowToDelete >= rows)
		{
			throw new ArgumentException($"rowToDelete({rowToDelete}) must be in the range 0 - # of rows - 1({rows - 1})");
		}
		if (rows * cols != elements.Length)
		{
			throw new ArgumentException($"There must be exactly rows x cols ({rows * cols}) but there were {elements.Length}");
		}
		T[] array = new T[(rows - 1) * cols];
		int num = IndexOf(rowToDelete, 0, cols);
		if (num > 0)
		{
			Array.Copy(elements, 0, array, 0, num);
		}
		if (num < array.Length)
		{
			Array.Copy(elements, num + cols, array, num, array.Length - num);
		}
		return array;
	}

	public static T[] DeleteColumn<T>(int colToDelete, int rows, int cols, T[] elements)
	{
		if (colToDelete < 0 || colToDelete >= cols)
		{
			throw new ArgumentException($"colToDelete({colToDelete}) must be in the range 0 - # of columns - 1({cols - 1})");
		}
		if (rows * cols != elements.Length)
		{
			throw new ArgumentException($"There must be exactly rows x cols ({rows * cols}) but there were {elements.Length}");
		}
		int num = cols - 1;
		T[] array = new T[rows * num];
		for (int i = 0; i < rows; i++)
		{
			if (colToDelete > 0)
			{
				Array.Copy(elements, IndexOf(i, 0, cols), array, IndexOf(i, 0, num), colToDelete);
			}
			if (colToDelete < cols - 1)
			{
				Array.Copy(elements, IndexOf(i, colToDelete + 1, cols), array, IndexOf(i, colToDelete, num), num - colToDelete);
			}
		}
		return array;
	}

	public static DiscreteRect RectFromCornerIndices(int corner1, int corner2, int columns)
	{
		return new DiscreteRect(RowOf(corner1, columns), ColumnOf(corner1, columns), RowOf(corner2, columns), ColumnOf(corner2, columns));
	}

	public static IEnumerable<int> SubMatrixIndices(int corner1, int corner2, int columnCount)
	{
		int first = RowOf(corner1, columnCount);
		int finalRow = RowOf(corner2, columnCount);
		if (first > finalRow)
		{
			Swap(ref first, ref finalRow);
		}
		int initalCol = ColumnOf(corner1, columnCount);
		int finalCol = ColumnOf(corner2, columnCount);
		if (initalCol > finalCol)
		{
			Swap(ref initalCol, ref finalCol);
		}
		for (int row = first; row <= finalRow; row++)
		{
			for (int col = initalCol; col <= finalCol; col++)
			{
				yield return IndexOf(row, col, columnCount);
			}
		}
	}

	private static void Swap<T>(ref T first, ref T second)
	{
		T val = second;
		second = first;
		first = val;
	}
}
