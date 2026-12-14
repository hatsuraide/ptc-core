using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using JetBrains.Annotations;
using Ptc.Core;

namespace Ptc;

public interface ITextStyle : ITextStyleObject
{
	Style Style { get; }

	double Weight { get; }

	Thickness? Margin { get; set; }

	double Stretch { get; }

	double? TextIndent { get; set; }

	[CanBeNull]
	FontFamily FontFamily { get; set; }

	FontWeight? FontWeight { get; set; }

	FontVariants? FontVariants { get; set; }

	FontStyle? FontStyle { get; set; }

	double? FontSize { get; set; }

	bool Bold { get; }

	bool Normal { get; }

	bool Italic { get; }

	bool Oblique { get; }

	TextMarkerStyle? MarkerStyle { get; set; }

	TextEffectCollection TextEffects { get; }

	BaselineAlignment? BaselineAlignment { get; set; }

	TextAlignment? TextAlignment { get; set; }

	TextAlignmentExt? TextAlignmentExt { get; }

	Brush? Background { get; set; }

	Brush? Foreground { get; set; }

	bool Condenst { get; }

	Dictionary<string, TextStylePropertyInfoExt> GetSetters(Style textStyle, Dictionary<string, TextStylePropertyInfoExt> setterCollection, bool isInherited = false);

	object GetSetterValue(string propertyName, bool isFixInHeritage = false);

	void UpdateBasedOn(ITextStyle basedOn, ICollection<TextStyleData> stylesCollection, bool isFixInHeritage = true);

	bool IsDeletedProperty(string propertyName, object value);

	bool IsModifyProperty(string propertyName, object value);

	bool IsModifyPropertyCollection(string propertyName, ICollection value);

	bool IsModifyPropertyString(string propertyName, object value);

	bool IsModifyProperty(string propertyName, double value, double tolerance);

	void MergeBasedOn();
}
