using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CircularGauge;

public class ImageOffsetConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		double y = (double)value;
		TranslateTransform val = new TranslateTransform();
		val.Y = y;
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
