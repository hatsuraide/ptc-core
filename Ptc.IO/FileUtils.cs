using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using Ptc.License;
using Ptc.Services;

namespace Ptc.IO;

public class FileUtils
{
	public const string MathcadPrimeRegSubKey = "Software\\PTC\\Mathcad Prime";

	public const string MathcadPrime1RegSubKey = "Software\\PTC\\Mathcad Prime\\Mathcad Prime 1.0";

	public const string AppDataMathcadPrimeOldFolderName = "Mathcad Prime";

	public const string AppDataEngNbFolderName = "Engineering Notebook";

	public static int FindHighestNumberedFileName(string folder, string baseFileName, bool numberIsLastExtension, out string foundFileName)
	{
		int num = -1;
		foundFileName = null;
		IFileOperationsProvider fileOperationsProvider = new FileOperationsProvider();
		DebugTools.DevAssert(fileOperationsProvider.DirectoryExists(folder), null);
		string text = (numberIsLastExtension ? string.Empty : fileOperationsProvider.GetExtension(baseFileName));
		string filter = baseFileName.Remove(baseFileName.Length - text.Length) + "*" + text;
		try
		{
			string[] files = fileOperationsProvider.GetFiles(folder, filter);
			foreach (string text2 in files)
			{
				string path = ((!numberIsLastExtension) ? Path.GetFileNameWithoutExtension(text2) : text2);
				path = Path.GetExtension(path).TrimStart('.');
				try
				{
					int num2 = ((!baseFileName.Equals(Path.GetFileName(text2))) ? int.Parse(path) : 0);
					if (num2 > num)
					{
						num = num2;
						foundFileName = text2;
					}
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
			}
		}
		catch (Exception)
		{
		}
		return num;
	}

	public static string GetFileNameWithNumber(string baseFileName, int number, bool numberIsLastExtension)
	{
		DebugTools.DevAssert(number >= 0, null);
		if (number == 0)
		{
			return baseFileName;
		}
		IFileOperationsProvider fileOperationsProvider = new FileOperationsProvider();
		string text = (numberIsLastExtension ? string.Empty : fileOperationsProvider.GetExtension(baseFileName));
		string text2 = "." + number + text;
		return baseFileName.Remove(baseFileName.Length - text.Length) + text2;
	}

	public static string GetNextNumberedFileName(string folder, string baseFileName, bool numberIsLastExtension)
	{
		int number = 1 + FindHighestNumberedFileName(folder, baseFileName, numberIsLastExtension, out var _);
		string fileNameWithNumber = GetFileNameWithNumber(baseFileName, number, numberIsLastExtension);
		return Path.Combine(folder, fileNameWithNumber);
	}

	public static string GetLocalConfigFolderPath(bool useAssemblyVersionInConfigPath = false)
	{
		return GetLocalApplicationDataPath(useAssemblyVersionInConfigPath);
	}

	public static string GetCommonConfigFolderPath(bool useAssemblyVersionInConfigPath = false)
	{
		return GetCommonApplicationDataPath(useAssemblyVersionInConfigPath);
	}

	public static string EvaluateRelativePath(string mainDirPath, string absoluteFilePath, bool stripSingleLeadingDot)
	{
		string[] array = mainDirPath.TrimEnd(Path.DirectorySeparatorChar).Split(Path.DirectorySeparatorChar);
		string[] array2 = absoluteFilePath.TrimEnd(Path.DirectorySeparatorChar).Split(Path.DirectorySeparatorChar);
		int i;
		for (i = 0; i < Math.Min(array.Length, array2.Length) && array[i].ToLower().Equals(array2[i].ToLower()); i++)
		{
		}
		if (i == 0)
		{
			return absoluteFilePath;
		}
		string text = ((i < array.Length) ? ".." : ".");
		char reference;
		for (int j = i + 1; j < array.Length; j++)
		{
			ReadOnlySpan<char> readOnlySpan = text;
			reference = Path.DirectorySeparatorChar;
			text = string.Concat(readOnlySpan, new ReadOnlySpan<char>(in reference), "..");
		}
		for (int k = i; k < array2.Length; k++)
		{
			ReadOnlySpan<char> readOnlySpan2 = text;
			reference = Path.DirectorySeparatorChar;
			text = string.Concat(readOnlySpan2, new ReadOnlySpan<char>(in reference), array2[k]);
		}
		if (stripSingleLeadingDot)
		{
			reference = '.';
			string text2 = string.Concat(new ReadOnlySpan<char>(in reference), new ReadOnlySpan<char>(Path.DirectorySeparatorChar));
			if (text.StartsWith(text2))
			{
				text = text.Substring(text2.Length);
			}
		}
		return text;
	}

	private static string GetAppDataPathWithBase(string appDataPathBase, bool useAssemblyVersionInConfigPath = false)
	{
		Assembly element = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
		string company = ((AssemblyCompanyAttribute)Attribute.GetCustomAttribute(element, typeof(AssemblyCompanyAttribute))).Company;
		string text = ((AssemblyProductAttribute)Attribute.GetCustomAttribute(element, typeof(AssemblyProductAttribute))).Product;
		if (text == "PTC Mathcad Prime")
		{
			text = GetProductNamePerVariant();
		}
		string text2 = Path.Combine(Path.Combine(appDataPathBase, company), text);
		if (useAssemblyVersionInConfigPath)
		{
			string version = ((AssemblyVersionAttribute)Attribute.GetCustomAttribute(element, typeof(AssemblyVersionAttribute))).Version;
			text2 = Path.Combine(text2, version);
		}
		return text2;
	}

	private static string GetProductNamePerVariant()
	{
		if (LicenseManager.Instance != null && (ApplicationVariant.IsEngNb == true || ApplicationVariant.IsEngNbPlus == true))
		{
			return "Engineering Notebook";
		}
		return "Mathcad Prime";
	}

	public static string GetApplicationDataPath()
	{
		return GetAppDataPathWithBase(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
	}

	public static string GetLocalApplicationDataPath(bool useAssemblyVersionInConfigPath = false)
	{
		return GetAppDataPathWithBase(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), useAssemblyVersionInConfigPath);
	}

	public static string GetCommonApplicationDataPath(bool useAssemblyVersionInConfigPath = false)
	{
		return GetAppDataPathWithBase(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), useAssemblyVersionInConfigPath);
	}

	public static string GetAssemblyFolder(Assembly asm)
	{
		if (asm == null)
		{
			return null;
		}
		return Path.GetDirectoryName(new Uri(asm.CodeBase).LocalPath);
	}

	public static bool IsLocalIpAddress(string host)
	{
		try
		{
			IPAddress[] hostAddresses = Dns.GetHostAddresses(host);
			IPAddress[] hostAddresses2 = Dns.GetHostAddresses(Dns.GetHostName());
			return hostAddresses.Any(IPAddress.IsLoopback) || hostAddresses.Intersect(hostAddresses2).IsNotEmpty();
		}
		catch (Exception ex)
		{
			DebugTools.FailAssertion(ex.Message);
			return false;
		}
	}
}
