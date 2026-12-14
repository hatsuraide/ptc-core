using System;
using System.Collections;
using System.Collections.Generic;

namespace Ptc;

public static class EnumHelper
{
	public struct EnumHelperSettings
	{
		public bool AssertOnParseFailure;

		public bool IgnoreCase;

		public bool UseCache;

		public bool AllowUndefinedNumericValues;
	}

	private static readonly Dictionary<Type, IDictionary> _cache = new Dictionary<Type, IDictionary>();

	public static readonly EnumHelperSettings SettingsWithCacheAndAssert = new EnumHelperSettings
	{
		UseCache = true,
		AssertOnParseFailure = true
	};

	public static readonly EnumHelperSettings SettingsWithCache = new EnumHelperSettings
	{
		UseCache = true
	};

	public static readonly EnumHelperSettings EmptySettings = default;

	public static readonly EnumHelperSettings SettingsWithAssert = new EnumHelperSettings
	{
		AssertOnParseFailure = true
	};

	public static bool TryParse<TEnum>(object value, out TEnum enumValue) where TEnum : struct
	{
		return TryParse<TEnum>(value, out enumValue, assert: true);
	}

	public static bool TryParse<TEnum>(object value, out TEnum enumValue, bool assert) where TEnum : struct
	{
		return TryParse<TEnum>(value, out enumValue, assert ? SettingsWithAssert : EmptySettings);
	}

	public static bool TryParse<TEnum>(object value, out TEnum enumValue, EnumHelperSettings settings) where TEnum : struct
	{
		if (!settings.UseCache)
		{
			return TryParseWithoutCache<TEnum>(value.ToString(), out enumValue, settings);
		}
		return TryParseWithCache<TEnum>(value.ToString(), out enumValue, settings);
	}

	private static bool TryParseWithCache<TEnum>(string valueToParse, out TEnum enumValue, EnumHelperSettings settings) where TEnum : struct
	{
		Type typeFromHandle = typeof(TEnum);
		if (!_cache.TryGetValue(typeFromHandle, out var value))
		{
			value = null;
		}
		Dictionary<string, TEnum> dictionary = value as Dictionary<string, TEnum>;
		if (dictionary != null && dictionary.TryGetValue(valueToParse, out enumValue))
		{
			return true;
		}
		if (!TryParseWithoutCache<TEnum>(valueToParse, out enumValue, settings))
		{
			return false;
		}
		if (dictionary == null)
		{
			DebugTools.DevAssert(value == null, null);
			dictionary = new Dictionary<string, TEnum>();
			_cache.Add(typeFromHandle, dictionary);
		}
		dictionary.Add(valueToParse, enumValue);
		return true;
	}

	private static bool TryParseWithoutCache<TEnum>(string value, out TEnum enumValue, EnumHelperSettings settings) where TEnum : struct
	{
		if (Enum.TryParse<TEnum>(value, settings.IgnoreCase, out enumValue) && (settings.AllowUndefinedNumericValues || Enum.IsDefined(typeof(TEnum), enumValue) || enumValue.ToString().Contains(",")))
		{
			return true;
		}
		enumValue = default;
		if (settings.AssertOnParseFailure)
		{
			DebugTools.FailAssertion("Unsupported Enum value");
		}
		return false;
	}

	public static TOutputEnum[] TryConvertFlagsToList<TInputEnum, TOutputEnum>(TInputEnum flagsEnumString, EnumHelperSettings enumSettings) where TInputEnum : struct where TOutputEnum : struct
	{
		string[] array = flagsEnumString.ToString().Split(new string[1] { ", " }, StringSplitOptions.RemoveEmptyEntries);
		List<TOutputEnum> list = new List<TOutputEnum>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (!TryParse<TOutputEnum>(array2[i], out var enumValue, enumSettings))
			{
				return null;
			}
			list.Add(enumValue);
		}
		return list.ToArray();
	}

	public static bool TryCallAction<TEnum>(object param, Action<TEnum> action) where TEnum : struct
	{
		if (TryParse<TEnum>(param, out var enumValue, assert: true))
		{
			action(enumValue);
			return true;
		}
		return false;
	}

	public static TEnum TryParseLogError<TEnum>(object value, string errMsg) where TEnum : struct
	{
		if (!TryParse<TEnum>(value, out var enumValue, assert: false))
		{
			DebugTools.LogError(errMsg);
		}
		return enumValue;
	}
}
