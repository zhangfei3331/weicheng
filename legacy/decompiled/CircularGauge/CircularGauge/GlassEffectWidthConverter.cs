using System;
using System.Globalization;
using System.Windows.Data;

namespace CircularGauge;

public class GlassEffectWidthConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
		return num * 2.0 * 0.94;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
