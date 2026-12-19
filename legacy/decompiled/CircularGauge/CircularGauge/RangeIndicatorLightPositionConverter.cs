using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CircularGauge;

public class RangeIndicatorLightPositionConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		double y = (double)value;
		TransformGroup val = new TransformGroup();
		RotateTransform val2 = new RotateTransform();
		TranslateTransform val3 = new TranslateTransform();
		val3.Y = y;
		val.Children.Add((Transform)(object)val2);
		val.Children.Add((Transform)(object)val3);
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
