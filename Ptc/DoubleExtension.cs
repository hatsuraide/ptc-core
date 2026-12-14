using System;

namespace Ptc;

public static class DoubleExtension
{
	private static double Epsilon = 1E-10;

	public static bool AreSame(this double value1, double value2)
	{
		if (double.IsNaN(value1) && double.IsNaN(value2))
		{
			return true;
		}
		return value1 == value2;
	}

	public static bool IsEqualTo(this double value1, double value2, double eps = double.NaN)
	{
		if (eps != 0.0)
		{
			return Math.Abs(value1 - value2) < (double.IsNaN(eps) ? Epsilon : eps);
		}
		return value1 == value2;
	}

	public static bool IsGreaterThan(this double value1, double value2, double eps = double.NaN)
	{
		return value1 - value2 > (double.IsNaN(eps) ? Epsilon : eps);
	}

	public static bool IsLessThan(this double value1, double value2, double eps = double.NaN)
	{
		return value2 - value1 > (double.IsNaN(eps) ? Epsilon : eps);
	}

	public static bool IsLessThanOrEqual(this double value1, double value2, double eps = double.NaN)
	{
		if (!value1.IsLessThan(value2, eps))
		{
			return value1.IsEqualTo(value2, eps);
		}
		return true;
	}

	public static bool IsGreaterThanOrEqual(this double value1, double value2, double eps = double.NaN)
	{
		if (!value1.IsGreaterThan(value2, eps))
		{
			return value1.IsEqualTo(value2, eps);
		}
		return true;
	}

	public static bool IsBetween(this double num, double lowerBound, double upperBound, bool isInclusive = true, double eps = double.NaN)
	{
		if (!isInclusive)
		{
			if (num.IsGreaterThan(lowerBound, eps))
			{
				return num.IsLessThan(upperBound, eps);
			}
			return false;
		}
		if (num.IsGreaterThanOrEqual(lowerBound, eps))
		{
			return num.IsLessThanOrEqual(upperBound, eps);
		}
		return false;
	}

	public static bool IsValid(this double num)
	{
		if (!double.IsNaN(num))
		{
			return !double.IsInfinity(num);
		}
		return false;
	}

	public static double Floor(this double num, double eps = double.NaN)
	{
		if (!num.IsEqualTo(Math.Round(num), eps))
		{
			return Math.Floor(num);
		}
		return Math.Round(num);
	}

	public static int IntFloor(this double num, double eps = double.NaN)
	{
		return (int)Floor(num, eps);
	}

	public static double Ceiling(this double num, double eps = double.NaN)
	{
		if (!num.IsEqualTo(Math.Round(num), eps))
		{
			return Math.Ceiling(num);
		}
		return Math.Round(num);
	}

	public static int IntCeiling(this double num, double eps = double.NaN)
	{
		return (int)Ceiling(num, eps);
	}

	public static double Round(this double num)
	{
		return Math.Round(num);
	}

	public static int IntRound(this double num)
	{
		return (int)num.Round();
	}
}
