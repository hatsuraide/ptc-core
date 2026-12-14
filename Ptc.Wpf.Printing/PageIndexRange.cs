using System.Windows.Controls;

namespace Ptc.Wpf.Printing;

public struct PageIndexRange
{
	public PageRange PageNumRange { get; }

	public int FirstIndex => PageNumRange.PageFrom - 1;

	public int LastIndex => PageNumRange.PageTo - 1;

	public PageIndexRange(PageRange pageNumRange)
	{
		PageNumRange = pageNumRange;
	}

	public PageIndexRange(int firstIndex, int? lastIndex = null)
	{
		PageNumRange = new PageRange(firstIndex + 1, (lastIndex ?? firstIndex) + 1);
	}

	public static bool operator ==(PageIndexRange range1, PageIndexRange range2)
	{
		return range1.PageNumRange == range2.PageNumRange;
	}

	public static bool operator !=(PageIndexRange range1, PageIndexRange range2)
	{
		return range1.PageNumRange != range2.PageNumRange;
	}

	public bool Equals(PageIndexRange other)
	{
		return PageNumRange.Equals(other.PageNumRange);
	}

	public override bool Equals(object obj)
	{
		if (obj is PageIndexRange other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return PageNumRange.GetHashCode();
	}
}
