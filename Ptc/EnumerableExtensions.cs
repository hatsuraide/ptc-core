using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using JetBrains.Annotations;
using Ptc.Wpf;

namespace Ptc;

public static class EnumerableExtensions
{
	[ContractAnnotation("items:null => true")]
	public static bool IsNullOrEmpty<T>([NoEnumeration] this IEnumerable<T> items)
	{
		if (items != null)
		{
			if (!(items is string value))
			{
				if (items is ICollection collection)
				{
					return collection.Count == 0;
				}
				return !items.Any();
			}
			return string.IsNullOrEmpty(value);
		}
		return true;
	}

	[ContractAnnotation("items:null => false")]
	public static bool IsNotEmpty<T>([NoEnumeration] this IEnumerable<T> items)
	{
		return !items.IsNullOrEmpty();
	}

	[ContractAnnotation("items:null => false")]
	public static bool IsNotEmpty<T>([NoEnumeration] this IEnumerable<T> items, out IList<T> list)
	{
		list = null;
		if (items.IsNotEmpty())
		{
			list = (items as IList<T>) ?? items.ToList();
		}
		return list != null;
	}

	public static IEnumerable<T> EmptyIfNull<T>([NoEnumeration] this IEnumerable<T> source)
	{
		return source ?? Enumerable.Empty<T>();
	}

	public static void Each<T>(this IEnumerable<T> items, Action<T> action)
	{
		foreach (T item in items)
		{
			action(item);
		}
	}

	public static void EachWithIndex<T>(this IEnumerable<T> items, Action<int, T> action)
	{
		int num = 0;
		foreach (T item in items)
		{
			action(num++, item);
		}
	}

	public static IEnumerable<TRetType> Collect<T, TRetType>(this IEnumerable<T> items, Func<T, TRetType> action)
	{
		return items.CollectAsList(action);
	}

	public static List<TRetType> CollectAsList<T, TRetType>(this IEnumerable<T> items, Func<T, TRetType> action)
	{
		return items.Select(action).ToList();
	}

	public static int IndexOf<T>(this IEnumerable<T> items, T item)
	{
		return new List<T>(items).IndexOf(item);
	}

	public static void RemoveAll(this IList list)
	{
		try
		{
			if (list is INotifyCollectionChanged && !(list is INotifyCollectionRangeChanged))
			{
				while (list.Count > 0)
				{
					list.RemoveAt(list.Count - 1);
				}
			}
			else if (list.Count > 0)
			{
				list.Clear();
			}
		}
		catch (InvalidOperationException ex)
		{
			DebugTools.FailAssertion(ex.StackTrace);
		}
	}

	public static void RemoveLast(this IList list)
	{
		if (list != null && list.Count > 0 && DebugTools.DevAssert(!list.IsFixedSize && !list.IsReadOnly, null).Passed)
		{
			list.RemoveAt(list.Count - 1);
		}
	}

	public static IEnumerable<int> Range(this int max)
	{
		for (int i = 0; i < max; i++)
		{
			yield return i;
		}
	}

	public static IEnumerable<int> Range(this int start, int end)
	{
		int i = start;
		while (i <= end)
		{
			yield return i;
			int num = i + 1;
			i = num;
		}
	}

	public static void Times(this int i, Action<int> action)
	{
		i.Range().Each(action);
	}

	public static void Times(this int count, Action action)
	{
		for (int i = 0; i < count; i++)
		{
			action();
		}
	}

	public static void UpTo(this int start, int end, Action<int> action)
	{
		for (int i = start; i <= end; i++)
		{
			action(i);
		}
	}

	public static void DownTo(this int start, int end, Action<int> action)
	{
		for (int num = start; num >= end; num--)
		{
			action(num);
		}
	}

	public static TSource MaxBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector)
	{
		return source.MaxBy(selector, Comparer<TKey>.Default);
	}

	public static TSource MaxBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey> comparer)
	{
		using IEnumerator<TSource> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			throw new InvalidOperationException("Sequence was empty");
		}
		TSource val = enumerator.Current;
		TKey y = selector(val);
		while (enumerator.MoveNext())
		{
			TSource current = enumerator.Current;
			TKey val2 = selector(current);
			if (comparer.Compare(val2, y) > 0)
			{
				val = current;
				y = val2;
			}
		}
		return val;
	}

	public static TSource MinBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector)
	{
		return source.MinBy(selector, Comparer<TKey>.Default);
	}

	public static TSource MinBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey> comparer)
	{
		using IEnumerator<TSource> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			throw new InvalidOperationException("Sequence was empty");
		}
		TSource val = enumerator.Current;
		TKey y = selector(val);
		while (enumerator.MoveNext())
		{
			TSource current = enumerator.Current;
			TKey val2 = selector(current);
			if (comparer.Compare(val2, y) < 0)
			{
				val = current;
				y = val2;
			}
		}
		return val;
	}

	public static TValue GetCommonValue<TObject, TValue>(this IEnumerable<TObject> items, Func<TObject, TValue> getState, TValue defaultValue)
	{
		IEnumerator<TValue> enumerator = items.Select(getState).Distinct().GetEnumerator();
		TValue result = defaultValue;
		if (enumerator.MoveNext())
		{
			result = enumerator.Current;
			if (enumerator.MoveNext())
			{
				result = defaultValue;
			}
		}
		return result;
	}

	public static IEnumerable<T> Yield<T>(this T item)
	{
		if (DebugTools.AssertNotNull(item, null).Passed)
		{
			yield return item;
		}
	}

	public static IEnumerable<T> YieldOrEmpty<T>(this T item)
	{
		if (item != null)
		{
			yield return item;
		}
	}

	public static bool HasCommonValue<T>(this IEnumerable<T> values, out T commonValue)
	{
		commonValue = default;
		if (values.IsNullOrEmpty())
		{
			return false;
		}
		bool flag = false;
		foreach (T value in values)
		{
			if (flag)
			{
				if (!object.Equals(commonValue, value))
				{
					return false;
				}
			}
			else
			{
				flag = true;
				commonValue = value;
			}
		}
		return true;
	}
}
