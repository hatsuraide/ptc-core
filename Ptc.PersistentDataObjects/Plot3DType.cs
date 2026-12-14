using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.mathsoft.com/worksheet50")]
public class Plot3DType
{
	private trace3DType[] tracesField;

	private SizeType graphsizeField;

	private axes3Type axesField;

	private plotEquation[] plotEquationsField;

	private MatrixOfDoubles cameraTransformMatrixField;

	private Plot3DTypeCameraType cameraTypeField;

	private bool equalscaleField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("trace3D", IsNullable = false)]
	public trace3DType[] traces
	{
		get
		{
			return tracesField;
		}
		set
		{
			tracesField = value;
		}
	}

	[XmlElement("graph-size", Order = 1)]
	public SizeType graphsize
	{
		get
		{
			return graphsizeField;
		}
		set
		{
			graphsizeField = value;
		}
	}

	[XmlElement(Order = 2)]
	public axes3Type axes
	{
		get
		{
			return axesField;
		}
		set
		{
			axesField = value;
		}
	}

	[XmlArray(Order = 3)]
	[XmlArrayItem("plotEquation", IsNullable = false)]
	public plotEquation[] plotEquations
	{
		get
		{
			return plotEquationsField;
		}
		set
		{
			plotEquationsField = value;
		}
	}

	[XmlElement(Order = 4)]
	public MatrixOfDoubles CameraTransformMatrix
	{
		get
		{
			return cameraTransformMatrixField;
		}
		set
		{
			cameraTransformMatrixField = value;
		}
	}

	[XmlElement(Order = 5)]
	[DefaultValue(Plot3DTypeCameraType.Perspective)]
	public Plot3DTypeCameraType CameraType
	{
		get
		{
			return cameraTypeField;
		}
		set
		{
			cameraTypeField = value;
		}
	}

	[XmlAttribute("equal-scale")]
	[DefaultValue(false)]
	public bool equalscale
	{
		get
		{
			return equalscaleField;
		}
		set
		{
			equalscaleField = value;
		}
	}

	public Plot3DType()
	{
		cameraTypeField = Plot3DTypeCameraType.Perspective;
		equalscaleField = false;
	}
}
