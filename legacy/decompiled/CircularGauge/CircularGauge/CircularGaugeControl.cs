using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace CircularGauge;

[TemplatePart(Name = "RangeIndicatorLight", Type = typeof(Ellipse))]
[TemplatePart(Name = "Pointer", Type = typeof(Path))]
[TemplatePart(Name = "PointerCap", Type = typeof(Ellipse))]
[TemplatePart(Name = "LayoutRoot", Type = typeof(Grid))]
public class CircularGaugeControl : Control
{
	private Grid rootGrid;

	private Path rangeIndicator;

	private Path pointer;

	private Ellipse pointerCap;

	private Ellipse lightIndicator;

	private bool isInitialValueSet = false;

	private double arcradius1;

	private double arcradius2;

	private int animatingSpeedFactor = 6;

	public static readonly DependencyProperty CurrentValueProperty;

	public static readonly DependencyProperty MinValueProperty;

	public static readonly DependencyProperty MaxValueProperty;

	public static readonly DependencyProperty RadiusProperty;

	public static readonly DependencyProperty PointerCapRadiusProperty;

	public static readonly DependencyProperty PointerLengthProperty;

	public static readonly DependencyProperty ScaleRadiusProperty;

	public static readonly DependencyProperty ScaleStartAngleProperty;

	public static readonly DependencyProperty ScaleSweepAngleProperty;

	public static readonly DependencyProperty MajorDivisionsCountProperty;

	public static readonly DependencyProperty MinorDivisionsCountProperty;

	public static readonly DependencyProperty OptimalRangeEndValueProperty;

	public static readonly DependencyProperty OptimalRangeStartValueProperty;

	public static readonly DependencyProperty ImageSourceProperty;

	public static readonly DependencyProperty ImageOffsetProperty;

	public static readonly DependencyProperty RangeIndicatorLightOffsetProperty;

	public static readonly DependencyProperty ImageSizeProperty;

	public static readonly DependencyProperty RangeIndicatorRadiusProperty;

	public static readonly DependencyProperty RangeIndicatorThicknessProperty;

	public static readonly DependencyProperty ScaleLabelRadiusProperty;

	public static readonly DependencyProperty ScaleLabelSizeProperty;

	public static readonly DependencyProperty ScaleLabelFontSizeProperty;

	public static readonly DependencyProperty ScaleLabelForegroundProperty;

	public static readonly DependencyProperty MajorTickSizeProperty;

	public static readonly DependencyProperty MinorTickSizeProperty;

	public static readonly DependencyProperty MajorTickColorProperty;

	public static readonly DependencyProperty MinorTickColorProperty;

	public static readonly DependencyProperty GaugeBackgroundColorProperty;

	public static readonly DependencyProperty PointerThicknessProperty;

	public static readonly DependencyProperty ResetPointerOnStartUpProperty;

	public static readonly DependencyProperty ScaleValuePrecisionProperty;

	public static readonly DependencyProperty BelowOptimalRangeColorProperty;

	public static readonly DependencyProperty OptimalRangeColorProperty;

	public static readonly DependencyProperty AboveOptimalRangeColorProperty;

	public static readonly DependencyProperty DialTextProperty;

	public static readonly DependencyProperty DialTextColorProperty;

	public static readonly DependencyProperty DialTextFontSizeProperty;

	public static readonly DependencyProperty DialTextOffsetProperty;

	public static readonly DependencyProperty RangeIndicatorLightRadiusProperty;

