using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Ptc.ThirdParty;

public sealed class Parser
{
	private class HelpArgument
	{
		[Argument(ArgumentType.AtMostOnce, ShortName = "?")]
		public bool help;
	}

	private struct COORD
	{
		internal short x;

		internal short y;
	}

	private struct SMALL_RECT
	{
		internal short Left;

		internal short Top;

		internal short Right;

		internal short Bottom;
	}

	private struct CONSOLE_SCREEN_BUFFER_INFO
	{
		internal COORD dwSize;

		internal COORD dwCursorPosition;

		internal short wAttributes;

		internal SMALL_RECT srWindow;

		internal COORD dwMaximumWindowSize;
	}

	private struct ArgumentHelpStrings(string syntax, string help)
	{
		public string syntax = syntax;

		public string help = help;
	}

	private class Argument
	{
		private string longName;

		private string shortName;

		private string helpText;

		private bool hasHelpText;

		private bool explicitShortName;

		private object defaultValue;

		private bool seenValue;

		private FieldInfo field;

		private Type elementType;

		private ArgumentType flags;

		private ArrayList collectionValues;

		private ErrorReporter reporter;

		private bool isDefault;

		private string validValues;

		public Type ValueType
		{
			get
			{
				if (!IsCollection)
				{
					return Type;
				}
				return elementType;
			}
		}

		public string LongName => longName;

		public bool ExplicitShortName => explicitShortName;

		public string ShortName => shortName;

		public bool HasShortName => shortName != null;

		public bool HasHelpText => hasHelpText;

		public string HelpText => helpText;

		public object DefaultValue => defaultValue;

		public bool HasDefaultValue => defaultValue != null;

