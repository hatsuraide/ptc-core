using System;
using System.Windows;

namespace Ptc.Wpf;

public static class BoundsHelper
{
	private struct Line
	{
		public Point Begin;

		public Point End;

		public double Slope;

		public double YItercept;

		public static Line CalculateLine(Point a, Point b)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Line result = new Line
			{
				Begin = a,
				End = b,
				Slope = CalculateSlope(a, b)
			};
			if (double.IsNaN(result.Slope))
			{
				result.YItercept = double.NaN;
			}
			else
			{
				result.YItercept = a.Y - result.Slope * a.X;
			}
			return result;
		}

		private static double CalculateSlope(Point start, Point end)
		{
			double num = end.X - start.X;
			double num2 = end.Y - start.Y;
			if (num == 0.0)
			{
				return double.NaN;
			}
			return num2 / num;
		}

		private double CalculateY(double x)
		{
			return Slope * x + YItercept;
		}

		private double Length()
		{
			return Math.Sqrt(Math.Pow(End.X - Begin.X, 2.0) + Math.Pow(End.Y - Begin.Y, 2.0));
		}

		public Point NPoint(double gradient)
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			if (double.IsNaN(Slope))
			{
				double num = gradient * Length();
				return new Point(Begin.X, Begin.Y + num);
			}
			double num2 = End.X - Begin.X;
			double num3 = Begin.X + gradient * num2;
			double num4 = CalculateY(num3);
			return new Point(num3, num4);
		}

		public Point Intersect(Line line)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return Intersect(this, line);
		}

		public bool Contains(Point p)
		{
			double num = Math.Min(Begin.X, End.X);
			double num2 = Math.Max(Begin.X, End.X);
			double num3 = Math.Min(Begin.Y, End.Y);
			double num4 = Math.Max(Begin.Y, End.Y);
			if (num <= p.X && p.X <= num2 && num3 <= p.Y && p.Y <= num4)
			{
				return true;
			}
			return false;
		}

		public static Point Intersect(Line l1, Line l2)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			if (l1.Slope == l2.Slope)
			{
				return new Point(double.NaN, double.NaN);
			}
			double num;
			double num2;
			if (double.IsNaN(l1.Slope))
			{
				num = l1.Begin.X;
				num2 = l2.Slope * num + l2.YItercept;
			}
			else if (double.IsNaN(l2.Slope))
			{
				num = l2.Begin.X;
				num2 = l1.Slope * num + l1.YItercept;
			}
			else
			{
				num = (l2.YItercept - l1.YItercept) / (l1.Slope - l2.Slope);
				num2 = l1.Slope * num + l1.YItercept;
			}
			return new Point(num, num2);
		}
	}

	public static Point FindPointOnPathBetween(Rect box1, Rect box2, double gradient)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (box1 == box2)
		{
			throw new ArgumentException("Rectangles are identical");
		}
		if (box1.IntersectsWith(box2))
		{
			throw new ArgumentException("Rectangles overlap, there is no point 'between' them");
		}
		Point a = FindCenter(box1);
		Point b = FindCenter(box2);
		Line intersectLine = Line.CalculateLine(a, b);
		Point a2 = IntersectRectangle(box1, intersectLine);
		Point b2 = IntersectRectangle(box2, intersectLine);
		return Line.CalculateLine(a2, b2).NPoint(gradient);
	}

	public static Point FindCenter(Rect rect)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		double num = rect.Width / 2.0;
		double num2 = rect.Height / 2.0;
		Point topLeft = rect.TopLeft;
		topLeft.Offset(num, num2);
		return topLeft;
	}

	private static Point IntersectRectangle(Rect rect, Line intersectLine)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		Line line = Line.CalculateLine(rect.TopLeft, rect.TopRight);
		Point val = intersectLine.Intersect(line);
		if (intersectLine.Contains(val) && rect.Contains(val))
		{
			return val;
		}
		line = Line.CalculateLine(rect.TopRight, rect.BottomRight);
		val = intersectLine.Intersect(line);
		if (intersectLine.Contains(val) && rect.Contains(val))
		{
			return val;
		}
		line = Line.CalculateLine(rect.BottomRight, rect.BottomLeft);
		val = intersectLine.Intersect(line);
		if (intersectLine.Contains(val) && rect.Contains(val))
		{
			return val;
		}
		line = Line.CalculateLine(rect.BottomLeft, rect.TopLeft);
		val = intersectLine.Intersect(line);
		if (intersectLine.Contains(val) && rect.Contains(val))
		{
			return val;
		}
		return new Point(double.NaN, double.NaN);
	}
}
