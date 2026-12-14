using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Ptc.Xml;

namespace Ptc.PersistentDataObjects;

[Serializable]
[GeneratedCode("xsd", "4.0.30319.1")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://schemas.ptc.com/mathcad/settings/presentation10")]
[XmlRoot(Namespace = "http://schemas.ptc.com/mathcad/settings/presentation10", IsNullable = false)]
public class presentation
{
	private presentationPageModel pageModelField;

	private presentationMathRendering mathRenderingField;

	private presentationTextRendering textRenderingField;

	private presentationLanguage languageField;

	private static readonly Type _typeOfThis = typeof(presentation);

	private const string _rootAttributeName = "presentation";

	private static XmlSerializer _xmlSerializer;

	[XmlElement(Order = 0)]
	public presentationPageModel pageModel
	{
		get
		{
			return pageModelField;
		}
		set
		{
			pageModelField = value;
		}
	}

	[XmlElement(Order = 1)]
	public presentationMathRendering mathRendering
	{
		get
		{
			return mathRenderingField;
		}
		set
		{
			mathRenderingField = value;
		}
	}

	[XmlElement(Order = 2)]
	public presentationTextRendering textRendering
	{
		get
		{
			return textRenderingField;
		}
		set
		{
			textRenderingField = value;
		}
	}

	[XmlElement(Order = 3)]
	public presentationLanguage language
	{
		get
		{
			return languageField;
		}
		set
		{
			languageField = value;
		}
	}

	public static XmlSerializer XmlSerializer
	{
		get
		{
			if (_xmlSerializer == null)
			{
				using (new XmlSerializerCreationWrapper())
				{
					_xmlSerializer = new XmlSerializer(_typeOfThis, new XmlRootAttribute("presentation")
					{
						Namespace = "http://schemas.ptc.com/mathcad/settings/presentation10"
					});
				}
			}
			return _xmlSerializer;
		}
	}
}
