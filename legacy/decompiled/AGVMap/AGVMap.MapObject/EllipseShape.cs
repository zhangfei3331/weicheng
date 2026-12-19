using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Serialization;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class EllipseShape : PointObject, IPointObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly int BaseThickness;

	protected static readonly SolidColorBrush SelectedBrush;

	private double gtkHCLMDhF;

	private double wkgH0BE9Ye;

	[XmlAttribute]
	public double Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return gtkHCLMDhF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (gtkHCLMDhF != value)
			{
				gtkHCLMDhF = value;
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
			return wkgH0BE9Ye;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (wkgH0BE9Ye != value)
			{
				wkgH0BE9Ye = value;
				OnPropertyChanged("Height", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EllipseShape(int id, Point center, double radius)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(id, ObjectType.椭圆);
		_position.X = ((Point)(ref center)).X;
		_position.Y = ((Point)(ref center)).Y;
		_angle = 0.0;
		gtkHCLMDhF = radius * 2.0;
		wkgH0BE9Ye = radius * 2.0;
		base.ObjectId = id;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EllipseShape()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EllipseShape(int id)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(id, ObjectType.椭圆);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected EllipseShape(int id, ObjectType type)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(id, type);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement es4HQOXFi7(IMap P_0, SolidColorBrush P_1, int P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_00ef: Expected O, but got Unknown
		Ellipse val = new Ellipse
		{
			ToolTip = CreateToolTip(),
			Height = Height * (double)AGVMap.Map.GUIRATIO,
			Width = Width * (double)AGVMap.Map.GUIRATIO,
			Stroke = (Brush)(object)P_1,
			StrokeThickness = P_2
		};
		Point val2 = P_0.Map2Windows(new MapPoint(base.Position.X - Width / 2.0, base.Position.Y + Height / 2.0));
		Canvas.SetLeft((UIElement)val, ((Point)(ref val2)).X);
		Canvas.SetTop((UIElement)val, ((Point)(ref val2)).Y);
		((UIElement)val).RenderTransform = (Transform)new RotateTransform
		{
			Angle = base.Angle.Rad2Angle(),
			CenterX = ((Point)(ref val2)).X,
			CenterY = ((Point)(ref val2)).Y
		};
		return (FrameworkElement)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return es4HQOXFi7(map, BaseBrush, BaseThickness);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return es4HQOXFi7(map, SelectedBrush, BaseThickness * 3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static EllipseShape()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Black;
		BaseThickness = 2;
		SelectedBrush = Brushes.Red;
	}
}
