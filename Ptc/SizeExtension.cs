using System;
using System.Windows;

namespace Ptc;

public static class SizeExtension
{
	public static bool IsEqualTo(this Size size1, Size size2, double eps = double.NaN)
	{
		if (size1.IsEmpty || size2.IsEmpty)
		{
			return size1.IsEmpty == size2.IsEmpty;
		}
		if (size1.Width.IsEqualTo(size2.Width, eps))
		{
			return size1.Height.IsEqualTo(size2.Height, eps);
		}
		return false;
	}

	public static Size Round(this Size size)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return new Size(Math.Round(size.Width), Math.Round(size.Height));
	}

	public static Size RoundWithDecimal(this Size size, int decimals = 2)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Size(Math.Round(size.Width, decimals), Math.Round(size.Height, decimals));
	}
}
