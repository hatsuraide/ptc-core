using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc;

[ValueConversion(typeof(ProtectionLevel), typeof(bool))]
public class IsProtectedConverter : IValueConverter
{
	public static readonly IsProtectedConverter Instance = new IsProtectedConverter();

	private IsProtectedConverter()
	{
	}

	public virtual object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (DebugTools.DevAssert(value is ProtectionLevel, null).Failed)
		{
			return false;
		}
		return ((ProtectionLevel)value).IsProtected();
	}

	public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
