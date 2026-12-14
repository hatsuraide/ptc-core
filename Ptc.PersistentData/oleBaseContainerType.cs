using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Xml.Serialization;
using Ptc.PersistentDataObjects;
using Ptc.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[XmlInclude(typeof(chartContainerType))]
[XmlInclude(typeof(oleObjectRegionType))]
[XmlInclude(typeof(excelContainerType))]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public abstract class oleBaseContainerType : IS11NConsumer, IHasS11NProvider
{
	private SizeType oleViewportSizeField;

	private string itemidrefField;

	[XmlElement(Order = 0)]
	public SizeType OleViewportSize
	{
		get
		{
			return oleViewportSizeField;
		}
		set
		{
			oleViewportSizeField = value;
		}
	}

	[XmlIgnore]
	public string StorageFileName { private get; set; }

	[XmlIgnore]
	public IS11NProvider S11NProvider { get; set; }

	[XmlAttribute("item-idref")]
	public string itemidref
	{
		get
		{
			if (string.IsNullOrEmpty(itemidrefField))
			{
				itemidrefField = S11NProvider.PackExternalObjectExt(StorageFileName, null, ExternalObjectType);
			}
			return itemidrefField;
		}
		set
		{
			itemidrefField = value;
		}
	}

	protected abstract ExternalObjectType ExternalObjectType { get; }

	protected Size GetOleViewportSize()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (OleViewportSize != null)
		{
			return new Size(OleViewportSize.width, OleViewportSize.height);
		}
		return Size.Empty;
	}

	protected void CopyFrom(IOleSizeData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Size oleViewportSize = data.OleViewportSize;
		if (!oleViewportSize.IsEmpty)
		{
			SizeType sizeType = new SizeType();
			oleViewportSize = data.OleViewportSize;
			sizeType.width = oleViewportSize.Width;
			oleViewportSize = data.OleViewportSize;
			sizeType.height = oleViewportSize.Height;
			OleViewportSize = sizeType;
		}
	}
}
