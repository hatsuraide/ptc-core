using System;
using System.Reflection;
using System.Xml;
using Ptc.License;
using Ptc.PersistentDataObjects;
using Ptc.Services;

namespace Ptc.Xml;

public static class XmlWorksheetData
{
	public static XmlNamespaceManager McdxNameSpaceManager = createMcdxNamespaceManager(null);

	public static XmlNamespaceManager Mathcad14NameSpaceManager = createMathcad14NamespaceManager(null);

	public const string worksheet30 = "http://schemas.mathsoft.com/worksheet30";

	public const string worksheet50 = "http://schemas.mathsoft.com/worksheet50";

	public const string xmlSchemaInstance = "http://www.w3.org/2001/XMLSchema-instance";

	public const string markupCompatibility = "http://schemas.openxmlformats.org/markup-compatibility/2006";

	public const string officeDocumentRelationships = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

	public const string packageRelationship = "http://schemas.openxmlformats.org/package/2006/relationships";

	public const string math30 = "http://schemas.mathsoft.com/math30";

	public const string math50 = "http://schemas.mathsoft.com/math50";

	public const string units10 = "http://schemas.mathsoft.com/units10";

	public const string provenance10 = "http://schemas.mathsoft.com/provenance10";

	public const string calculation10 = "http://schemas.ptc.com/mathcad/settings/calculation10";

	public const string presentation10 = "http://schemas.ptc.com/mathcad/settings/presentation10";

	public const string aliasPrefix = "http://www.w3.org/2000/xmlns/";

	public const string xmlns = "xmlns";

	public const string xamlPresentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";

	public const string xsi = "xsi";

	public const string ve = "ve";

	public const string r = "r";

	public const string ws = "ws";

	public const string ml = "ml";

	public const string u = "u";

	public const string p = "p";

	public const string cl = "cl";

	public static readonly Version CurrentAppVersion = AppVersionProvider.CurrentAppVersion;

	public static readonly Version CurrentFormatVersion = AppVersionProvider.CurrentFormatVersion;

	public static readonly Version CurrentEngNbVersion = AppVersionProvider.CurrentEngNbVersion;

	public const string MathcadPrime = "MathcadPrime";

	public const string ProductName = "PTC Mathcad";

	public const string EngNbProductName = "Creo Engineering Notebook";

	public const string EngNbPlusProductName = "Creo+ Engineering Notebook";

	public const string OptionsName = "Options";

	public static readonly string AppVersionName = $"Prime {CurrentAppVersion}";

	private static string _stream;

	private static string _buildId;

	public static readonly propertiesTypeSerializationVersionArchitecture Architecture = (Environment.Is64BitProcess ? propertiesTypeSerializationVersionArchitecture.x64 : propertiesTypeSerializationVersionArchitecture.x86);

	public static string Stream
	{
		get
		{
			if (_stream == null)
			{
				_stream = ((Attribute.GetCustomAttribute(Assembly.GetExecutingAssembly(), typeof(AssemblyStreamAttribute)) is AssemblyStreamAttribute { Stream: not null } assemblyStreamAttribute) ? assemblyStreamAttribute.Stream : "Not Specified");
			}
			return _stream;
		}
	}

	public static string BuildId
	{
		get
		{
			if (_buildId == null)
			{
				_buildId = ((Attribute.GetCustomAttribute(Assembly.GetExecutingAssembly(), typeof(AssemblyBuildIdAttribute)) is AssemblyBuildIdAttribute { BuildId: not null } assemblyBuildIdAttribute) ? assemblyBuildIdAttribute.BuildId : string.Empty);
			}
			if (!string.IsNullOrEmpty(_buildId))
			{
				return _buildId;
			}
			return null;
		}
	}

	public static string VersionName
	{
		get
		{
			if (LicenseManager.Instance != null && (ApplicationVariant.IsEngNb == true || ApplicationVariant.IsEngNbPlus == true))
			{
				return CurrentEngNbVersion.ToString();
			}
			return AppVersionName;
		}
	}

	public static XmlNamespaceManager createMcdxNamespaceManager(XmlDocument xmlDocument)
	{
		if (xmlDocument == null)
		{
			xmlDocument = new XmlDocument();
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace(string.Empty, "http://schemas.mathsoft.com/worksheet50");
		xmlNamespaceManager.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
		xmlNamespaceManager.AddNamespace("ve", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceManager.AddNamespace("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
		xmlNamespaceManager.AddNamespace("ws", "http://schemas.mathsoft.com/worksheet50");
		xmlNamespaceManager.AddNamespace("cl", "http://schemas.ptc.com/mathcad/settings/calculation10");
		AddMcdxMLNamespaces(xmlNamespaceManager);
		return xmlNamespaceManager;
	}

	public static XmlNamespaceManager createMathcad14NamespaceManager(XmlDocument xmlDocument)
	{
		if (xmlDocument == null)
		{
			xmlDocument = new XmlDocument();
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace(string.Empty, "http://schemas.mathsoft.com/worksheet30");
		xmlNamespaceManager.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
		xmlNamespaceManager.AddNamespace("ve", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		xmlNamespaceManager.AddNamespace("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
		xmlNamespaceManager.AddNamespace("ws", "http://schemas.mathsoft.com/worksheet30");
		AddMathcad14MLNamespaces(xmlNamespaceManager);
		return xmlNamespaceManager;
	}

	public static void AddMathcad14MLNamespaces(XmlNamespaceManager nmsmgr)
	{
		nmsmgr.AddNamespace("ml", "http://schemas.mathsoft.com/math30");
		nmsmgr.AddNamespace("u", "http://schemas.mathsoft.com/units10");
		nmsmgr.AddNamespace("p", "http://schemas.mathsoft.com/provenance10");
	}

	public static void AddMcdxMLNamespaces(XmlNamespaceManager nmsmgr)
	{
		nmsmgr.AddNamespace("ml", "http://schemas.mathsoft.com/math50");
		nmsmgr.AddNamespace("u", "http://schemas.mathsoft.com/units10");
		nmsmgr.AddNamespace("p", "http://schemas.mathsoft.com/provenance10");
	}

	public static XmlElement CreateMathcad14MLElement(XmlDocument document, string localName)
	{
		return CreateMLElement(document, localName, "http://schemas.mathsoft.com/math30");
	}

	public static XmlElement CreateMLElement(XmlDocument document, string localName, string namespaceURI)
	{
		return document.CreateElement("ml", localName, namespaceURI);
	}

	public static XmlElement CreateMcdxMLElement(XmlDocument document, string localName)
	{
		return CreateMLElement(document, localName, "http://schemas.mathsoft.com/math50");
	}

	public static XmlNode XmlElementFromString(string xml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xml);
		return xmlDocument.DocumentElement;
	}
}
