using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.6.1055.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/calculation10")]
public class calculationCalculationBehavior
{
	private bool stringsuseoriginField;

	private bool automaticrecalculationField;

	private bool matrixstrictsingularitycheckField;

	private bool optimizeexpressionsField;

	private bool exactbooleanField;

	private bool unitsinsymbolicsField;

	private bool constantsinsymbolicsField;

	private bool binocthexmodeField;

	private calculationCalculationBehaviorZerooverzero zerooverzeroField;

	private SymbolicEngineType symbolicengineField;

	[XmlAttribute("strings-use-origin")]
	[DefaultValue(false)]
	public bool stringsuseorigin
	{
		get
		{
			return stringsuseoriginField;
		}
		set
		{
			stringsuseoriginField = value;
		}
	}

	[XmlAttribute("automatic-recalculation")]
	[DefaultValue(true)]
	public bool automaticrecalculation
	{
		get
		{
			return automaticrecalculationField;
		}
		set
		{
			automaticrecalculationField = value;
		}
	}

	[XmlAttribute("matrix-strict-singularity-check")]
	[DefaultValue(false)]
	public bool matrixstrictsingularitycheck
	{
		get
		{
			return matrixstrictsingularitycheckField;
		}
		set
		{
			matrixstrictsingularitycheckField = value;
		}
	}

	[XmlAttribute("optimize-expressions")]
	[DefaultValue(false)]
	public bool optimizeexpressions
	{
		get
		{
			return optimizeexpressionsField;
		}
		set
		{
			optimizeexpressionsField = value;
		}
	}

	[XmlAttribute("exact-boolean")]
	[DefaultValue(false)]
	public bool exactboolean
	{
		get
		{
			return exactbooleanField;
		}
		set
		{
			exactbooleanField = value;
		}
	}

	[XmlAttribute("units-in-symbolics")]
	[DefaultValue(false)]
	public bool unitsinsymbolics
	{
		get
		{
			return unitsinsymbolicsField;
		}
		set
		{
			unitsinsymbolicsField = value;
		}
	}

	[XmlAttribute("constants-in-symbolics")]
	[DefaultValue(false)]
	public bool constantsinsymbolics
	{
		get
		{
			return constantsinsymbolicsField;
		}
		set
		{
			constantsinsymbolicsField = value;
		}
	}

	[XmlAttribute("bin-oct-hex-mode")]
	[DefaultValue(false)]
	public bool binocthexmode
	{
		get
		{
			return binocthexmodeField;
		}
		set
		{
			binocthexmodeField = value;
		}
	}

	[XmlAttribute("zero-over-zero")]
	[DefaultValue(calculationCalculationBehaviorZerooverzero.error)]
	public calculationCalculationBehaviorZerooverzero zerooverzero
	{
		get
		{
			return zerooverzeroField;
		}
		set
		{
			zerooverzeroField = value;
		}
	}

	[XmlAttribute("symbolic-engine")]
	[DefaultValue(SymbolicEngineType.unset)]
	public SymbolicEngineType symbolicengine
	{
		get
		{
			return symbolicengineField;
		}
		set
		{
			symbolicengineField = value;
		}
	}

	public calculationCalculationBehavior()
	{
		stringsuseoriginField = false;
		automaticrecalculationField = true;
		matrixstrictsingularitycheckField = false;
		optimizeexpressionsField = false;
		exactbooleanField = false;
		unitsinsymbolicsField = false;
		constantsinsymbolicsField = false;
		binocthexmodeField = false;
		zerooverzeroField = calculationCalculationBehaviorZerooverzero.error;
		symbolicengineField = SymbolicEngineType.unset;
	}
}
