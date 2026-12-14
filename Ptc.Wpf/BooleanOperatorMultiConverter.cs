using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace Ptc.Wpf;

public class BooleanOperatorMultiConverter : IMultiValueConverter
{
	public const string OperatorAnd = "and";

	public const string OperatorOr = "or";

	public static readonly BooleanOperatorMultiConverter Instance = new BooleanOperatorMultiConverter();

	private BooleanOperatorMultiConverter()
	{
	}

	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		string text = parameter.ToString().ToLower();
		if (!(text == "or"))
		{
			if (text == "and")
			{
				return values.All((object value) => true.Equals(value));
			}
			return null;
		}
		return values.Any((object value) => true.Equals(value));
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
