namespace Ptc.Matrices;

public interface IMatrix<T>
{
	TableSize Size { get; }

	int Rows { get; }

	int Columns { get; }

	T this[int r, int c] { get; set; }

	T this[TableCoordinate position] { get; set; }
}
