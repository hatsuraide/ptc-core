using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ptc;

public static class MsiHelper
{
	public enum InstallProperty
	{
		VersionString,
		ProductName,
		InstallDate
	}

	public static readonly Guid MathcadConverterUpgradeCode = new Guid("{B9AAFA82-4943-43DE-96F9-E764492972A5}");

	public static readonly Guid Mathcad15UpgradeCode = new Guid("{9848B3F8-BB46-4678-A786-DB06BB6C637E}");

	public static readonly Guid MathcadPrimeUpgradeCode = new Guid("{4C14DAE9-CB4C-4fbf-B892-FBCC8B3709C5}");

	public static readonly Guid ProductCodeMathcadPrime12_0_0_1 = new Guid("{642D8DAA-571F-4BE8-90DC-5FDC64071023}");

	public static readonly Guid MathcadCurrentReleaseProductCode = ProductCodeMathcadPrime12_0_0_1;

	private const int ERROR_SUCCESS = 0;

	private const int ERROR_MORE_DATA = 234;

	[DllImport("msi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern uint MsiEnumRelatedProducts(string lpUpgradeCode, uint dwReserved, uint iProductIndex, [Out] StringBuilder lpProductBuf);

	[DllImport("msi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern uint MsiGetProductInfo(string szProduct, string szProperty, [Out] StringBuilder lpValueBuf, ref int pcchValueBuf);

	private static string GuidToString(Guid guid)
	{
		return guid.ToString("B");
	}

	public static IList<Guid> EnumRelatedProducts(Guid upgradeCode)
	{
		List<Guid> list = new List<Guid>();
		uint num = 0u;
		StringBuilder stringBuilder = new StringBuilder(39);
		while (MsiEnumRelatedProducts(GuidToString(upgradeCode), 0u, num++, stringBuilder) == 0)
		{
			list.Add(new Guid(stringBuilder.ToString()));
		}
		return list;
	}

	public static string GetProductInfo(Guid productCode, InstallProperty property)
	{
		string szProduct = GuidToString(productCode);
		string szProperty = property.ToString();
		int pcchValueBuf = 512;
		StringBuilder stringBuilder = new StringBuilder(pcchValueBuf);
		uint num = MsiGetProductInfo(szProduct, szProperty, stringBuilder, ref pcchValueBuf);
		if (num == 234 && ++pcchValueBuf < stringBuilder.MaxCapacity)
		{
			stringBuilder.Capacity = pcchValueBuf;
			num = MsiGetProductInfo(szProduct, szProperty, stringBuilder, ref pcchValueBuf);
		}
		if (num != 0)
		{
			return null;
		}
		return stringBuilder.ToString();
	}
}
