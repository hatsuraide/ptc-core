namespace Ptc;

public static class NullableExtensions
{
	public static bool GetValueOrDefault<T>(this T? t, out T result) where T : struct
	{
		result = t.GetValueOrDefault();
		return t.HasValue;
	}
}
