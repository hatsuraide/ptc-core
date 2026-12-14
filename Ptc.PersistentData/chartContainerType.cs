using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Xml.Serialization;
using Ptc.Serialization;

namespace Ptc.PersistentData;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class chartContainerType : oleBaseContainerType, IOleObjectPersistentData, IOleSizeData
{
	private IntegerSizeType sizeInPixelsField;

	[XmlElement(Order = 0)]
	public IntegerSizeType SizeInPixels
	{
		get
		{
			return sizeInPixelsField;
		}
		set
		{
			sizeInPixelsField = value;
		}
	}

	protected override ExternalObjectType ExternalObjectType => ExternalObjectType.Chart;

	public bool AutoResize => false;

	Size IOleSizeData.OleViewportSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return GetOleViewportSize();
		}
	}

	[XmlIgnore]
	public bool HasFakeOleViewportSize => false;

	public chartContainerType(IOleSizeData sizeData)
	{
		DebugTools.DevAssert(!sizeData.AutoResize, null);
		DebugTools.DevAssert(!sizeData.HasFakeOleViewportSize, null);
		CopyFrom(sizeData);
	}

	public chartContainerType()
	{
	}
}
