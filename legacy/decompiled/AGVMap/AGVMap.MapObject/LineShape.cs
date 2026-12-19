using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Serialization;
using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class LineShape : MapObjectBase, I3DObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly Color BaseBrush3D;

	protected static readonly int BaseThickness;

	protected static readonly SolidColorBrush SelectedBrush;

	[CompilerGenerated]
	private Element3D s2xHp6QvOE;

	protected MapPoint _start;

	protected MapPoint _end;

	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return s2xHp6QvOE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			s2xHp6QvOE = value;
		}
	}

	[XmlElement]
	public MapPoint Start
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _start;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (_start != value)
			{
				_start = value;
				OnPropertyChanged("Start", refreshNeeded: true);
			}
		}
	}

	[XmlElement]
	public MapPoint End
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _end;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (_end != value)
			{
				_end = value;
				OnPropertyChanged("End", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LineShape()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0, ObjectType.直线);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LineShape(int id)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(id, ObjectType.直线);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LineShape(int id, Point start, Point end)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(id, ObjectType.直线);
		_start.X = ((Point)(ref start)).X;
		_start.Y = ((Point)(ref start)).Y;
		_end.X = ((Point)(ref end)).X;
		_end.Y = ((Point)(ref end)).Y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected LineShape(int objectId, ObjectType type)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, type);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel(int id, MapLayer mapLayer)
	{
		SetMapObjetQuite(id, mapLayer);
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetLineObjectQuirt(MapPoint start, MapPoint end)
	{
		_start = start;
		_end = end;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string CreateToolTip()
	{
		return $"{base.ObjectType} 编号:{base.ObjectId} @坐标{_start.X},{_start.Y};{_end.X},{_end.Y}";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FrameworkElement CreateShapeCore(IMap map, SolidColorBrush color, int Thickness)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Line val = new Line();
		LazyLoadToolTip((FrameworkElement)(object)val);
		Point val2 = map.Map2Windows(_start);
		val.X1 = ((Point)(ref val2)).X;
		val2 = map.Map2Windows(_start);
		val.Y1 = ((Point)(ref val2)).Y;
		val2 = map.Map2Windows(_end);
		val.X2 = ((Point)(ref val2)).X;
		val2 = map.Map2Windows(_end);
		val.Y2 = ((Point)(ref val2)).Y;
		((Shape)val).Stroke = (Brush)(object)color;
		((Shape)val).StrokeThickness = Thickness;
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return CreateShapeCore(map, BaseBrush, BaseThickness);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return CreateShapeCore(map, SelectedBrush, BaseThickness * 7);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double Length()
	{
		return Math.Sqrt(Math.Pow(_start.X - _end.X, 2.0) + Math.Pow(_start.Y - _end.Y, 2.0));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double AngleBetween(LineShape l2)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Tuple<double, double> tuple = GeometryUtils.Line_To_Polar_Coord(new Point(_start.X, _start.Y), new Point(_end.X, _end.Y));
		Tuple<double, double> tuple2 = GeometryUtils.Line_To_Polar_Coord(new Point(l2.Start.X, l2.Start.Y), new Point(l2.End.X, l2.End.Y));
		return Math.Abs(tuple.Item1 - tuple2.Item1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Point? Intersect(LineShape l2)
	{
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		MapPoint start = Start;
		MapPoint end = End;
		MapPoint start2 = l2.Start;
		MapPoint end2 = l2.End;
		double num = end.X - start.X;
		double num2 = end2.X - start2.X;
		double num3 = end.Y - start.Y;
		double num4 = end2.Y - start2.Y;
		double num5 = start.X - start2.X;
		double num6 = start.Y - start2.Y;
		double num7 = Math.Sqrt(num * num + num3 * num3);
		double num8 = Math.Sqrt(num2 * num2 + num4 * num4);
		if (Math.Abs((num * num2 + num3 * num4) / (num7 * num8)) == 1.0)
		{
			return null;
		}
		Point value = default(Point);
		((Point)(ref value))._002Ector(0.0, 0.0);
		double num9 = num4 * num - num2 * num3;
		double num10 = (num2 * num6 - num4 * num5) / num9;
		_ = (num * num6 - num3 * num5) / num9;
		((Point)(ref value)).X = start.X + num10 * num;
		((Point)(ref value)).Y = start.Y + num10 * num3;
		num = ((Point)(ref value)).X - start.X;
		num2 = ((Point)(ref value)).X - end.X;
		num3 = ((Point)(ref value)).Y - start.Y;
		num4 = ((Point)(ref value)).Y - end.Y;
		double num11 = Math.Sqrt(num * num + num3 * num3) + Math.Sqrt(num2 * num2 + num4 * num4);
		num = ((Point)(ref value)).X - start2.X;
		num2 = ((Point)(ref value)).X - end2.X;
		num3 = ((Point)(ref value)).Y - start2.Y;
		num4 = ((Point)(ref value)).Y - end2.Y;
		double num12 = Math.Sqrt(num * num + num3 * num3) + Math.Sqrt(num2 * num2 + num4 * num4);
		if (Math.Abs(num7 - num11) > 0.01 || Math.Abs(num8 - num12) > 0.01)
		{
			return null;
		}
		return value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Point val = default(Point);
		((Point)(ref val))._002Ector(_start.X, _start.Y);
		Point val2 = default(Point);
		((Point)(ref val2))._002Ector(_end.X, _end.Y);
		if (((Rect)(ref range)).Contains(val))
		{
			return ((Rect)(ref range)).Contains(val2);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Move(Point offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		_start = _start.Offset(offset);
		_end = _end.Offset(offset);
		ForcedRefresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D knsHEnGc8n(IMap P_0, Color P_1, double P_2)
	{
		LineGeometryModel3D lineGeometryModel3D = new LineGeometryModel3D();
		LineBuilder lineBuilder = new LineBuilder();
		Vector3 p = new Vector3((float)Start.X, AGVMap.Map.pathbaseheightFor3D, (float)(0.0 - Start.Y));
		Vector3 p2 = new Vector3((float)End.X, AGVMap.Map.pathbaseheightFor3D, (float)(0.0 - End.Y));
		lineBuilder.AddLine(p, p2);
		lineGeometryModel3D.Geometry = lineBuilder.ToLineGeometry3D(unshareVertices: true);
		lineGeometryModel3D.Color = P_1;
		lineGeometryModel3D.Thickness = P_2;
		return lineGeometryModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return knsHEnGc8n(map, BaseBrush3D, (double)BaseThickness * 0.15);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return knsHEnGc8n(map, BaseBrush3D, (double)BaseThickness * 1.5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		LineShape lineShape = new LineShape(id);
		lineShape.CopyValueFromOther(this);
		return lineShape;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void CopyValueFromOther(MapObjectBase other)
	{
		LineShape lineShape = other as LineShape;
		_start = lineShape._start;
		_end = lineShape._end;
		base.CopyValueFromOther(other);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static LineShape()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Black;
		BaseBrush3D = Color.Black;
		BaseThickness = 3;
		SelectedBrush = Brushes.Purple;
	}
}
