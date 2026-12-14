using System;
using System.Globalization;
using System.Threading;
using System.Windows.Data;

namespace Ptc.Wpf;

public class DateTimeFormatConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (targetType == typeof(string) && parameter != null && parameter is string)
		{
			return string.Format(Thread.CurrentThread.CurrentUICulture, parameter as string, value);
		}
		if (!targetType.IsValueType)
		{
			return null;
		}
		return Activator.CreateInstance(targetType);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
