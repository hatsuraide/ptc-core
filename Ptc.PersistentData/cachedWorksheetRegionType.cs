using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class cachedWorksheetRegionType : regionInWhiteboardBase
{
	[Serializable]
	[GeneratedCode("xsd", "4.0.30319.1")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
	[XmlRoot("headers", Namespace = "http://schemas.mathsoft.com/worksheet50", IsNullable = false)]
	public class headersContainer
	{
		private headerFooterRegions headerField;

		private headerFooterRegions firstPageHeaderField;

		[XmlElement("header", Order = 0)]
		public headerFooterRegions header
		{
			get
			{
				return headerField;
			}
			set
			{
				headerField = value;
			}
		}

		[XmlElement("first-page-header", Order = 1)]
		public headerFooterRegions firstPageHeader
		{
			get
			{
				return firstPageHeaderField;
			}
			set
			{
				firstPageHeaderField = value;
			}
		}
	}

	[Serializable]
	[GeneratedCode("xsd", "4.0.30319.1")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(AnonymousType = true, Namespace = "http://schemas.mathsoft.com/worksheet50")]
	[XmlRoot("footers", Namespace = "http://schemas.mathsoft.com/worksheet50", IsNullable = false)]
	public class footersContainer
	{
		private headerFooterRegions footerField;

		private headerFooterRegions firstPageFooterField;

		[XmlElement("footer", Order = 0)]
		public headerFooterRegions footer
		{
			get
			{
				return footerField;
			}
			set
			{
				footerField = value;
			}
		}

		[XmlElement("first-page-footer", Order = 1)]
		public headerFooterRegions firstPageFooter
		{
			get
			{
				return firstPageFooterField;
			}
			set
			{
				firstPageFooterField = value;
			}
		}
	}

	private object itemField;

	private string[] mc14conversionlossannotationsField;

	public static readonly Type[] SupportedTypes = new Type[8]
	{
		typeof(AreaType),
		typeof(chartComponentType),
		typeof(excelComponentType),
		typeof(mathType),
		typeof(includeWorksheetType),
		typeof(solveBlockType),
		typeof(worksheetRegionTypeSpectable),
		typeof(textType)
	};

	[XmlElement("Area", typeof(AreaType), Order = 0)]
	[XmlElement("ProtectedItem", typeof(ProtectedItemType), Order = 0)]
	[XmlElement("chartComponent", typeof(chartComponentType), Order = 0)]
	[XmlElement("excelComponent", typeof(excelComponentType), Order = 0)]
	[XmlElement("math", typeof(mathType), Order = 0)]
	[XmlElement("reference", typeof(includeWorksheetType), Order = 0)]
	[XmlElement("solveblock", typeof(solveBlockType), Order = 0)]
	[XmlElement("spec-table", typeof(worksheetRegionTypeSpectable), Order = 0)]
	[XmlElement("text", typeof(textType), Order = 0)]
	public override object Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}

	[XmlArray("mc14-conversion-loss-annotations", Order = 1)]
	[XmlArrayItem("annotation", IsNullable = false)]
	public override string[] mc14conversionlossannotations
	{
		get
		{
			return mc14conversionlossannotationsField;
		}
		set
		{
			mc14conversionlossannotationsField = value;
		}
	}
}
