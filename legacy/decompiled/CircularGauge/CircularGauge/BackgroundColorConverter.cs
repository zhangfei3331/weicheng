using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CircularGauge;

public class BackgroundColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Color color = (Color)value;
		RadialGradientBrush val = new RadialGradientBrush();
		GradientStop val2 = new GradientStop();
		val2.Offset = 0.982;
		val2.Color = color;
		GradientStop val3 = new GradientStop();
		val3.Color = Color.FromArgb(byte.MaxValue, (byte)175, (byte)178, (byte)176);
		((GradientBrush)val).GradientStops.Add(val2);
		((GradientBrush)val).GradientStops.Add(val3);
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
