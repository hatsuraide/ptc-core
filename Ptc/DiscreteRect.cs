using System;

namespace Ptc;

public struct DiscreteRect
{
	private DiscretePoint _topLeft = new DiscretePoint(Discrete2DCoordinate.Origin);

	private DiscretePoint _bottomRight = new DiscretePoint(Discrete2DCoordinate.Origin);

	public DiscretePoint TopLeft
	{
		get
		{
			return _topLeft;
		}
		set
		{
			_topLeft = value;
		}
	}

	public DiscretePoint BottomRight
	{
		get
		{
			return _bottomRight;
		}
		set
		{
			_bottomRight = value;
		}
	}

	public int Top
	{
		get
		{
			return _topLeft.Y;
		}
		set
		{
			_topLeft.Y = value;
		}
	}

	public int Left
	{
		get
		{
			return _topLeft.X;
		}
		set
		{
			_topLeft.X = value;
		}
	}

	public int Bottom
	{
		get
		{
			return _bottomRight.Y;
		}
		set
		{
			_bottomRight.Y = value;
		}
	}

	public int Right
	{
		get
		{
			return _bottomRight.X;
		}
		set
		{
			_bottomRight.X = value;
		}
	}

	public int Height => Math.Abs(Bottom - Top);

	public int Width => Math.Abs(Right - Left);

	public DiscreteRect(int top, int left, int bottom, int right)
	{
		Top = top;
		Left = left;
		Bottom = bottom;
		Right = right;
		Normalize();
	}

	public void Normalize()
	{
		if (Top > Bottom)
		{
			int top = Top;
			Top = Bottom;
			Bottom = top;
		}
		if (Left > Right)
		{
			int top = Left;
			Left = Right;
			Right = top;
		}
	}

	public override string ToString()
	{
		return $"(({_topLeft}),({_bottomRight}))";
	}
}
