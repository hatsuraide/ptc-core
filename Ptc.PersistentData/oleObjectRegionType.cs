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
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class oleObjectRegionType : oleBaseContainerType, IOleObjectPersistentData, IOleSizeData
{
	private bool autoResizeField;

	[XmlAttribute]
	public bool AutoResize
	{
		get
		{
			return autoResizeField;
		}
		set
		{
			autoResizeField = value;
		}
	}

	protected override ExternalObjectType ExternalObjectType => ExternalObjectType.Ole;

	Size IOleSizeData.OleViewportSize
	{
		get
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			Size? fakeOleViewportSize = FakeOleViewportSize;
			if (!fakeOleViewportSize.HasValue)
			{
				if (OleViewportSize != null)
				{
					return new Size(OleViewportSize.width, OleViewportSize.height);
				}
				return Size.Empty;
			}
			return fakeOleViewportSize.GetValueOrDefault();
		}
	}

	[XmlIgnore]
	public Size? FakeOleViewportSize { get; set; }

	[XmlIgnore]
	public bool HasFakeOleViewportSize => FakeOleViewportSize.HasValue;

	public oleObjectRegionType(IOleSizeData sizeData)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (sizeData.HasFakeOleViewportSize)
		{
			OleViewportSize = new SizeType
			{
				width = 0.0,
				height = 0.0
			};
			FakeOleViewportSize = sizeData.OleViewportSize;
		}
		else
		{
			CopyFrom(sizeData);
			FakeOleViewportSize = null;
		}
		AutoResize = sizeData.AutoResize;
	}

	public oleObjectRegionType()
	{
	}
}
