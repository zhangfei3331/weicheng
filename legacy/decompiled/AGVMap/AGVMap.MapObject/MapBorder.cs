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

public class MapBorder : MapObjectBase, I3DObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly Color BaseBrush3D;

	protected static readonly int EdgeBaseSize;

	protected static readonly SolidColorBrush SelectedBrush;

	[CompilerGenerated]
	private Element3D dK5mPTd2rd;

	protected double _angle;

	protected MapPoint _position;

	private double X3imaIMUUS;

	private double aldm1JfBto;

	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dK5mPTd2rd;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			dK5mPTd2rd = value;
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

	[XmlAttribute]
	public double Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return X3imaIMUUS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (X3imaIMUUS != value)
			{
				X3imaIMUUS = value;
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
			return aldm1JfBto;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (aldm1JfBto != value)
			{
				aldm1JfBto = value;
				OnPropertyChanged("Height", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapBorder()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapBorder(int objectId)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, ObjectType.边框);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement X7KmX7IYsZ(IMap P_0, SolidColorBrush P_1, int P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		Rectangle val = new Rectangle();
		((FrameworkElement)val).Height = Height * (double)AGVMap.Map.GUIRATIO;
		((FrameworkElement)val).Width = Width * (double)AGVMap.Map.GUIRATIO;
		((Shape)val).Stroke = (Brush)(object)P_1;
		((Shape)val).StrokeThickness = P_2;
		Point val2 = P_0.Map2Windows(Position);
		Canvas.SetLeft((UIElement)(object)val, ((Point)(ref val2)).X - ((FrameworkElement)val).Width / 2.0);
		Canvas.SetTop((UIElement)(object)val, ((Point)(ref val2)).Y - ((FrameworkElement)val).Height / 2.0);
		((UIElement)val).RenderTransform = (Transform)new RotateTransform
		{
			Angle = Angle.Rad2Angle(),
			CenterX = ((Point)(ref val2)).X,
			CenterY = ((Point)(ref val2)).Y
		};
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return X7KmX7IYsZ(map, BaseBrush, EdgeBaseSize);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return X7KmX7IYsZ(map, SelectedBrush, (int)((double)EdgeBaseSize * 1.5));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D hxGmim1hZ0(IMap P_0, Color P_1, double P_2)
	{
		LineGeometryModel3D lineGeometryModel3D = new LineGeometryModel3D();
		LineBuilder lineBuilder = new LineBuilder();
		lineBuilder.AddBox(new Vector3((float)Position.X, 0f, 0f - (float)Position.Y), Width, AGVMap.Map.pathbaseheightFor3D, Height);
		lineGeometryModel3D.Geometry = lineBuilder.ToLineGeometry3D(unshareVertices: true);
		lineGeometryModel3D.Color = P_1;
		lineGeometryModel3D.Thickness = P_2;
		return lineGeometryModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return hxGmim1hZ0(map, BaseBrush3D, (double)EdgeBaseSize * 0.5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return hxGmim1hZ0(map, BaseBrush3D, (double)EdgeBaseSize * 1.5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Move(Point offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Position = Position.Offset(offset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		return ((Rect)(ref range)).Contains(new Point(Position.X, Position.Y));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MapBorder()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Red;
		BaseBrush3D = Color.Red;
		EdgeBaseSize = 10;
		SelectedBrush = Brushes.Blue;
	}
}
