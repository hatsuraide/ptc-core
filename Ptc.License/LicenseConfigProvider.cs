using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Ptc.License;

public class LicenseConfigProvider
{
	private static class XmlNodeNames
	{
		public const string LicenseConfigElemName = "LicenseConfig";

		public const string LicenseCodesElemName = "LicenseCodes";

		public const string HashCodeElemName = "HashCode";

		public const string ProductCodeElemName = "ProductCode";
	}

	public static string LicenseConfigFilePath => Path.Combine(UserSettingsProvider.CommonConfigFolderName, "License.config");

	public static void SetProductCode(string hashCode, string productCode)
	{
		try
		{
			XDocument configDoc = (File.Exists(LicenseConfigFilePath) ? XDocument.Load(LicenseConfigFilePath, LoadOptions.None) : null);
			SetProductCode(hashCode, productCode, ref configDoc);
			configDoc.Save(LicenseConfigFilePath);
		}
		catch (Exception ex)
		{
			DebugTools.FailAssertion(ex.Message);
		}
	}

	public static void SetProductCode(string hashCode, string productCode, ref XDocument configDoc)
	{
		if (configDoc == null)
		{
			configDoc = new XDocument(new XElement("LicenseConfig"));
		}
		XElement productCodeElement = GetProductCodeElement(hashCode, configDoc, out var matchingCodesElem);
		if (productCodeElement != null)
		{
			string value = productCodeElement.Value;
			productCodeElement.Value = productCode;
			DebugTools.DevAssert(value == productCode, "ProductCode doesn't match: was {0}, now {1}", value, productCode);
		}
		else if (matchingCodesElem != null)
		{
			matchingCodesElem.SetElementValue("ProductCode", productCode);
			DebugTools.FailAssertion("No ProductCode element");
		}
		else if (DebugTools.AssertNotNull(configDoc.Root, null).Passed)
		{
			matchingCodesElem = new XElement("LicenseCodes");
			matchingCodesElem.SetElementValue("HashCode", hashCode);
			matchingCodesElem.SetElementValue("ProductCode", productCode);
			configDoc.Root.Add(matchingCodesElem);
		}
	}

	public static string GetProductCode(IList<string> hashCodes)
	{
		if (!File.Exists(LicenseConfigFilePath))
		{
			return null;
		}
		try
		{
			return GetProductCode(hashCodes, XDocument.Load(LicenseConfigFilePath, LoadOptions.None));
		}
		catch (Exception ex)
		{
			DebugTools.FailAssertion(ex.Message);
			return null;
		}
	}

	public static string GetProductCode(IList<string> hashCodes, XDocument configDoc)
	{
		if (DebugTools.DevAssert(hashCodes.IsNotEmpty(), "hashCode is null or empty").Failed || DebugTools.AssertNotNull(configDoc, "configDoc is null").Failed)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string hashCode in hashCodes)
		{
			XElement productCodeElement = GetProductCodeElement(hashCode, configDoc, out var _);
			if (productCodeElement != null)
			{
				string value = productCodeElement.Value;
				if (DebugTools.AssertNotNull(value, "productCodeElem.Value is null for '{0}'", hashCode).Passed && !dictionary.ContainsKey(value))
				{
					dictionary.Add(productCodeElement.Value, hashCode);
				}
			}
		}
		DebugTools.DevAssert(dictionary.Count < 2, null);
		if (!dictionary.IsNullOrEmpty())
		{
			return dictionary.Keys.First();
		}
		return null;
	}

	private static XElement GetProductCodeElement(string hashCode, XDocument configDoc, out XElement matchingCodesElem)
	{
		matchingCodesElem = null;
		if (DebugTools.AssertNotNull(configDoc, "configDoc is null").Failed || DebugTools.AssertNotNull(configDoc.Root, "root is null").Failed)
		{
			return null;
		}
		Func<XElement, bool> predicate = (XElement codeElem) =>
		{
			XElement xElement = codeElem.Element("HashCode");
			return xElement != null && HashCodesEqual(hashCode, xElement.Value);
		};
		matchingCodesElem = configDoc.Root.Elements("LicenseCodes").FirstOrDefault(predicate);
		if (matchingCodesElem != null)
		{
			return matchingCodesElem.Element("ProductCode");
		}
		return null;
	}

	public static bool HashCodesEqual(string first, string second)
	{
		if (DebugTools.AssertNotNull(first, "first is null").Failed || DebugTools.AssertNotNull(second, "second is null").Failed)
		{
			return false;
		}
		Func<string, string> func = (string input) => Regex.Replace(input, "\\s", string.Empty);
		return func(first).Equals(func(second), StringComparison.InvariantCultureIgnoreCase);
	}
}
