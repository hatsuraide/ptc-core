using System;
using System.Text;

namespace Ptc;

public static class StringBuilderExtensions
{
	public static void AppendReverse(this StringBuilder stringBuilder, string text)
	{
		stringBuilder.AppendReverse(text, text.Length, text.Length - 1);
	}

	public static void AppendReverse(this StringBuilder stringBuilder, string text, int startIndex, int count)
	{
		if (!DebugTools.DevAssert(startIndex >= 0 && count >= 0 && startIndex + count <= text.Length, null).Failed)
		{
			char[] array = new char[count];
			text.CopyTo(startIndex, array, 0, count);
			Array.Reverse(array);
			stringBuilder.Append(array);
		}
	}

	public static string ToStringReverse(this StringBuilder stringBuilder)
	{
		char[] array = new char[stringBuilder.Length];
		stringBuilder.CopyTo(0, array, 0, array.Length);
		Array.Reverse(array);
		return new string(array);
	}
}
