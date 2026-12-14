using System;
using System.Windows;

namespace Ptc.Wpf;

public static class PointExtension
{
	public static readonly DoubleComparer Epsilon = new DoubleComparer(1E-05);

	public static readonly Point NaN = new Point(double.NaN, double.NaN);

	public static readonly Point Zero = new Point(0.0, 0.0);

	public static bool IsNaN(this Point point)
	{
		if (!double.IsNaN(point.X))
		{
			return double.IsNaN(point.Y);
		}
		return true;
	}

	public static Point Floor(this Point point)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Point result = default;
		result.X = Math.Floor(point.X);
		result.Y = Math.Floor(point.Y);
		return result;
	}

	public static Point Round(this Point point)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Point result = default;
		result.X = Math.Round(point.X);
		result.Y = Math.Round(point.Y);
		return result;
	}

	public static bool IsEqualTo(this Point first, Point second, DoubleComparer doubleComparer = null)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (doubleComparer ?? Epsilon).Compare(first, second) == 0;
	}

	static PointExtension()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
	}
}
