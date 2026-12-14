using System;

namespace Ptc;

public struct Interval
{
	public double Lower;

	public double Upper;

	public double Width => Upper - Lower;

	public double Norm => Math.Abs(Width);

	public double Center => (Upper + Lower) / 2.0;

	public override string ToString()
	{
		return $"{Lower},{Upper}";
	}

	public double Normalize(double d)
	{
		return (d - Lower) / Width;
	}

	public double GetValueByNormalizedPosition(double d)
	{
		return Lower * (1.0 - d) + Upper * d;
	}

	public bool Contains(double value)
	{
		if (Lower <= value)
		{
			return value <= Upper;
		}
		return false;
	}
}
