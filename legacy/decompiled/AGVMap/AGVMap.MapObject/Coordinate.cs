using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Serialization;
using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class Coordinate : MapObjectBase, I3DObject, IPointObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly Color BaseBrush3D;

	protected static readonly SolidColorBrush SelectedBrush;

	protected static readonly int StrokeThickness;

	[CompilerGenerated]
	private Element3D JSUH7sj8dY;

	protected double _angle;

	protected MapPoint _position;

	private ObservableCollection<MapPoint> y63HknMyI1;

	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JSUH7sj8dY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JSUH7sj8dY = value;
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
	public ObservableCollection<MapPoint> Points
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return y63HknMyI1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (y63HknMyI1 != value)
			{
				y63HknMyI1 = value;
				OnPropertyChanged("Points", refreshNeeded: true);
				y63HknMyI1.CollectionChanged += T7EHaTVWTo;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void T7EHaTVWTo(object P_0, NotifyCollectionChangedEventArgs P_1)
	{
		OnPropertyChanged("Points", refreshNeeded: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Coordinate()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(0, ObjectType.坐标系);
		UIelement3d = null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement P2gH1IW5CF(IMap P_0, Brush P_1, int P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Canvas val = new Canvas();
		Polygon val2 = new Polygon();
		((FrameworkElement)val2).ToolTip = CreateToolTip();
		((Shape)val2).Stroke = P_1;
		((Shape)val2).StrokeThickness = P_2;
		foreach (MapPoint point in Points)
		{
			val2.Points.Add(P_0.Map2Windows(new MapPoint(point.X + Position.X, point.Y + Position.Y)));
		}
		((Panel)val).Children.Add((UIElement)(object)val2);
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return P2gH1IW5CF(map, (Brush)(object)BaseBrush, StrokeThickness);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return P2gH1IW5CF(map, (Brush)(object)SelectedBrush, StrokeThickness);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D Jb9HT3BDba(IMap P_0, Color P_1, double P_2)
	{
		LineGeometryModel3D lineGeometryModel3D = new LineGeometryModel3D();
		LineBuilder lineBuilder = new LineBuilder();
		for (int i = 0; i < Points.Count - 1; i++)
		{
			Vector3 p = new Vector3((float)(Points[i].X + Position.X), AGVMap.Map.pathbaseheightFor3D, (float)(0.0 - (Points[i].Y + Position.Y)));
			Vector3 p2 = new Vector3((float)(Points[i + 1].X + Position.X), AGVMap.Map.pathbaseheightFor3D, (float)(0.0 - (Points[i + 1].Y + Position.Y)));
			lineBuilder.AddLine(p, p2);
		}
		lineGeometryModel3D.Geometry = lineBuilder.ToLineGeometry3D(unshareVertices: true);
		lineGeometryModel3D.Color = P_1;
		lineGeometryModel3D.Thickness = P_2;
		return lineGeometryModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return Jb9HT3BDba(map, BaseBrush3D, (double)StrokeThickness * 0.15);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return Jb9HT3BDba(map, BaseBrush3D, (double)StrokeThickness * 1.5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		return false;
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
	static Coordinate()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Black;
		BaseBrush3D = Color.Black;
		SelectedBrush = Brushes.Red;
		StrokeThickness = 10;
	}
}
