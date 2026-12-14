using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media.Media3D;
using JetBrains.Annotations;

namespace Ptc;

public class DoubleComparer : IComparer<double>, IComparer<Point>, IComparer<Point3D>, IComparer<Rect>
{
	public static readonly DoubleComparer DefaultDoubleComparer = new DoubleComparer();

	public double Epsilon { get; private set; }

	public DoubleComparer(double epsilon)
	{
		Epsilon = epsilon;
	}

	private DoubleComparer()
		: this(1E-10)
	{
	}

	public int Compare(double x, double y)
	{
		if (Math.Abs(x - y) < Epsilon)
		{
			return 0;
		}
		if (!(x > y))
		{
			return -1;
		}
		return 1;
	}

	public int Compare(Point pt1, Point pt2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Compare(GetDoubles(pt1), GetDoubles(pt2));
	}

	public int Compare(Point3D pt1, Point3D pt2)
	{
		return Compare(GetDoubles(pt1), GetDoubles(pt2));
	}

	public int Compare(Rect rect1, Rect rect2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Compare(GetDoubles(rect1), GetDoubles(rect2));
	}

	public int Compare([NotNull] IEnumerable<double> seq1, [NotNull] IEnumerable<double> seq2)
	{
		using (IEnumerator<double> enumerator = seq1.GetEnumerator())
		{
			using IEnumerator<double> enumerator2 = seq2.GetEnumerator();
			while (enumerator.MoveNext() && enumerator2.MoveNext())
			{
				int num = Compare(enumerator.Current, enumerator2.Current);
				if (num != 0)
				{
					return num;
				}
			}
		}
		return 0;
	}

	private static IEnumerable<double> GetDoubles(Point point)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		yield return point.X;
		yield return point.Y;
	}

	private static IEnumerable<double> GetDoubles(Point3D point)
	{
		yield return point.X;
		yield return point.Y;
		yield return point.Z;
	}

	private static IEnumerable<double> GetDoubles(Rect rect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return GetDoubles(rect.TopLeft).Concat(GetDoubles(rect.BottomRight));
	}
}
