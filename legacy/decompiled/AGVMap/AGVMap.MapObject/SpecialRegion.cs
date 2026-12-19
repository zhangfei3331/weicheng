using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Serialization;
using AGVMap.HelperFunctions;
using SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public abstract class SpecialRegion : PolygonObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly SharpDX.Color BaseBrush3D;

	protected static readonly int ButtonSize;

	protected static readonly SolidColorBrush SelectedBrush;

	private int dbbjT0U7pR;

	private uint DEQj7ADxK1;

	private string VgnjkqYmsh;

	private SpecialRegionType IdDjQ2PDHe;

	private MapPoint BimjCpROoZ;

	[XmlAttribute]
	public int Border
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return dbbjT0U7pR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (dbbjT0U7pR != value)
			{
				dbbjT0U7pR = value;
				OnPropertyChanged("Border", refreshNeeded: true);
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
			return DEQj7ADxK1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (DEQj7ADxK1 != value)
			{
				DEQj7ADxK1 = value;
				OnPropertyChanged("Color", refreshNeeded: true);
			}
		}
	}

	[XmlIgnore]
	public System.Drawing.Color Brush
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

	public string Comment
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return VgnjkqYmsh;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (VgnjkqYmsh != value)
			{
				VgnjkqYmsh = value;
				OnPropertyChanged("Comment", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SpecialRegion(SpecialRegionType type)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0, type);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SpecialRegion(int id, SpecialRegionType type)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(id, ObjectType.特殊区域);
		IdDjQ2PDHe = type;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetBorderQuite(int border, uint color)
	{
		dbbjT0U7pR = border;
		DEQj7ADxK1 = color;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return $"{base.ObjectId}@{IdDjQ2PDHe.ToString()}";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel(int id, int border, uint color, IEnumerable<MapPoint> points, MapLayer mapLayer)
	{
		SetMapObjetQuite(id, mapLayer);
		SetPolygonQuiet(points);
		dbbjT0U7pR = border;
		DEQj7ADxK1 = color;
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected FrameworkElement CreateShapeCore(IMap map, SolidColorBrush Color, bool IsEditMode)
	{
		return CreateShapeCore(map, Color, IsEditMode, IsDashed: false, Border);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected FrameworkElement CreateShapeCore(IMap map, SolidColorBrush Color, bool IsEditMode, bool IsDashed, int thickness)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		Canvas val = new Canvas();
		int num = 0;
		Polygon val2 = new Polygon();
		((FrameworkElement)val2).ToolTip = CreateToolTip();
		((Shape)val2).Stroke = (Brush)(object)Color;
		((Shape)val2).StrokeThickness = thickness;
		if (IsDashed)
		{
			DoubleCollection val3 = new DoubleCollection();
			val3.Add(5.0);
			((Shape)val2).StrokeDashArray = val3;
		}
		foreach (MapPoint point in base.Points)
		{
			val2.Points.Add(map.Map2Windows(point));
			if (IsEditMode)
			{
				Button val4 = new Button();
				((FrameworkElement)val4).Width = ButtonSize;
				((FrameworkElement)val4).Height = ButtonSize;
				((Control)val4).Background = (Brush)(object)Brushes.Black;
				Point val5 = map.Map2Windows(point);
				((FrameworkElement)val4).Tag = num;
				Canvas.SetLeft((UIElement)(object)val4, ((Point)(ref val5)).X - ((FrameworkElement)val4).Width / 2.0);
				Canvas.SetTop((UIElement)(object)val4, ((Point)(ref val5)).Y - ((FrameworkElement)val4).Height / 2.0);
				((Panel)val).Children.Add((UIElement)(object)val4);
				((UIElement)val4).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(base.Corner_Edit);
				((UIElement)val4).PreviewMouseDown += new MouseButtonEventHandler(rWcjaXvge1);
				((UIElement)val4).PreviewMouseUp += new MouseButtonEventHandler(hs7j1AApDg);
				num++;
			}
		}
		((Panel)val).Children.Add((UIElement)(object)val2);
		if (base.IsSelected)
		{
			((UIElement)val2).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(base.PolygonUpdate);
		}
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void rWcjaXvge1(object P_0, MouseButtonEventArgs P_1)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((int)((MouseEventArgs)P_1).MiddleButton == 1)
		{
			BimjCpROoZ = (base.Map as Map).GetMapPoint(((MouseEventArgs)P_1).MouseDevice);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void hs7j1AApDg(object P_0, MouseEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return CreateShapeCore(map, ColorConvertor.UIntToBrush(Color), base.IsSelected);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return CreateShapeCore(map, SelectedBrush, base.IsSelected);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void CopyValueFromOther(MapObjectBase other)
	{
		SpecialRegion specialRegion = other as SpecialRegion;
		dbbjT0U7pR = specialRegion.dbbjT0U7pR;
		DEQj7ADxK1 = specialRegion.DEQj7ADxK1;
		base.CopyValueFromOther(other);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SpecialRegion()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Blue;
		BaseBrush3D = SharpDX.Color.Blue;
		ButtonSize = 100;
		SelectedBrush = Brushes.Red;
	}
}
