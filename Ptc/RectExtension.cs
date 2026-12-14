using System.Windows;

namespace Ptc;

public static class RectExtension
{
	public static readonly DoubleComparer UiLayoutComparer = new DoubleComparer(1E-05);

	public static bool ContainsAccountingForMeasurementError(this Rect rect, Point pt)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		double x = pt.X;
		Point val = rect.TopLeft;
		double x2 = val.X;
		val = rect.BottomRight;
		if (x.IsBetween(x2, val.X, isInclusive: true, 1E-05))
		{
			double y = pt.Y;
			val = rect.TopLeft;
			double y2 = val.Y;
			val = rect.BottomRight;
			return y.IsBetween(y2, val.Y, isInclusive: true, 1E-05);
		}
		return false;
	}

	public static bool IntersectsWithAccountingForMeasurementError(this Rect rect, Rect rectAnother)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (rect.IntersectsWith(rectAnother))
		{
			return true;
		}
		if (!rect.ContainsAccountingForMeasurementError(rectAnother.TopLeft) && !rect.ContainsAccountingForMeasurementError(rectAnother.TopRight) && !rect.ContainsAccountingForMeasurementError(rectAnother.BottomLeft))
		{
			return rect.ContainsAccountingForMeasurementError(rectAnother.BottomRight);
		}
		return true;
	}

	public static bool IsValidSizeRect(this Rect rect)
	{
		if (!rect.IsEmpty && rect.Height > 0.0)
		{
			return rect.Width > 0.0;
		}
		return false;
	}

	public static bool IsValidSizeRect(this Int32Rect rect)
	{
		if (!rect.IsEmpty && rect.Height > 0)
		{
			return rect.Width > 0;
		}
		return false;
	}

	public static bool IntersectsWithNonZeroArea(this Rect rect1, Rect rect2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Rect val = Rect.Intersect(rect1, rect2);
		if (!val.IsEmpty && !val.Width.IsEqualTo(0.0))
		{
			return !val.Height.IsEqualTo(0.0);
		}
		return false;
	}

	public static bool IsEqualTo(this Rect first, Rect second, DoubleComparer doubleComparer = null)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (doubleComparer ?? UiLayoutComparer).Compare(first, second) == 0;
	}
}
