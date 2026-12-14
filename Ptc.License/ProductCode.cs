using System;
using System.Linq;

namespace Ptc.License;

public class ProductCode
{
	private string _part1 = "";

	private string _part2 = "";

	private string _part3 = "";

	public string Code
	{
		get
		{
			return _part1 + _part2 + _part3;
		}
		set
		{
			char[] separator = new char[1] { '-' };
			string[] array = value.Split(separator, 3);
			switch (array.Length)
			{
			case 3:
				_part1 = SubstringHelper(array[0], 0, 14);
				_part2 = SubstringHelper(array[1], 0, 4);
				_part3 = SubstringHelper(array[2], 0, 4);
				break;
			case 2:
				_part1 = SubstringHelper(array[0], 0, 14);
				_part2 = SubstringHelper(array[1], 0, 4);
				_part3 = SubstringHelper(array[1], 4, 4);
				break;
			default:
				_part1 = SubstringHelper(value, 0, 14);
				_part2 = SubstringHelper(value, 14, 4);
				_part3 = SubstringHelper(value, 18, 4);
				break;
			}
		}
	}

	public string Part1
	{
		get
		{
			return _part1;
		}
		set
		{
			_part1 = value.ToUpperInvariant();
		}
	}

	public string Part2
	{
		get
		{
			return _part2;
		}
		set
		{
			_part2 = value.ToUpperInvariant();
		}
	}

	public string Part3
	{
		get
		{
			return _part3;
		}
		set
		{
			_part3 = value.ToUpperInvariant();
		}
	}

	public string SON
	{
		get
		{
			if (!StartsWithX)
			{
				return null;
			}
			long num = long.Parse(SubstringHelper(Part1, 1, 14));
			return $"{num}";
		}
	}

	public string CustomerNumber
	{
		get
		{
			if (!StartsWithX)
			{
				return null;
			}
			long num = long.Parse(Part2 + Part3);
			return $"{num}";
		}
	}

	public bool IsValid
	{
		get
		{
			if (Code.Length != 22)
			{
				return false;
			}
			return Code.ToCharArray().All((char t) => "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".Contains(t));
		}
	}

	public bool StartsWithX => Code.StartsWith("X");

	public override string ToString()
	{
		return string.Join("-", _part1, _part2, _part3);
	}

	private static string SubstringHelper(string value, int start, int length)
	{
		start = Math.Min(value.Length, start);
		length = Math.Min(value.Length - start, length);
		return value.Substring(start, length).ToUpperInvariant();
	}
}
