using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CircularGauge;

public class SizeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		Size val = (Size)value;
		if (parameter.ToString() == "Height")
		{
			num = ((Size)(ref val)).Height;
		}
		else if (parameter.ToString() == "Width")
		{
			num = ((Size)(ref val)).Width;
		}
		return num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
