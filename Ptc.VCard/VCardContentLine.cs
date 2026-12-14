using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using JetBrains.Annotations;

namespace Ptc.VCard;

public class VCardContentLine
{
	[NotNull]
	private static readonly char[] semicolon = new char[1] { ';' };

	[NotNull]
	private static readonly char[] equals = new char[1] { '=' };

	public string Name { get; private set; }

	public Dictionary<string, string> Params { get; private set; }

	public string[] Values { get; private set; }

	public string Value
	{
		get
		{
			if (Values != null && Values.Length != 0)
			{
				return Values[0];
			}
			return null;
		}
	}

	public VCardContentLine(string line)
	{
		int num = line.IndexOf(":");
		string text = line.Substring(0, num);
		string text2 = line.Substring(num + 1);
		string[] array = text.Split(semicolon, StringSplitOptions.None);
		string[] values = text2.Split(semicolon, StringSplitOptions.None);
		Name = array[0];
		Values = values;
		Params = new Dictionary<string, string>();
		for (int i = 1; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(equals, StringSplitOptions.None);
			string key = array2[0];
			string value = ((array2.Length > 1) ? array2[1] : "");
			Params.Add(key, value);
		}
		if (GetParam("ENCODING") == "QUOTED-PRINTABLE")
		{
			for (int j = 0; j < Values.Length; j++)
			{
				Values[j] = DecodePrinatbleQuoted(Values[j]);
			}
		}
	}

	public string GetValue(int index)
	{
		if (Values == null || index >= Values.Length)
		{
			return null;
		}
		return Values[index];
	}

	public string GetParam(string paramName)
	{
		if (!Params.ContainsKey(paramName))
		{
			return null;
		}
		return Params[paramName];
	}

	private static string DecodePrinatbleQuoted(string encodedString)
	{
		StringBuilder stringBuilder = new StringBuilder(encodedString.Length);
		for (int i = 0; i < encodedString.Length; i++)
		{
			char c = encodedString[i];
			if (c == '=')
			{
				c = (char)int.Parse(encodedString.Substring(i + 1, 2), NumberStyles.HexNumber);
				i += 2;
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}
}
