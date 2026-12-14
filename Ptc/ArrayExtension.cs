using System;
using System.Text;

namespace Ptc;

public static class ArrayExtension
{
	public static string ToStringFormatted(this Array array)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (object item in array)
		{
			string arg = ((item is Array array2) ? array2.ToStringFormatted() : item.ToString());
			stringBuilder.AppendFormat("{0},", arg);
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		return $"[{stringBuilder}]";
	}

	public static void Fill<T>(this T[] array, T value, int startIndex = 0, int endIndex = -1)
	{
		endIndex = ((endIndex < 0 || endIndex > array.Length) ? array.Length : endIndex);
		startIndex = ((startIndex >= 0 && startIndex <= array.Length) ? startIndex : 0);
		for (int i = startIndex; i < endIndex; i++)
		{
			array[i] = value;
		}
	}
}
