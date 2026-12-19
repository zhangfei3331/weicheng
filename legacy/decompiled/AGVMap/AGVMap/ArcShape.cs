using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Serialization;
using AGVMap.MapObject;
using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class ArcShape : MapObjectBase, I3DObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly Color BaseBrush3D;

	protected static readonly int EdgeBaseThickness;

	protected static readonly SolidColorBrush SelectedBrush;

	protected MapPoint _position;

	[CompilerGenerated]
	private Element3D BRobkjr4gm;

	private double fdCbQp5sWV;

	private double s92bC8ElKe;

	private double Uijb0oYgR1;

	private double f3qbEc08GA;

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

	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return BRobkjr4gm;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			BRobkjr4gm = value;
		}
	}

	[XmlElement]
	public double StartAngle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return fdCbQp5sWV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (fdCbQp5sWV != value)
			{
				fdCbQp5sWV = value;
				OnPropertyChanged("StartAngle", refreshNeeded: true);
			}
		}
	}

	[XmlElement]
	public double EndAngle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return s92bC8ElKe;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (s92bC8ElKe != value)
			{
				s92bC8ElKe = value;
				OnPropertyChanged("EndAngle", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public double Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Uijb0oYgR1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (Uijb0oYgR1 != value)
			{
				Uijb0oYgR1 = value;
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
			return f3qbEc08GA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (f3qbEc08GA != value)
			{
				f3qbEc08GA = value;
				OnPropertyChanged("Height", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ArcShape(int id, Point center, double radius, double startang, double endang)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(id, ObjectType.圆弧);
		_position.X = ((Point)(ref center)).X;
		_position.Y = ((Point)(ref center)).Y;
		fdCbQp5sWV = startang;
		s92bC8ElKe = endang;
		Uijb0oYgR1 = radius * 2.0;
		f3qbEc08GA = radius * 2.0;
		base.ObjectId = id;
		UIelement3d = null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ArcShape()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(0, ObjectType.圆弧);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected ArcShape(int id, ObjectType type)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(id, type);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement Pk7bTvVRj0(IMap P_0, SolidColorBrush P_1, int P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		Path val = new Path();
		LazyLoadToolTip((FrameworkElement)(object)val);
		((Shape)val).Stroke = (Brush)(object)P_1;
		((Shape)val).StrokeThickness = P_2;
		PathFigureCollection val2 = new PathFigureCollection();
		val.Data = (Geometry)new PathGeometry
		{
			Figures = val2
		};
		PathSegmentCollection val3 = new PathSegmentCollection();
		PathFigure val4 = new PathFigure();
		MapPoint map = new MapPoint(Position.X + Width * 0.5 * Math.Cos(StartAngle), Position.Y + Height * 0.5 * Math.Sin(StartAngle));
		val4.StartPoint = P_0.Map2Windows(map);
		val3.Add((PathSegment)new ArcSegment
		{
			Point = P_0.Map2Windows(new MapPoint(Position.X + Width * 0.5 * Math.Cos(EndAngle), Position.Y + Height * 0.5 * Math.Sin(EndAngle))),
			Size = new Size(Width * 0.5 * (double)AGVMap.Map.GUIRATIO, Height * 0.5 * (double)AGVMap.Map.GUIRATIO),
			SweepDirection = (SweepDirection)0
		});
		val4.Segments = val3;
		val2.Add(val4);
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return Pk7bTvVRj0(map, BaseBrush, EdgeBaseThickness);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return Pk7bTvVRj0(map, SelectedBrush, EdgeBaseThickness * 6);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D LHtb7WPYZI(IMap P_0, Color P_1, double P_2)
	{
		LineGeometryModel3D lineGeometryModel3D = new LineGeometryModel3D();
		LineBuilder lineBuilder = new LineBuilder();
		lineBuilder.AddYPlaneArc(startAngle: (float)Math.Min(0.0 - StartAngle, 0.0 - EndAngle), EndAngle: (float)Math.Max(0.0 - StartAngle, 0.0 - EndAngle), radius: (float)Width * 0.5f, segments: 40, centerx: (float)Position.X, centerz: 0f - (float)Position.Y, heighty: AGVMap.Map.pathbaseheightFor3D);
		lineGeometryModel3D.Geometry = lineBuilder.ToLineGeometry3D(unshareVertices: true);
		lineGeometryModel3D.Color = P_1;
		lineGeometryModel3D.Thickness = P_2;
		return lineGeometryModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return LHtb7WPYZI(map, BaseBrush3D, (double)EdgeBaseThickness * 0.15);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return LHtb7WPYZI(map, BaseBrush3D, (double)EdgeBaseThickness * 1.5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Move(Point offset)
	{
		Position = new MapPoint(Position.X + ((Point)(ref offset)).X, Position.Y + ((Point)(ref offset)).Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ArcShape()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Black;
		BaseBrush3D = Color.Black;
		EdgeBaseThickness = 2;
		SelectedBrush = Brushes.Red;
	}
}