	public double CurrentValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CurrentValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CurrentValueProperty, (object)value);
		}
	}

	public double MinValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MinValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinValueProperty, (object)value);
		}
	}

	public double MaxValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MaxValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaxValueProperty, (object)value);
		}
	}

	public double Radius
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RadiusProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RadiusProperty, (object)value);
		}
	}

	public double PointerCapRadius
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PointerCapRadiusProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointerCapRadiusProperty, (object)value);
		}
	}

	public double PointerLength
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PointerLengthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointerLengthProperty, (object)value);
		}
	}

	public double PointerThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(PointerThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointerThicknessProperty, (object)value);
		}
	}

	public double ScaleRadius
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleRadiusProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleRadiusProperty, (object)value);
		}
	}

	public double ScaleStartAngle
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleStartAngleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleStartAngleProperty, (object)value);
		}
	}

	public double ScaleSweepAngle
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleSweepAngleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleSweepAngleProperty, (object)value);
		}
	}

	public double MajorDivisionsCount
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MajorDivisionsCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MajorDivisionsCountProperty, (object)value);
		}
	}

	public double MinorDivisionsCount
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MinorDivisionsCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinorDivisionsCountProperty, (object)value);
		}
	}

	public double OptimalRangeEndValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(OptimalRangeEndValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(OptimalRangeEndValueProperty, (object)value);
		}
	}

	public double OptimalRangeStartValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(OptimalRangeStartValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(OptimalRangeStartValueProperty, (object)value);
		}
	}

	public ImageSource ImageSource
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceProperty, (object)value);
		}
	}

	public double ImageOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ImageOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageOffsetProperty, (object)value);
		}
	}

	public double RangeIndicatorLightOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RangeIndicatorLightOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeIndicatorLightOffsetProperty, (object)value);
		}
	}

	public Size ImageSize
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(ImageSizeProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ImageSizeProperty, (object)value);
		}
	}

	public double RangeIndicatorRadius
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RangeIndicatorRadiusProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeIndicatorRadiusProperty, (object)value);
		}
	}

	public double RangeIndicatorThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RangeIndicatorThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeIndicatorThicknessProperty, (object)value);
		}
	}

	public double ScaleLabelRadius
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleLabelRadiusProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleLabelRadiusProperty, (object)value);
		}
	}

	public Size ScaleLabelSize
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(ScaleLabelSizeProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ScaleLabelSizeProperty, (object)value);
		}
	}

	public double ScaleLabelFontSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleLabelFontSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleLabelFontSizeProperty, (object)value);
		}
	}

	public Color ScaleLabelForeground
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(ScaleLabelForegroundProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ScaleLabelForegroundProperty, (object)value);
		}
	}

	public Size MajorTickSize
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(MajorTickSizeProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(MajorTickSizeProperty, (object)value);
		}
	}

	public Size MinorTickSize
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(MinorTickSizeProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(MinorTickSizeProperty, (object)value);
		}
	}

	public Color MajorTickColor
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(MajorTickColorProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(MajorTickColorProperty, (object)value);
		}
	}

	public Color MinorTickColor
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(MinorTickColorProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(MinorTickColorProperty, (object)value);
		}
	}

	public Color GaugeBackgroundColor
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(GaugeBackgroundColorProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(GaugeBackgroundColorProperty, (object)value);
		}
	}

	public bool ResetPointerOnStartUp
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ResetPointerOnStartUpProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ResetPointerOnStartUpProperty, (object)value);
		}
	}

	public int ScaleValuePrecision
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ScaleValuePrecisionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleValuePrecisionProperty, (object)value);
		}
	}

	public Color BelowOptimalRangeColor
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(BelowOptimalRangeColorProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(BelowOptimalRangeColorProperty, (object)value);
		}
	}

	public Color OptimalRangeColor
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(OptimalRangeColorProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OptimalRangeColorProperty, (object)value);
		}
	}

	public Color AboveOptimalRangeColor
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(AboveOptimalRangeColorProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(AboveOptimalRangeColorProperty, (object)value);
		}
	}

	public string DialText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(DialTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DialTextProperty, (object)value);
		}
	}

	public Color DialTextColor
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(DialTextColorProperty);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(DialTextColorProperty, (object)value);
		}
	}

	public int DialTextFontSize
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(DialTextFontSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DialTextFontSizeProperty, (object)value);
		}
	}

	public double DialTextOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(DialTextOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DialTextOffsetProperty, (object)value);
		}
	}

	public double RangeIndicatorLightRadius
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RangeIndicatorLightRadiusProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeIndicatorLightRadiusProperty, (object)value);
		}
	}

	static CircularGaugeControl()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Expected O, but got Unknown
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Expected O, but got Unknown
		CurrentValueProperty = DependencyProperty.Register("CurrentValue", typeof(double), typeof(CircularGaugeControl), new PropertyMetadata((object)double.MinValue, new PropertyChangedCallback(OnCurrentValuePropertyChanged)));
		MinValueProperty = DependencyProperty.Register("MinValue", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		MaxValueProperty = DependencyProperty.Register("MaxValue", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		RadiusProperty = DependencyProperty.Register("Radius", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		PointerCapRadiusProperty = DependencyProperty.Register("PointerCapRadius", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		PointerLengthProperty = DependencyProperty.Register("PointerLength", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ScaleRadiusProperty = DependencyProperty.Register("ScaleRadius", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ScaleStartAngleProperty = DependencyProperty.Register("ScaleStartAngle", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ScaleSweepAngleProperty = DependencyProperty.Register("ScaleSweepAngle", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		MajorDivisionsCountProperty = DependencyProperty.Register("MajorDivisionsCount", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		MinorDivisionsCountProperty = DependencyProperty.Register("MinorDivisionsCount", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		OptimalRangeEndValueProperty = DependencyProperty.Register("OptimalRangeEndValue", typeof(double), typeof(CircularGaugeControl), new PropertyMetadata(new PropertyChangedCallback(OnOptimalRangeEndValuePropertyChanged)));
		OptimalRangeStartValueProperty = DependencyProperty.Register("OptimalRangeStartValue", typeof(double), typeof(CircularGaugeControl), new PropertyMetadata(new PropertyChangedCallback(OnOptimalRangeStartValuePropertyChanged)));
		ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ImageOffsetProperty = DependencyProperty.Register("ImageOffset", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		RangeIndicatorLightOffsetProperty = DependencyProperty.Register("RangeIndicatorLightOffset", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ImageSizeProperty = DependencyProperty.Register("ImageSize", typeof(Size), typeof(CircularGaugeControl), (PropertyMetadata)null);
		RangeIndicatorRadiusProperty = DependencyProperty.Register("RangeIndicatorRadius", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		RangeIndicatorThicknessProperty = DependencyProperty.Register("RangeIndicatorThickness", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ScaleLabelRadiusProperty = DependencyProperty.Register("ScaleLabelRadius", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ScaleLabelSizeProperty = DependencyProperty.Register("ScaleLabelSize", typeof(Size), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ScaleLabelFontSizeProperty = DependencyProperty.Register("ScaleLabelFontSize", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ScaleLabelForegroundProperty = DependencyProperty.Register("ScaleLabelForeground", typeof(Color), typeof(CircularGaugeControl), (PropertyMetadata)null);
		MajorTickSizeProperty = DependencyProperty.Register("MajorTickRectSize", typeof(Size), typeof(CircularGaugeControl), (PropertyMetadata)null);
		MinorTickSizeProperty = DependencyProperty.Register("MinorTickSize", typeof(Size), typeof(CircularGaugeControl), (PropertyMetadata)null);
		MajorTickColorProperty = DependencyProperty.Register("MajorTickColor", typeof(Color), typeof(CircularGaugeControl), (PropertyMetadata)null);
		MinorTickColorProperty = DependencyProperty.Register("MinorTickColor", typeof(Color), typeof(CircularGaugeControl), (PropertyMetadata)null);
		GaugeBackgroundColorProperty = DependencyProperty.Register("GaugeBackgroundColor", typeof(Color), typeof(CircularGaugeControl), (PropertyMetadata)null);
		PointerThicknessProperty = DependencyProperty.Register("PointerThickness", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		ResetPointerOnStartUpProperty = DependencyProperty.Register("ResetPointerOnStartUp", typeof(bool), typeof(CircularGaugeControl), new PropertyMetadata((object)false, (PropertyChangedCallback)null));
		ScaleValuePrecisionProperty = DependencyProperty.Register("ScaleValuePrecision", typeof(int), typeof(CircularGaugeControl), (PropertyMetadata)null);
		BelowOptimalRangeColorProperty = DependencyProperty.Register("BelowOptimalRangeColor", typeof(Color), typeof(CircularGaugeControl), (PropertyMetadata)null);
		OptimalRangeColorProperty = DependencyProperty.Register("OptimalRangeColor", typeof(Color), typeof(CircularGaugeControl), (PropertyMetadata)null);
		AboveOptimalRangeColorProperty = DependencyProperty.Register("AboveOptimalRangeColor", typeof(Color), typeof(CircularGaugeControl), (PropertyMetadata)null);
		DialTextProperty = DependencyProperty.Register("DialText", typeof(string), typeof(CircularGaugeControl), (PropertyMetadata)null);
		DialTextColorProperty = DependencyProperty.Register("DialTextColor", typeof(Color), typeof(CircularGaugeControl), (PropertyMetadata)null);
		DialTextFontSizeProperty = DependencyProperty.Register("DialTextFontSize", typeof(int), typeof(CircularGaugeControl), (PropertyMetadata)null);
		DialTextOffsetProperty = DependencyProperty.Register("DialTextOffset", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		RangeIndicatorLightRadiusProperty = DependencyProperty.Register("RangeIndicatorLightRadius", typeof(double), typeof(CircularGaugeControl), (PropertyMetadata)null);
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CircularGaugeControl), (PropertyMetadata)new FrameworkPropertyMetadata((object)typeof(CircularGaugeControl)));
	}

	private static void OnCurrentValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		CircularGaugeControl circularGaugeControl = d as CircularGaugeControl;
		circularGaugeControl.OnCurrentValueChanged(e);
	}

	private static void OnOptimalRangeEndValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CircularGaugeControl circularGaugeControl = d as CircularGaugeControl;
		if ((double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue > circularGaugeControl.MaxValue)
		{
			circularGaugeControl.OptimalRangeEndValue = circularGaugeControl.MaxValue;
		}
	}

	private static void OnOptimalRangeStartValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CircularGaugeControl circularGaugeControl = d as CircularGaugeControl;
		if ((double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue < circularGaugeControl.MinValue)
		{
			circularGaugeControl.OptimalRangeStartValue = circularGaugeControl.MinValue;
		}
	}

	public virtual void OnCurrentValueChanged(DependencyPropertyChangedEventArgs e)
	{
		double num = (double)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		double num2 = (double)((DependencyPropertyChangedEventArgs)(ref e)).OldValue;
		if (num > MaxValue)
		{
			num = MaxValue;
		}
		else if (num < MinValue)
		{
			num = MinValue;
		}
		if (num2 > MaxValue)
		{
			num2 = MaxValue;
		}
		else if (num2 < MinValue)
		{
			num2 = MinValue;
		}
		if (pointer != null)
		{
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = ScaleSweepAngle / (MaxValue - MinValue);
			if (num2 == 0.0 && !isInitialValueSet)
			{
				num2 = MinValue;
				isInitialValueSet = true;
			}
			if (num2 < 0.0)
			{
				num3 = MinValue + Math.Abs(num2);
				num4 = Math.Abs(num3 * num6);
			}
			else
			{
				num3 = Math.Abs(MinValue) + num2;
				num4 = num3 * num6;
			}
			if (num < 0.0)
			{
				num3 = MinValue + Math.Abs(num);
				num5 = Math.Abs(num3 * num6);
			}
			else
			{
				num3 = Math.Abs(MinValue) + num;
				num5 = num3 * num6;
			}
			double oldcurrentvalueAngle = ScaleStartAngle + num4;
			double newcurrentvalueAngle = ScaleStartAngle + num5;
			AnimatePointer(oldcurrentvalueAngle, newcurrentvalueAngle);
		}
	}

	private void AnimatePointer(double oldcurrentvalueAngle, double newcurrentvalueAngle)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		if (pointer != null)
		{
			DoubleAnimation val = new DoubleAnimation();
			val.From = oldcurrentvalueAngle;
			val.To = newcurrentvalueAngle;
			double value = Math.Abs(oldcurrentvalueAngle - newcurrentvalueAngle) * (double)animatingSpeedFactor;
			((Timeline)val).Duration = new Duration(TimeSpan.FromMilliseconds(value));
			Storyboard val2 = new Storyboard();
			((Timeline)val2).Completed += sb_Completed;
			((TimelineGroup)val2).Children.Add((Timeline)(object)val);
			Storyboard.SetTarget((DependencyObject)(object)val, (DependencyObject)(object)pointer);
			Storyboard.SetTargetProperty((DependencyObject)(object)val, new PropertyPath("(Path.RenderTransform).(TransformGroup.Children)[0].(RotateTransform.Angle)", new object[0]));
			if (newcurrentvalueAngle != oldcurrentvalueAngle)
			{
				val2.Begin();
			}
		}
	}

	private void MovePointer(double angleValue)
	{
		if (pointer != null)
		{
			Transform renderTransform = ((UIElement)pointer).RenderTransform;
			TransformGroup val = (TransformGroup)(object)((renderTransform is TransformGroup) ? renderTransform : null);
			Transform obj = val.Children[0];
			RotateTransform val2 = (RotateTransform)(object)((obj is RotateTransform) ? obj : null);
			val2.Angle = angleValue;
		}
	}

	private void sb_Completed(object sender, EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentValue > OptimalRangeEndValue)
		{
			((Shape)lightIndicator).Fill = (Brush)(object)GetRangeIndicatorGradEffect(AboveOptimalRangeColor);
		}
		else if (CurrentValue <= OptimalRangeEndValue && CurrentValue >= OptimalRangeStartValue)
		{
			((Shape)lightIndicator).Fill = (Brush)(object)GetRangeIndicatorGradEffect(OptimalRangeColor);
		}
		else if (CurrentValue < OptimalRangeStartValue)
		{
			((Shape)lightIndicator).Fill = (Brush)(object)GetRangeIndicatorGradEffect(BelowOptimalRangeColor);
		}
	}

	private GradientBrush GetRangeIndicatorGradEffect(Color gradientColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		LinearGradientBrush val = new LinearGradientBrush();
		val.StartPoint = new Point(0.0, 0.0);
		val.EndPoint = new Point(1.0, 1.0);
		GradientStop val2 = new GradientStop();
		if (gradientColor == Colors.Transparent)
		{
			val2.Color = gradientColor;
		}
		else
		{
			val2.Color = Colors.LightGray;
		}
		val2.Offset = 0.2;
		((GradientBrush)val).GradientStops.Add(val2);
		GradientStop val3 = new GradientStop();
		val3.Color = gradientColor;
		val3.Offset = 0.5;
		((GradientBrush)val).GradientStops.Add(val3);
		GradientStop val4 = new GradientStop();
		val4.Color = gradientColor;
		val4.Offset = 0.8;
		((GradientBrush)val).GradientStops.Add(val4);
		return (GradientBrush)(object)val;
	}

	public override void OnApplyTemplate()
	{
		((FrameworkElement)this).OnApplyTemplate();
		ref Grid reference = ref rootGrid;
		DependencyObject templateChild = ((FrameworkElement)this).GetTemplateChild("LayoutRoot");
		reference = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		ref Path reference2 = ref pointer;
		DependencyObject templateChild2 = ((FrameworkElement)this).GetTemplateChild("Pointer");
		reference2 = (Path)(object)((templateChild2 is Path) ? templateChild2 : null);
		ref Ellipse reference3 = ref pointerCap;
		DependencyObject templateChild3 = ((FrameworkElement)this).GetTemplateChild("PointerCap");
		reference3 = (Ellipse)(object)((templateChild3 is Ellipse) ? templateChild3 : null);
		ref Ellipse reference4 = ref lightIndicator;
		DependencyObject templateChild4 = ((FrameworkElement)this).GetTemplateChild("RangeIndicatorLight");
		reference4 = (Ellipse)(object)((templateChild4 is Ellipse) ? templateChild4 : null);
		DrawScale();
		DrawRangeIndicator();
		Panel.SetZIndex((UIElement)(object)pointer, 100000);
		Panel.SetZIndex((UIElement)(object)pointerCap, 100001);
		if (ResetPointerOnStartUp)
		{
			MovePointer(ScaleStartAngle);
		}
	}

	private void DrawScale()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Expected O, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected O, but got Unknown
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected O, but got Unknown
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Expected O, but got Unknown
		double num = ScaleSweepAngle / MajorDivisionsCount;
		double num2 = ScaleSweepAngle / MinorDivisionsCount;
		double value = (MaxValue - MinValue) / MajorDivisionsCount;
		value = Math.Round(value, ScaleValuePrecision);
		double value2 = MinValue;
		Point renderTransformOrigin = default(Point);
		Point renderTransformOrigin2 = default(Point);
		for (double num3 = ScaleStartAngle; num3 <= ScaleStartAngle + ScaleSweepAngle; num3 += num)
		{
			Rectangle val = new Rectangle();
			Size val2 = MajorTickSize;
			((FrameworkElement)val).Height = ((Size)(ref val2)).Height;
			val2 = MajorTickSize;
			((FrameworkElement)val).Width = ((Size)(ref val2)).Width;
			((Shape)val).Fill = (Brush)new SolidColorBrush(MajorTickColor);
			((Point)(ref renderTransformOrigin))._002Ector(0.5, 0.5);
			((UIElement)val).RenderTransformOrigin = renderTransformOrigin;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)1;
			((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)1;
			TransformGroup val3 = new TransformGroup();
			RotateTransform val4 = new RotateTransform();
			double num4 = num3 * Math.PI / 180.0;
			val4.Angle = num3;
			val3.Children.Add((Transform)(object)val4);
			TranslateTransform val5 = new TranslateTransform();
			val5.X = (int)(ScaleRadius * Math.Cos(num4));
			val5.Y = (int)(ScaleRadius * Math.Sin(num4));
			TranslateTransform val6 = new TranslateTransform();
			val6.X = (int)(ScaleLabelRadius * Math.Cos(num4));
			val6.Y = (int)(ScaleLabelRadius * Math.Sin(num4));
			TextBlock val7 = new TextBlock();
			val2 = ScaleLabelSize;
			((FrameworkElement)val7).Height = ((Size)(ref val2)).Height;
			val2 = ScaleLabelSize;
			((FrameworkElement)val7).Width = ((Size)(ref val2)).Width;
			val7.FontSize = ScaleLabelFontSize;
			val7.Foreground = (Brush)new SolidColorBrush(ScaleLabelForeground);
			val7.TextAlignment = (TextAlignment)2;
			((FrameworkElement)val7).VerticalAlignment = (VerticalAlignment)1;
			((FrameworkElement)val7).HorizontalAlignment = (HorizontalAlignment)1;
			if (!(Math.Round(value2, ScaleValuePrecision) <= Math.Round(MaxValue, ScaleValuePrecision)))
			{
				break;
			}
			value2 = Math.Round(value2, ScaleValuePrecision);
			val7.Text = value2.ToString();
			value2 += value;
			val3.Children.Add((Transform)(object)val5);
			((UIElement)val).RenderTransform = (Transform)(object)val3;
			((UIElement)val7).RenderTransform = (Transform)(object)val6;
			((Panel)rootGrid).Children.Add((UIElement)(object)val);
			((Panel)rootGrid).Children.Add((UIElement)(object)val7);
			double num5 = (num3 + num - num3) / MinorDivisionsCount;
			if (num3 < ScaleStartAngle + ScaleSweepAngle && Math.Round(value2, ScaleValuePrecision) <= Math.Round(MaxValue, ScaleValuePrecision))
			{
				for (double num6 = num3 + num5; num6 < num3 + num; num6 += num5)
				{
					Rectangle val8 = new Rectangle();
					val2 = MinorTickSize;
					((FrameworkElement)val8).Height = ((Size)(ref val2)).Height;
					val2 = MinorTickSize;
					((FrameworkElement)val8).Width = ((Size)(ref val2)).Width;
					((Shape)val8).Fill = (Brush)new SolidColorBrush(MinorTickColor);
					((FrameworkElement)val8).HorizontalAlignment = (HorizontalAlignment)1;
					((FrameworkElement)val8).VerticalAlignment = (VerticalAlignment)1;
					((Point)(ref renderTransformOrigin2))._002Ector(0.5, 0.5);
					((UIElement)val8).RenderTransformOrigin = renderTransformOrigin2;
					TransformGroup val9 = new TransformGroup();
					RotateTransform val10 = new RotateTransform();
					val10.Angle = num6;
					val9.Children.Add((Transform)(object)val10);
					TranslateTransform val11 = new TranslateTransform();
					double num7 = num6 * Math.PI / 180.0;
					val11.X = (int)(ScaleRadius * Math.Cos(num7));
					val11.Y = (int)(ScaleRadius * Math.Sin(num7));
					val9.Children.Add((Transform)(object)val11);
					((UIElement)val8).RenderTransform = (Transform)(object)val9;
					((Panel)rootGrid).Children.Add((UIElement)(object)val8);
				}
			}
		}
	}

	private Point GetCircumferencePoint(double angle, double radius)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		double num = angle * Math.PI / 180.0;
		double num2 = Radius + radius * Math.Cos(num);
		double num3 = Radius + radius * Math.Sin(num);
		Point result = default(Point);
		((Point)(ref result))._002Ector(num2, num3);
		return result;
	}

	private void DrawRangeIndicator()
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		double num = ScaleSweepAngle / (MaxValue - MinValue);
		double num3;
		if (OptimalRangeStartValue < 0.0)
		{
			double num2 = MinValue + Math.Abs(OptimalRangeStartValue);
			num3 = Math.Abs(num2 * num);
		}
		else
		{
			double num2 = Math.Abs(MinValue) + OptimalRangeStartValue;
			num3 = num2 * num;
		}
		double num4;
		if (OptimalRangeEndValue < 0.0)
		{
			double num2 = MinValue + Math.Abs(OptimalRangeEndValue);
			num4 = Math.Abs(num2 * num);
		}
		else
		{
			double num2 = Math.Abs(MinValue) + OptimalRangeEndValue;
			num4 = num2 * num;
		}
		double num5 = ScaleStartAngle + num3;
		double num6 = ScaleStartAngle + num4;
		arcradius1 = RangeIndicatorRadius + RangeIndicatorThickness;
		arcradius2 = RangeIndicatorRadius;
		double num7 = ScaleStartAngle + ScaleSweepAngle;
		Point circumferencePoint = GetCircumferencePoint(ScaleStartAngle, arcradius1);
		Point circumferencePoint2 = GetCircumferencePoint(ScaleStartAngle, arcradius2);
		Point circumferencePoint3 = GetCircumferencePoint(num5, arcradius2);
		Point circumferencePoint4 = GetCircumferencePoint(num5, arcradius1);
		bool reflexangle = Math.Abs(num5 - ScaleStartAngle) > 180.0;
		DrawSegment(circumferencePoint, circumferencePoint2, circumferencePoint3, circumferencePoint4, reflexangle, BelowOptimalRangeColor);
		Point circumferencePoint5 = GetCircumferencePoint(num5, arcradius1);
		Point circumferencePoint6 = GetCircumferencePoint(num5, arcradius2);
		Point circumferencePoint7 = GetCircumferencePoint(num6, arcradius2);
		Point circumferencePoint8 = GetCircumferencePoint(num6, arcradius1);
		bool reflexangle2 = Math.Abs(num6 - num5) > 180.0;
		DrawSegment(circumferencePoint5, circumferencePoint6, circumferencePoint7, circumferencePoint8, reflexangle2, OptimalRangeColor);
		Point circumferencePoint9 = GetCircumferencePoint(num6, arcradius1);
		Point circumferencePoint10 = GetCircumferencePoint(num6, arcradius2);
		Point circumferencePoint11 = GetCircumferencePoint(num7, arcradius2);
		Point circumferencePoint12 = GetCircumferencePoint(num7, arcradius1);
		bool reflexangle3 = Math.Abs(num7 - num6) > 180.0;
		DrawSegment(circumferencePoint9, circumferencePoint10, circumferencePoint11, circumferencePoint12, reflexangle3, AboveOptimalRangeColor);
	}

	private void DrawSegment(Point p1, Point p2, Point p3, Point p4, bool reflexangle, Color clr)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		PathSegmentCollection val = new PathSegmentCollection();
		LineSegment val2 = new LineSegment();
		val2.Point = p2;
		val.Add((PathSegment)(object)val2);
		ArcSegment val3 = new ArcSegment();
		val3.Size = new Size(arcradius2, arcradius2);
		val3.Point = p3;
		val3.SweepDirection = (SweepDirection)1;
		val3.IsLargeArc = reflexangle;
		val.Add((PathSegment)(object)val3);
		LineSegment val4 = new LineSegment();
		val4.Point = p4;
		val.Add((PathSegment)(object)val4);
		ArcSegment val5 = new ArcSegment();
		val5.Size = new Size(arcradius1, arcradius1);
		val5.Point = p1;
		val5.SweepDirection = (SweepDirection)0;
		val5.IsLargeArc = reflexangle;
		val.Add((PathSegment)(object)val5);
		Color val6 = ((!(clr == Colors.Transparent)) ? Colors.White : clr);
		Path val7 = new Path();
		((Shape)val7).StrokeLineJoin = (PenLineJoin)2;
		((Shape)val7).Stroke = (Brush)new SolidColorBrush(val6);
		((Shape)val7).Fill = (Brush)new SolidColorBrush(clr);
		((UIElement)val7).Opacity = 0.65;
		((Shape)val7).StrokeThickness = 0.25;
		PathGeometry val8 = new PathGeometry();
		PathFigureCollection val9 = new PathFigureCollection();
		PathFigure val10 = new PathFigure();
		val10.IsClosed = true;
		val10.StartPoint = p1;
		val10.Segments = val;
		val9.Add(val10);
		val8.Figures = val9;
		val7.Data = (Geometry)(object)val8;
		rangeIndicator = val7;
		((DependencyObject)rangeIndicator).SetValue(Panel.ZIndexProperty, (object)150);
		((Panel)rootGrid).Children.Add((UIElement)(object)rangeIndicator);
	}
}
