using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc.Wpf;

public class IntegerCompareConverter : IValueConverter
{
	private enum CompareOperators
	{
		GreaterThan,
		GreaterThanOrEquals,
		LessThan,
		LessThanOrEquals,
		EqualsTo,
		NotEqualsTo
	}

	public static readonly IntegerCompareConverter GreaterThanInstance = new IntegerCompareConverter(CompareOperators.GreaterThan);

	public static readonly IntegerCompareConverter GreaterThanOrEqualsInstance = new IntegerCompareConverter(CompareOperators.GreaterThanOrEquals);

	public static readonly IntegerCompareConverter LessThanInstance = new IntegerCompareConverter(CompareOperators.LessThan);

	public static readonly IntegerCompareConverter LessThanOrEqualsInstance = new IntegerCompareConverter(CompareOperators.LessThanOrEquals);

	public static readonly IntegerCompareConverter EqualsToInstance = new IntegerCompareConverter(CompareOperators.EqualsTo);

	public static readonly IntegerCompareConverter NotEqualsToInstance = new IntegerCompareConverter(CompareOperators.NotEqualsTo);

	private CompareOperators CompareOperator { get; set; }

	private IntegerCompareConverter(CompareOperators compareOperator)
	{
		CompareOperator = compareOperator;
	}

	private static bool ToInt(object value, out int num)
	{
		bool flag = false;
		num = 0;
		if (value != null)
		{
			if (value is int)
			{
				num = (int)value;
				flag = true;
			}
			else if (value is string && int.TryParse(value.ToString(), out num))
			{
				flag = true;
			}
			if (!flag)
			{
				DebugTools.FailAssertion("Unsupported input type.");
			}
		}
		return flag;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!ToInt(value, out var num) || !ToInt(parameter, out var num2))
		{
			return false;
		}
		return CompareOperator switch
		{
			CompareOperators.GreaterThan => (object)(num > num2), 
			CompareOperators.GreaterThanOrEquals => num >= num2, 
			CompareOperators.LessThan => num < num2, 
			CompareOperators.LessThanOrEquals => num <= num2, 
			CompareOperators.EqualsTo => num == num2, 
			CompareOperators.NotEqualsTo => num != num2, 
			_ => throw new NotImplementedException(), 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
