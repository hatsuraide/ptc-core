using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Ptc.PersistentDataObjects;

namespace Ptc.Wpf;

public class BuildArchitectureToBitnessConverter : IValueConverter
{
	public static readonly BuildArchitectureToBitnessConverter Instance = new BuildArchitectureToBitnessConverter();

	private const string ThirtyTwoBit = "32-bit";

	private const string SixtyFourBit = "64-bit";

	private BuildArchitectureToBitnessConverter()
	{
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		switch ((propertiesTypeSerializationVersionArchitecture)value)
		{
		case propertiesTypeSerializationVersionArchitecture.x86:
			return "32-bit";
		case propertiesTypeSerializationVersionArchitecture.x64:
			return "64-bit";
		default:
			DebugTools.FailAssertion(value.ToString());
			return DependencyProperty.UnsetValue;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = value.ToString();
		if (!(text == "32-bit"))
		{
			if (text == "64-bit")
			{
				return propertiesTypeSerializationVersionArchitecture.x64;
			}
			DebugTools.FailAssertion(value.ToString());
			return DependencyProperty.UnsetValue;
		}
		return propertiesTypeSerializationVersionArchitecture.x86;
	}
}
