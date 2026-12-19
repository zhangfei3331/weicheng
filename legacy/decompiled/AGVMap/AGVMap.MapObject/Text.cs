using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;
using AGVMap.HelperFunctions;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class Text : PointObject
{
	protected static readonly SolidColorBrush SelectedBrush;

	private string aegHmPelu2;

	private double xZ0HOQ2cN4;

	private uint JO7Hjovun4;

	[XmlAttribute]
	public string String
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return aegHmPelu2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (aegHmPelu2 != value)
			{
				aegHmPelu2 = value;
				OnPropertyChanged("String", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public double Size
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return xZ0HOQ2cN4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (xZ0HOQ2cN4 != value)
			{
				xZ0HOQ2cN4 = value;
				OnPropertyChanged("Size", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	[Browsable(false)]
	public uint Color
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return JO7Hjovun4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (JO7Hjovun4 != value)
			{
				JO7Hjovun4 = value;
				OnPropertyChanged("Color", refreshNeeded: true);
			}
		}
	}

	[XmlIgnore]
	public Color Brush
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ColorConvertor.UIntToColor(Color);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			Color = ColorConvertor.ColorToUInt(value);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Text()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
		aegHmPelu2 = "";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Text(int objectId)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, ObjectType.文字);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel(int id, MapPoint position, double angle, string txtstring, uint color, double size, MapLayer mapLayer)
	{
		SetMapObjetQuite(id, mapLayer);
		SetPointQuiet(position, angle);
		aegHmPelu2 = txtstring;
		xZ0HOQ2cN4 = size;
		JO7Hjovun4 = color;
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement tD0H6FdK2Y(IMap P_0, SolidColorBrush P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0130: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		Canvas val = new Canvas();
		Label val2 = new Label();
		LazyLoadToolTip((FrameworkElement)(object)val2);
		((ContentControl)val2).Content = String;
		((Control)val2).HorizontalContentAlignment = (HorizontalAlignment)1;
		((Control)val2).VerticalContentAlignment = (VerticalAlignment)1;
		((Control)val2).FontSize = Size;
		((FrameworkElement)val2).Height = Size * 2.0;
		((FrameworkElement)val2).Width = Size * 2.0 * (double)String.Length;
		((Control)val2).Foreground = (Brush)(object)P_1;
		Point val3 = P_0.Map2Windows(base.Position);
		Canvas.SetTop((UIElement)(object)val2, ((Point)(ref val3)).Y - ((FrameworkElement)val2).Height / 2.0);
		Canvas.SetLeft((UIElement)(object)val2, ((Point)(ref val3)).X - ((FrameworkElement)val2).Width / 2.0);
		((Panel)val).Children.Add((UIElement)(object)val2);
		if (base.IsSelected)
		{
			((UIElement)val2).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(MC0Hb0MHyg);
		}
		((UIElement)val).RenderTransform = (Transform)new RotateTransform
		{
			Angle = base.Angle.Rad2Angle(),
			CenterX = ((Point)(ref val3)).X,
			CenterY = ((Point)(ref val3)).Y
		};
		return (FrameworkElement)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return tD0H6FdK2Y(map, ColorConvertor.UIntToBrush(Color));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return tD0H6FdK2Y(map, SelectedBrush);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void MC0Hb0MHyg(object P_0, MouseButtonEventArgs P_1)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		if (P_1.ClickCount != 2)
		{
			return;
		}
		TextUpdateWindow textUpdateWindow = new TextUpdateWindow();
		textUpdateWindow.txtTextPosition.Text = base.Position.ToString();
		textUpdateWindow.txtTextAngle.Text = base.Angle.ToString("F3");
		textUpdateWindow.txtTextSize.Text = Size.ToString();
		textUpdateWindow.txtTextString.Text = String.ToString();
		((Control)textUpdateWindow.btnColor).Background = (Brush)(object)ColorConvertor.UIntToBrush(Color);
		if (((Window)textUpdateWindow).ShowDialog() == true)
		{
			try
			{
				base.Position = MapPoint.Parse(textUpdateWindow.txtTextPosition.Text);
				base.Angle = Convert.ToDouble(textUpdateWindow.txtTextAngle.Text);
				Size = Convert.ToDouble(textUpdateWindow.txtTextSize.Text);
				String = textUpdateWindow.txtTextString.Text;
				Brush background = ((Control)textUpdateWindow.btnColor).Background;
				Color = ColorConvertor.BrushToUInt((SolidColorBrush)(object)((background is SolidColorBrush) ? background : null));
			}
			catch (Exception ex)
			{
				MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		Text text = new Text(id);
		text.aegHmPelu2 = aegHmPelu2;
		text.xZ0HOQ2cN4 = xZ0HOQ2cN4;
		text.JO7Hjovun4 = JO7Hjovun4;
		text.CopyValueFromOther(this);
		return text;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Text()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		SelectedBrush = Brushes.Blue;
	}
}
