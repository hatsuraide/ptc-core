using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Xml.Serialization;
using Ptc.PersistentData;
using Ptc.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[XmlInclude(typeof(cachedWorksheetRegionType))]
[XmlInclude(typeof(headerFooterRegionType))]
[XmlInclude(typeof(chartComponentRegionType))]
[XmlInclude(typeof(excelComponentRegionType))]
[XmlInclude(typeof(solveBlockRegionType))]
[XmlInclude(typeof(worksheetRegionType))]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public abstract class regionInWhiteboardBase : regionBase, IRegionInWhiteboardType, IRegionType, IS11NConsumer, IHasS11NProvider, IS11NProvider, IBaseS11NProvider, IHasPreSerialize
{
	private double topField;

	private double leftField;

	[XmlAttribute]
	public double top
	{
		get
		{
			return topField;
		}
		set
		{
			topField = value;
		}
	}

	[XmlAttribute]
	public double left
	{
		get
		{
			return leftField;
		}
		set
		{
			leftField = value;
		}
	}

	[XmlIgnore]
	public Point Location
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return new Point(left, top);
		}
		set
		{
			left = value.X;
			top = value.Y;
		}
	}

	[XmlIgnore]
	public double MC15TopOffset { get; set; }

	public double MC15Top
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			Point location = Location;
			return location.Y - MC15TopOffset;
		}
	}
}
