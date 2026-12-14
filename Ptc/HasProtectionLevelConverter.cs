using System;
using System.Globalization;
using System.Windows.Data;

namespace Ptc;

[ValueConversion(typeof(ProtectionLevel), typeof(bool))]
public class HasProtectionLevelConverter : IValueConverter
{
	public virtual object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (DebugTools.DevAssert(value is ProtectionLevel && parameter is ProtectionLevel, null).Failed)
		{
			return false;
		}
		return ((ProtectionLevel)value).HasFlag((ProtectionLevel)parameter);
	}

	public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