		public string FullHelpText
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (HasHelpText)
				{
					stringBuilder.Append(HelpText);
				}
				if (HasDefaultValue)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" ");
					}
					stringBuilder.Append("Default value:'");
					AppendValue(stringBuilder, DefaultValue);
					stringBuilder.Append('\'');
				}
				if (HasShortName)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" ");
					}
					stringBuilder.Append("(short form /");
					stringBuilder.Append(ShortName);
					stringBuilder.Append(")");
				}
				return stringBuilder.ToString();
			}
		}

		public string SyntaxHelp
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (IsDefault)
				{
					stringBuilder.Append("<");
					stringBuilder.Append(LongName);
					stringBuilder.Append(">");
				}
				else
				{
					stringBuilder.Append("/");
					stringBuilder.Append(LongName);
					Type valueType = ValueType;
					if (valueType == typeof(int))
					{
						stringBuilder.Append(":<int>");
					}
					else if (valueType == typeof(uint))
					{
						stringBuilder.Append(":<uint>");
					}
					else if (valueType == typeof(bool))
					{
						stringBuilder.Append("[+|-]");
					}
					else if (valueType == typeof(string))
					{
						stringBuilder.Append(":<string>");
					}
					else
					{
						stringBuilder.Append(":{");
						bool flag = true;
						FieldInfo[] fields = valueType.GetFields();
						foreach (FieldInfo fieldInfo in fields)
						{
							if (fieldInfo.IsStatic)
							{
								if (flag)
								{
									flag = false;
								}
								else
								{
									stringBuilder.Append('|');
								}
								stringBuilder.Append(fieldInfo.Name);
							}
						}
						stringBuilder.Append('}');
					}
				}
				return stringBuilder.ToString();
			}
		}

		public bool IsRequired => (flags & ArgumentType.Required) != 0;

		public bool SeenValue => seenValue;

		public bool AllowMultiple => (flags & ArgumentType.Multiple) != 0;

		public bool Unique => (flags & ArgumentType.Unique) != 0;

		public Type Type => this.field.FieldType;

		public bool IsCollection => IsCollectionType(Type);

		public bool IsDefault => isDefault;

		public string ValidValues
		{
			get
			{
				return validValues;
			}
			set
			{
				validValues = value;
			}
		}

		public Argument(ArgumentAttribute attribute, FieldInfo field, ErrorReporter reporter)
		{
			longName = LongName(attribute, field);
			explicitShortName = ExplicitShortName(attribute);
			shortName = ShortName(attribute, field);
			hasHelpText = HasHelpText(attribute);
			helpText = HelpText(attribute, field);
			defaultValue = DefaultValue(attribute, field);
			elementType = ElementType(field);
			flags = Flags(attribute, field);
			this.field = field;
			seenValue = false;
			this.reporter = reporter;
			isDefault = attribute != null && attribute is DefaultArgumentAttribute;
			if (IsCollection)
			{
				collectionValues = new ArrayList();
			}
			validValues = ValidValues(attribute, field);
		}

		public bool Finish(object destination)
		{
			if (!SeenValue && HasDefaultValue)
			{
				field.SetValue(destination, DefaultValue);
			}
			if (IsCollection)
			{
				field.SetValue(destination, collectionValues.ToArray(elementType));
			}
			return ReportMissingRequiredArgument();
		}

		private bool ReportMissingRequiredArgument()
		{
			if (IsRequired && !SeenValue)
			{
				if (IsDefault)
				{
					reporter($"Missing required argument '<{LongName}>'.");
				}
				else
				{
					reporter($"Missing required argument '/{LongName}'.");
				}
				return true;
			}
			return false;
		}

		private void ReportDuplicateArgumentValue(string value)
		{
			reporter($"Duplicate '{LongName}' argument '{value}'");
		}

		public bool SetValue(string value, object destination)
		{
			if (SeenValue && !AllowMultiple)
			{
				reporter($"Duplicate '{LongName}' argument");
				return false;
			}
			seenValue = true;
			if (!ParseValue(ValueType, value, out var value2))
			{
				return false;
			}
			if (IsCollection)
			{
				if (Unique && collectionValues.Contains(value2))
				{
					ReportDuplicateArgumentValue(value);
					return false;
				}
				collectionValues.Add(value2);
			}
			else if (validValues != "")
			{
				StringCollection stringCollection = new StringCollection();
				stringCollection.AddRange(validValues.Split('|'));
				if (!stringCollection.Contains(value))
				{
					ReportInvalidValue(value);
					return false;
				}
				field.SetValue(destination, value2);
			}
			else
			{
				field.SetValue(destination, value2);
			}
			return true;
		}

		private void ReportBadArgumentValue(string value)
		{
			reporter($"'{value}' is not a valid value for the '{LongName}' command line option");
		}

		private void ReportInvalidValue(string value)
		{
			reporter(string.Format("'{0}' is not a valid value for the '{1}' command line option. Acceptable values are {2}", value, LongName, ValidValues.Replace("|", ", ")));
		}

		private bool ParseValue(Type type, string stringData, out object value)
		{
			if ((stringData != null || type == typeof(bool)) && (stringData == null || stringData.Length > 0))
			{
				try
				{
					if (type == typeof(string))
					{
						value = stringData;
						return true;
					}
					if (!(type == typeof(bool)))
					{
						if (type == typeof(int))
						{
							value = int.Parse(stringData);
							return true;
						}
						if (type == typeof(uint))
						{
							value = int.Parse(stringData);
							return true;
						}
						value = Enum.Parse(type, stringData, ignoreCase: true);
						return true;
					}
					switch (stringData)
					{
					case null:
					case "+":
						value = true;
						return true;
					case "-":
						value = false;
						return true;
					}
				}
				catch
				{
				}
			}
			ReportBadArgumentValue(stringData);
			value = null;
			return false;
		}

		private void AppendValue(StringBuilder builder, object value)
		{
			if (value is string || value is int || value is uint || value.GetType().IsEnum)
			{
				builder.Append(value.ToString());
				return;
			}
			if (value is bool)
			{
				builder.Append(((bool)value) ? "+" : "-");
				return;
			}
			bool flag = true;
			foreach (object item in (Array)value)
			{
				if (!flag)
				{
					builder.Append(", ");
				}
				AppendValue(builder, item);
				flag = false;
			}
		}

		private string GetValidValues()
		{
			string text = "";
			string text2 = validValues;
			foreach (object obj in text2)
			{
				text += $"\"{obj.ToString()}\" ";
			}
			return text;
		}

		public void ClearShortName()
		{
			shortName = null;
		}
	}

	public const string NewLine = "\r\n";

	private const int STD_OUTPUT_HANDLE = -11;

	private const int spaceBeforeParam = 2;

	private ArrayList arguments;

	private Hashtable argumentMap;

	private Argument defaultArgument;

	private ErrorReporter reporter;

	public bool HasDefaultArgument => defaultArgument != null;

	public static bool ParseArgumentsWithUsage(string[] arguments, object destination)
	{
		return ParseArgumentsWithUsage(arguments, destination, Console.Error.WriteLine);
	}

	public static bool ParseArguments(string[] arguments, object destination)
	{
		return ParseArguments(arguments, destination, Console.Error.WriteLine);
	}

	public static bool ParseArgumentsWithUsage(string[] arguments, object destination, ErrorReporter reporter)
	{
		if (ParseHelp(arguments) || !ParseArguments(arguments, destination, reporter))
		{
			reporter(ArgumentsUsage(destination.GetType()));
			return false;
		}
		return true;
	}

	public static bool ParseArguments(string[] arguments, object destination, ErrorReporter reporter)
	{
		return new Parser(destination.GetType(), reporter).Parse(arguments, destination);
	}

	private static void NullErrorReporter(string message)
	{
	}

	public static bool ParseHelp(string[] args)
	{
		Parser parser = new Parser(typeof(HelpArgument), NullErrorReporter);
		HelpArgument helpArgument = new HelpArgument();
		parser.Parse(args, helpArgument);
		return helpArgument.help;
	}

	public static string ArgumentsUsage(Type argumentType)
	{
		int num = GetConsoleWindowWidth();
		if (num == 0)
		{
			num = 80;
		}
		return ArgumentsUsage(argumentType, num);
	}

	public static string ArgumentsUsage(Type argumentType, int columns)
	{
		return new Parser(argumentType, null).GetUsageString(columns);
	}

	[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetStdHandle(int nStdHandle);

	[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetConsoleScreenBufferInfo(int hConsoleOutput, ref CONSOLE_SCREEN_BUFFER_INFO lpConsoleScreenBufferInfo);

	public static int GetConsoleWindowWidth()
	{
		CONSOLE_SCREEN_BUFFER_INFO lpConsoleScreenBufferInfo = default;
		GetConsoleScreenBufferInfo(GetStdHandle(-11), ref lpConsoleScreenBufferInfo);
		return lpConsoleScreenBufferInfo.dwSize.x;
	}

	public static int IndexOf(StringBuilder text, char value, int startIndex)
	{
		for (int i = startIndex; i < text.Length; i++)
		{
			if (text[i] == value)
			{
				return i;
			}
		}
		return -1;
	}

	public static int LastIndexOf(StringBuilder text, char value, int startIndex)
	{
		for (int num = Math.Min(startIndex, text.Length - 1); num >= 0; num--)
		{
			if (text[num] == value)
			{
				return num;
			}
		}
		return -1;
	}

	public Parser(Type argumentSpecification, ErrorReporter reporter)
	{
		this.reporter = reporter;
		arguments = new ArrayList();
		argumentMap = new Hashtable();
		FieldInfo[] fields = argumentSpecification.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!fieldInfo.IsStatic && !fieldInfo.IsInitOnly && !fieldInfo.IsLiteral)
			{
				ArgumentAttribute attribute = GetAttribute(fieldInfo);
				if (attribute is DefaultArgumentAttribute)
				{
					defaultArgument = new Argument(attribute, fieldInfo, reporter);
				}
				else
				{
					arguments.Add(new Argument(attribute, fieldInfo, reporter));
				}
			}
		}
		foreach (Argument argument3 in arguments)
		{
			argumentMap[argument3.LongName] = argument3;
			if (argument3.ExplicitShortName)
			{
				if (!string.IsNullOrEmpty(argument3.ShortName))
				{
					argumentMap[argument3.ShortName] = argument3;
				}
				else
				{
					argument3.ClearShortName();
				}
			}
		}
		foreach (Argument argument4 in arguments)
		{
			if (!argument4.ExplicitShortName)
			{
				if (!string.IsNullOrEmpty(argument4.ShortName) && !argumentMap.ContainsKey(argument4.ShortName))
				{
					argumentMap[argument4.ShortName] = argument4;
				}
				else
				{
					argument4.ClearShortName();
				}
			}
		}
	}

	private static ArgumentAttribute GetAttribute(FieldInfo field)
	{
		object[] customAttributes = field.GetCustomAttributes(typeof(ArgumentAttribute), inherit: false);
		if (customAttributes.Length == 1)
		{
			return (ArgumentAttribute)customAttributes[0];
		}
		return null;
	}

	private void ReportUnrecognizedArgument(string argument)
	{
		ReportError($"Unrecognized command line argument '{argument}'");
	}

	private void ReportError(string errorMessage)
	{
		if (reporter != null)
		{
			reporter(errorMessage);
		}
	}

	private bool ParseArgumentList(string[] args, object destination)
	{
		bool flag = false;
		if (args != null)
		{
			foreach (string text in args)
			{
				if (text.Length <= 0)
				{
					continue;
				}
				switch (text[0])
				{
				case '-':
				case '/':
				{
					int num = text.IndexOfAny(new char[3] { ':', '+', '-' }, 1);
					string text2 = text.Substring(1, (num == -1) ? (text.Length - 1) : (num - 1));
					string value;
					if (text2.Length + 1 == text.Length)
					{
						value = null;
					}
					else
					{
						value = ((text.Length <= 1 + text2.Length || text[1 + text2.Length] != ':') ? text.Substring(text2.Length + 1) : text.Substring(text2.Length + 2));
					}
					Argument argument = (Argument)argumentMap[text2];
					if (argument == null)
					{
						ReportUnrecognizedArgument(text);
						flag = true;
					}
					else
					{
						flag |= !argument.SetValue(value, destination);
					}
					break;
				}
				case '@':
				{
					flag |= LexFileArguments(text.Substring(1), out var args2);
					flag |= ParseArgumentList(args2, destination);
					break;
				}
				default:
					if (defaultArgument != null)
					{
						flag |= !defaultArgument.SetValue(text, destination);
						break;
					}
					ReportUnrecognizedArgument(text);
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	public bool Parse(string[] args, object destination)
	{
		bool flag = ParseArgumentList(args, destination);
		foreach (Argument argument in arguments)
		{
			flag |= argument.Finish(destination);
		}
		if (defaultArgument != null)
		{
			flag |= defaultArgument.Finish(destination);
		}
		return !flag;
	}

	public string GetUsageString(int screenWidth)
	{
		ArgumentHelpStrings[] allHelpStrings = GetAllHelpStrings();
		int num = 0;
		ArgumentHelpStrings[] array = allHelpStrings;
		for (int i = 0; i < array.Length; i++)
		{
			ArgumentHelpStrings argumentHelpStrings = array[i];
			num = Math.Max(num, argumentHelpStrings.syntax.Length);
		}
		int num2 = num + 2;
		screenWidth = Math.Max(screenWidth, 15);
		int num3 = ((screenWidth >= num2 + 10) ? num2 : 5);
		string newLine = Environment.NewLine;
		StringBuilder stringBuilder = new StringBuilder();
		array = allHelpStrings;
		for (int i = 0; i < array.Length; i++)
		{
			ArgumentHelpStrings argumentHelpStrings2 = array[i];
			int length = argumentHelpStrings2.syntax.Length;
			stringBuilder.Append(argumentHelpStrings2.syntax);
			int currentColumn = length;
			if (length >= num3)
			{
				stringBuilder.Append(newLine);
				currentColumn = 0;
			}
			int num4 = screenWidth - num3;
			int j = 0;
			while (j < argumentHelpStrings2.help.Length)
			{
				stringBuilder.Append(' ', num3 - currentColumn);
				currentColumn = num3;
				int num5 = j + num4;
				if (num5 >= argumentHelpStrings2.help.Length)
				{
					num5 = argumentHelpStrings2.help.Length;
				}
				else
				{
					num5 = argumentHelpStrings2.help.LastIndexOf(' ', num5 - 1, Math.Min(num5 - j, num4));
					if (num5 <= j)
					{
						num5 = j + num4;
					}
				}
				stringBuilder.Append(argumentHelpStrings2.help, j, num5 - j);
				j = num5;
				AddNewLine(newLine, stringBuilder, ref currentColumn);
				for (; j < argumentHelpStrings2.help.Length && argumentHelpStrings2.help[j] == ' '; j++)
				{
				}
			}
			if (argumentHelpStrings2.help.Length == 0)
			{
				stringBuilder.Append(newLine);
			}
		}
		return stringBuilder.ToString();
	}

	private static void AddNewLine(string newLine, StringBuilder builder, ref int currentColumn)
	{
		builder.Append(newLine);
		currentColumn = 0;
	}

	private ArgumentHelpStrings[] GetAllHelpStrings()
	{
		ArgumentHelpStrings[] array = new ArgumentHelpStrings[NumberOfParametersToDisplay()];
		int num = 0;
		foreach (Argument argument in arguments)
		{
			array[num] = GetHelpStrings(argument);
			num++;
		}
		if (defaultArgument != null)
		{
			array[num++] = GetHelpStrings(defaultArgument);
		}
		return array;
	}

	private static ArgumentHelpStrings GetHelpStrings(Argument arg)
	{
		return new ArgumentHelpStrings(arg.SyntaxHelp, arg.FullHelpText);
	}

	private int NumberOfParametersToDisplay()
	{
		int num = arguments.Count;
		if (HasDefaultArgument)
		{
			num++;
		}
		return num;
	}

	private bool LexFileArguments(string fileName, out string[] arguments)
	{
		string text = null;
		try
		{
			using FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
			text = new StreamReader(stream).ReadToEnd();
		}
		catch (Exception ex)
		{
			ReportError($"Error: Can't open command line argument file '{fileName}' : '{ex.Message}'");
			arguments = null;
			return false;
		}
		bool result = false;
		ArrayList arrayList = new ArrayList();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		int i = 0;
		try
		{
			while (true)
			{
				if (char.IsWhiteSpace(text[i]))
				{
					i++;
					continue;
				}
				if (text[i] == '#')
				{
					for (i++; text[i] != '\n'; i++)
					{
					}
					continue;
				}
				do
				{
					if (text[i] == '\\')
					{
						int num = 1;
						i++;
						while (i == text.Length && text[i] == '\\')
						{
							num++;
						}
						if (i == text.Length || text[i] != '"')
						{
							stringBuilder.Append('\\', num);
							continue;
						}
						stringBuilder.Append('\\', num >> 1);
						if ((num & 1) != 0)
						{
							stringBuilder.Append('"');
						}
						else
						{
							flag = !flag;
						}
					}
					else if (text[i] == '"')
					{
						flag = !flag;
						i++;
					}
					else
					{
						stringBuilder.Append(text[i]);
						i++;
					}
				}
				while (!char.IsWhiteSpace(text[i]) | flag);
				arrayList.Add(stringBuilder.ToString());
				stringBuilder.Length = 0;
			}
		}
		catch (IndexOutOfRangeException)
		{
			if (flag)
			{
				ReportError($"Error: Unbalanced '\"' in command line argument file '{fileName}'");
				result = true;
			}
			else if (stringBuilder.Length > 0)
			{
				arrayList.Add(stringBuilder.ToString());
			}
		}
		arguments = (string[])arrayList.ToArray(typeof(string));
		return result;
	}

	private static string LongName(ArgumentAttribute attribute, FieldInfo field)
	{
		if (attribute != null && !attribute.DefaultLongName)
		{
			return attribute.LongName;
		}
		return field.Name;
	}

	private static string ShortName(ArgumentAttribute attribute, FieldInfo field)
	{
		if (attribute is DefaultArgumentAttribute)
		{
			return null;
		}
		if (!ExplicitShortName(attribute))
		{
			return LongName(attribute, field).Substring(0, 1);
		}
		return attribute.ShortName;
	}

	private static string ValidValues(ArgumentAttribute attribute, FieldInfo field)
	{
		return attribute.ValidValues;
	}

	private static string HelpText(ArgumentAttribute attribute, FieldInfo field)
	{
		return attribute?.HelpText;
	}

	private static bool HasHelpText(ArgumentAttribute attribute)
	{
		return attribute?.HasHelpText ?? false;
	}

	private static bool ExplicitShortName(ArgumentAttribute attribute)
	{
		if (attribute != null)
		{
			return !attribute.DefaultShortName;
		}
		return false;
	}

	private static object DefaultValue(ArgumentAttribute attribute, FieldInfo field)
	{
		if (attribute != null && attribute.HasDefaultValue)
		{
			return attribute.DefaultValue;
		}
		return null;
	}

	private static Type ElementType(FieldInfo field)
	{
		if (IsCollectionType(field.FieldType))
		{
			return field.FieldType.GetElementType();
		}
		return null;
	}

	private static ArgumentType Flags(ArgumentAttribute attribute, FieldInfo field)
	{
		if (attribute != null)
		{
			return attribute.Type;
		}
		if (IsCollectionType(field.FieldType))
		{
			return ArgumentType.MultipleUnique;
		}
		return ArgumentType.AtMostOnce;
	}

	private static bool IsCollectionType(Type type)
	{
		return type.IsArray;
	}

	private static bool IsValidElementType(Type type)
	{
		if (type != null)
		{
			if (!(type == typeof(int)) && !(type == typeof(uint)) && !(type == typeof(string)) && !(type == typeof(bool)))
			{
				return type.IsEnum;
			}
			return true;
		}
		return false;
	}
}
