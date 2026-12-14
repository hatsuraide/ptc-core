using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Xml.Serialization;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/presentation10")]
public class presentationPageModel
{
	private bool showpageframeField;

	private bool showheaderframeField;

	private bool showfooterframeField;

	private float pagewidthField;

	private float pageheightField;

	private presentationPageModelPapercode papercodeField;

	private presentationPageModelGridsize gridsizeField;

	private presentationPageModelOrientation orientationField;

	private string pagemarginField;

	private presentationPageModelMargintype margintypeField;

	private bool showgridField;

	private bool issolveblocklabelvisibleField;

	private bool showhfgridField;

	private bool useMajorGridLinesField;

	private bool useHFMajorGridLinesField;

	private bool printsinglepagewidthField;

	private BackgroundType plotbackgroundtypeField;

	private bool showinputoutputtagField;

	private bool oleobjectpreserveaspectratioField;

	private bool spellcheckenabledField;

	private string startingpagenumberField;

	private string totalpagesoffsetField;

	private bool isfirstpageheaderfooterdifferentField;

	private Thickness? _pageMargin;

	private static readonly ThicknessConverter _thicknessConverter = new ThicknessConverter();

	[XmlAttribute("show-page-frame")]
	[DefaultValue(false)]
	public bool showpageframe
	{
		get
		{
			return showpageframeField;
		}
		set
		{
			showpageframeField = value;
		}
	}

	[XmlAttribute("show-header-frame")]
	[DefaultValue(false)]
	public bool showheaderframe
	{
		get
		{
			return showheaderframeField;
		}
		set
		{
			showheaderframeField = value;
		}
	}

	[XmlAttribute("show-footer-frame")]
	[DefaultValue(false)]
	public bool showfooterframe
	{
		get
		{
			return showfooterframeField;
		}
		set
		{
			showfooterframeField = value;
		}
	}

	[XmlAttribute("page-width")]
	[DefaultValue(typeof(float), "0")]
	public float pagewidth
	{
		get
		{
			return pagewidthField;
		}
		set
		{
			pagewidthField = value;
		}
	}

	[XmlAttribute("page-height")]
	[DefaultValue(typeof(float), "0")]
	public float pageheight
	{
		get
		{
			return pageheightField;
		}
		set
		{
			pageheightField = value;
		}
	}

	[XmlAttribute("paper-code")]
	[DefaultValue(presentationPageModelPapercode.Letter)]
	public presentationPageModelPapercode papercode
	{
		get
		{
			return papercodeField;
		}
		set
		{
			papercodeField = value;
		}
	}

