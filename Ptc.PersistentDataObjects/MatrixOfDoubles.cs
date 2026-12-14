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
public class MatrixOfDoubles
{
	private double[] cellsField;

	private string rowsField;

	private string columnsField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("Cell", IsNullable = false)]
	public double[] Cells
	{
		get
		{
			return cellsField;
		}
		set
		{
			cellsField = value;
		}
	}

	[XmlAttribute(DataType = "positiveInteger")]
	public string Rows
	{
		get
		{
			return rowsField;
		}
		set
		{
			rowsField = value;
		}
	}

	[XmlAttribute(DataType = "positiveInteger")]
	public string Columns
	{
		get
		{
			return columnsField;
		}
		set
		{
			columnsField = value;
		}
	}
}
