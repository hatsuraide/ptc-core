using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;

namespace Ptc;

public class Discrete2DCoordinateConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (!(sourceType == typeof(string)) && !(sourceType == typeof(Size)))
		{
			return sourceType == typeof(TableSize);
		}
		return true;
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		return destinationType == typeof(string);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Discrete2DCoordinate discrete2DCoordinate = default;
		if (value is TableSize)
		{
			TableSize? tableSize = value as TableSize?;
			discrete2DCoordinate.First = tableSize.Value.Rows;
			discrete2DCoordinate.Second = tableSize.Value.Columns;
			return discrete2DCoordinate;
		}
		if (value is Size)
		{
			Size? val = value as Size?;
			Size value2 = val.Value;
			discrete2DCoordinate.First = (int)value2.Height;
			value2 = val.Value;
			discrete2DCoordinate.Second = (int)value2.Width;
			return discrete2DCoordinate;
		}
		if (value is string)
		{
			string text = value as string;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			string[] array = text.Split(',');
			if (!int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
			{
				return null;
			}
			discrete2DCoordinate.First = result;
			discrete2DCoordinate.Second = result2;
			return discrete2DCoordinate;
		}
		return null;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		Discrete2DCoordinate discrete2DCoordinate = default;
		try
		{
			if (value is TableSize)
			{
				discrete2DCoordinate.First = ((TableSize)value).Rows;
				discrete2DCoordinate.Second = ((TableSize)value).Columns;
			}
			else if (value is TableCoordinate)
			{
				discrete2DCoordinate.First = ((TableCoordinate)value).Row;
				discrete2DCoordinate.Second = ((TableCoordinate)value).Column;
			}
			else
			{
				discrete2DCoordinate = (Discrete2DCoordinate)value;
			}
		}
		catch (InvalidCastException)
		{
			return null;
		}
		return discrete2DCoordinate.ToString();
	}
}
