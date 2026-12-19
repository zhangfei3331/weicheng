using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;
using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class dxfbox : MapObjectBase, I3DObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly Color BaseBrush3D;

	protected static readonly int BaseThickness;

	protected static readonly int ButtonSize;

	protected static readonly SolidColorBrush SelectedBrush;

	[CompilerGenerated]
	private Element3D pceOZBbFXt;

	protected double _angle;

	protected MapPoint _position;

	private List<LineShape> KfTOfEYFUP;

	private double W0MOU8q5af;

	private double FDOOw5H6Ol;

	private bool v12O9eVkt1;

	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return pceOZBbFXt;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			pceOZBbFXt = value;
		}
	}

	[XmlAttribute]
	public double Angle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _angle;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (_angle != value)
			{
				_angle = value;
				OnPropertyChanged("Angle", refreshNeeded: true);
			}
		}
	}

	[XmlElement]
	public MapPoint Position
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _position;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (_position != value)
			{
				_position = value;
				OnPropertyChanged("Position", refreshNeeded: true);
			}
		}
	}

	[XmlElement]
	public List<LineShape> Lines
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return KfTOfEYFUP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (KfTOfEYFUP != value)
			{
				KfTOfEYFUP = value;
				OnPropertyChanged("Lines", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public double Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return W0MOU8q5af;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (W0MOU8q5af != value)
			{
				W0MOU8q5af = value;
				OnPropertyChanged("Width", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public double Height
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return FDOOw5H6Ol;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (FDOOw5H6Ol != value)
			{
				FDOOw5H6Ol = value;
				OnPropertyChanged("Height", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public bool isAddedPark
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return v12O9eVkt1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (v12O9eVkt1 != value)
			{
				v12O9eVkt1 = value;
				OnPropertyChanged("isAddedPark", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public dxfbox(int id, Point center, double width, double height, double angle, MapLayer mapLayer)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector();
		_position.X = ((Point)(ref center)).X;
		_position.Y = ((Point)(ref center)).Y;
		_angle = angle;
		W0MOU8q5af = width;
		FDOOw5H6Ol = height;
		isAddedPark = false;
		SetMapObjetQuite(id, mapLayer);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public dxfbox()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(0, ObjectType.dxf箱子);
		UIelement3d = null;
		KfTOfEYFUP = new List<LineShape>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement ojnOG0lL8j(IMap P_0, SolidColorBrush P_1, int P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		Canvas val = new Canvas();
		Button val2 = new Button();
		((FrameworkElement)val2).ToolTip = CreateToolTip();
		((FrameworkElement)val2).Width = ButtonSize;
		((FrameworkElement)val2).Height = ButtonSize;
		((Control)val2).Background = (Brush)(object)Brushes.Black;
		MapPoint map = new MapPoint(Position.X, Position.Y);
		Point val3 = P_0.Map2Windows(map);
		Canvas.SetLeft((UIElement)(object)val2, ((Point)(ref val3)).X - ((FrameworkElement)val2).Width / 2.0);
		Canvas.SetTop((UIElement)(object)val2, ((Point)(ref val3)).Y - ((FrameworkElement)val2).Height / 2.0);
		foreach (LineShape line in Lines)
		{
			((Panel)val).Children.Add((UIElement)(object)line.CreateShapeCore(P_0, P_1, P_2));
		}
		((UIElement)val2).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(IgXOKgoiCu);
		if (!isAddedPark)
		{
			((Panel)val).Children.Add((UIElement)(object)val2);
		}
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void IgXOKgoiCu(object P_0, RoutedEventArgs P_1)
	{
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		ParkUpdateWindow parkUpdateWindow = new ParkUpdateWindow(_position, W0MOU8q5af, FDOOw5H6Ol, 0.0, Park.ParkMode.SingleDirection);
		((Window)parkUpdateWindow).WindowStartupLocation = (WindowStartupLocation)1;
		if (((Window)parkUpdateWindow).ShowDialog() == true)
		{
			try
			{
				Park park = new Park();
				double angle = Convert.ToDouble(parkUpdateWindow.txtParkAngle.Text) * Math.PI / 180.0;
				MapPoint position = MapPoint.Parse(parkUpdateWindow.txtParkPosition.Text);
				double width = Convert.ToDouble(parkUpdateWindow.txtParkWidth.Text);
				double length = Convert.ToDouble(parkUpdateWindow.txtParkHeight.Text);
				park.CreateModel(mode: (((ToggleButton)parkUpdateWindow.mode_singledir).IsChecked != true) ? ((((ToggleButton)parkUpdateWindow.mode_dualdir).IsChecked == true) ? Park.ParkMode.DualDirection : Park.ParkMode.FourDirection) : Park.ParkMode.SingleDirection, id: (base.Map as Map).Layers[LayerName.库位].MapObjects.Count(), position: position, angle: angle, width: width, length: length, mapLayer: (base.Map as Map).Layers[LayerName.库位]);
				(base.Map as Map).Layers[LayerName.库位].MapObjects.Add(park);
				isAddedPark = true;
				OnPropertyChanged("AddedPark", refreshNeeded: true);
			}
			catch (Exception ex)
			{
				MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			}
		}
		P_1.Handled = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return ojnOG0lL8j(map, BaseBrush, BaseThickness);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return ojnOG0lL8j(map, SelectedBrush, BaseThickness * 3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D wh5O8ytLYo(IMap P_0, Color P_1, double P_2)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return wh5O8ytLYo(map, BaseBrush3D, (double)BaseThickness * 0.15);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return wh5O8ytLYo(map, BaseBrush3D, (double)BaseThickness * 1.5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		foreach (LineShape line in Lines)
		{
			flag &= line.ObjectinRect(range);
		}
		return flag;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Move(Point offset)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static dxfbox()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Blue;
		BaseBrush3D = Color.Blue;
		BaseThickness = 2;
		ButtonSize = 70;
		SelectedBrush = Brushes.Red;
	}
}
