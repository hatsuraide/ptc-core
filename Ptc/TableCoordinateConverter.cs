using System.ComponentModel;
using System.Globalization;

namespace Ptc;

public class TableCoordinateConverter : Discrete2DCoordinateConverter
{
	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		Discrete2DCoordinate? discrete2DCoordinate = base.ConvertFrom(context, culture, value) as Discrete2DCoordinate?;
		if (discrete2DCoordinate.HasValue)
		{
			return new TableCoordinate(discrete2DCoordinate.Value.First, discrete2DCoordinate.Value.Second);
		}
		return null;
	}
}
