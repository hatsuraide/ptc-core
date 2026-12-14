namespace Ptc;

public static class DirectionOps
{
	public static Direction Opposite(Direction dir)
	{
		return dir switch
		{
			Direction.Right => Direction.Left, 
			Direction.Left => Direction.Right, 
			Direction.Up => Direction.Down, 
			Direction.Down => Direction.Up, 
			_ => Direction.Indeterminate, 
		};
	}

	public static bool IsHorizontal(Direction dir)
	{
		if (dir != Direction.Left)
		{
			return dir == Direction.Right;
		}
		return true;
	}

	public static bool IsVertical(Direction dir)
	{
		if (dir != Direction.Up)
		{
			return dir == Direction.Down;
		}
		return true;
	}
}