	[XmlAttribute("grid-size")]
	[DefaultValue(presentationPageModelGridsize.Standard)]
	public presentationPageModelGridsize gridsize
	{
		get
		{
			return gridsizeField;
		}
		set
		{
			gridsizeField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(presentationPageModelOrientation.Portrait)]
	public presentationPageModelOrientation orientation
	{
		get
		{
			return orientationField;
		}
		set
		{
			orientationField = value;
		}
	}

	[XmlAttribute("page-margin")]
	public string pagemargin
	{
		get
		{
			return pagemarginField;
		}
		set
		{
			pagemarginField = value;
		}
	}

	[XmlAttribute("margin-type")]
	[DefaultValue(presentationPageModelMargintype.Standard)]
	public presentationPageModelMargintype margintype
	{
		get
		{
			return margintypeField;
		}
		set
		{
			margintypeField = value;
		}
	}

	[XmlAttribute("show-grid")]
	[DefaultValue(true)]
	public bool showgrid
	{
		get
		{
			return showgridField;
		}
		set
		{
			showgridField = value;
		}
	}

	[XmlAttribute("is-solve-block-label-visible")]
	[DefaultValue(true)]
	public bool issolveblocklabelvisible
	{
		get
		{
			return issolveblocklabelvisibleField;
		}
		set
		{
			issolveblocklabelvisibleField = value;
		}
	}

	[XmlAttribute("show-hf-grid")]
	[DefaultValue(false)]
	public bool showhfgrid
	{
		get
		{
			return showhfgridField;
		}
		set
		{
			showhfgridField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(false)]
	public bool useMajorGridLines
	{
		get
		{
			return useMajorGridLinesField;
		}
		set
		{
			useMajorGridLinesField = value;
		}
	}

	[XmlAttribute]
	[DefaultValue(false)]
	public bool useHFMajorGridLines
	{
		get
		{
			return useHFMajorGridLinesField;
		}
		set
		{
			useHFMajorGridLinesField = value;
		}
	}

	[XmlAttribute("print-single-page-width")]
	[DefaultValue(false)]
	public bool printsinglepagewidth
	{
		get
		{
			return printsinglepagewidthField;
		}
		set
		{
			printsinglepagewidthField = value;
		}
	}

	[XmlAttribute("plot-background-type")]
	[DefaultValue(BackgroundType.paper)]
	public BackgroundType plotbackgroundtype
	{
		get
		{
			return plotbackgroundtypeField;
		}
		set
		{
			plotbackgroundtypeField = value;
		}
	}

	[XmlAttribute("show-input-output-tag")]
	[DefaultValue(true)]
	public bool showinputoutputtag
	{
		get
		{
			return showinputoutputtagField;
		}
		set
		{
			showinputoutputtagField = value;
		}
	}

	[XmlAttribute("ole-object-preserve-aspect-ratio")]
	[DefaultValue(true)]
	public bool oleobjectpreserveaspectratio
	{
		get
		{
			return oleobjectpreserveaspectratioField;
		}
		set
		{
			oleobjectpreserveaspectratioField = value;
		}
	}

	[XmlAttribute("spell-check-enabled")]
	[DefaultValue(true)]
	public bool spellcheckenabled
	{
		get
		{
			return spellcheckenabledField;
		}
		set
		{
			spellcheckenabledField = value;
		}
	}

	[XmlAttribute("starting-page-number", DataType = "nonNegativeInteger")]
	[DefaultValue("1")]
	public string startingpagenumber
	{
		get
		{
			return startingpagenumberField;
		}
		set
		{
			startingpagenumberField = value;
		}
	}

	[XmlAttribute("total-pages-offset", DataType = "nonNegativeInteger")]
	[DefaultValue("0")]
	public string totalpagesoffset
	{
		get
		{
			return totalpagesoffsetField;
		}
		set
		{
			totalpagesoffsetField = value;
		}
	}

	[XmlAttribute("is-first-page-header-footer-different")]
	[DefaultValue(false)]
	public bool isfirstpageheaderfooterdifferent
	{
		get
		{
			return isfirstpageheaderfooterdifferentField;
		}
		set
		{
			isfirstpageheaderfooterdifferentField = value;
		}
	}

	[XmlIgnore]
	public Thickness? PageMargin
	{
		get
		{
			if (!string.IsNullOrEmpty(pagemargin))
			{
				return (Thickness?)_thicknessConverter.ConvertFromInvariantString(pagemargin);
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				pagemargin = _thicknessConverter.ConvertToInvariantString(value);
			}
		}
	}

	public presentationPageModel()
	{
		showpageframeField = false;
		showheaderframeField = false;
		showfooterframeField = false;
		pagewidthField = 0f;
		pageheightField = 0f;
		papercodeField = presentationPageModelPapercode.Letter;
		gridsizeField = presentationPageModelGridsize.Standard;
		orientationField = presentationPageModelOrientation.Portrait;
		margintypeField = presentationPageModelMargintype.Standard;
		showgridField = true;
		showhfgridField = false;
		useMajorGridLinesField = false;
		useHFMajorGridLinesField = false;
		printsinglepagewidthField = false;
		plotbackgroundtypeField = BackgroundType.paper;
		showinputoutputtagField = true;
		oleobjectpreserveaspectratioField = true;
		spellcheckenabledField = true;
		startingpagenumberField = "1";
		totalpagesoffsetField = "0";
		isfirstpageheaderfooterdifferentField = false;
	}
}
