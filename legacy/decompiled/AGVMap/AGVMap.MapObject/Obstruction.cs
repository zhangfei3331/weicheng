using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Serialization;
using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class Obstruction : PolygonObject, I3DObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly PhongMaterial BaseBrush3D;

	protected static readonly Color BaseBrush3D_2;

	protected static readonly int NodeButtonSize;

	protected static readonly SolidColorBrush SelectedBrush;

	[CompilerGenerated]
	private Element3D dQvjYbmFUD;

	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dQvjYbmFUD;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			dQvjYbmFUD = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Obstruction()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Obstruction(int objectId)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, ObjectType.障碍物);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement TDYjn73RtU(IMap P_0, SolidColorBrush P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		Canvas val = new Canvas();
		int num = 0;
		Polygon val2 = new Polygon();
		((FrameworkElement)val2).ToolTip = CreateToolTip();
		((Shape)val2).Fill = (Brush)(object)P_1;
		foreach (MapPoint point in base.Points)
		{
			val2.Points.Add(P_0.Map2Windows(point));
			if (base.IsSelected)
			{
				Button val3 = new Button();
				((FrameworkElement)val3).Width = NodeButtonSize;
				((FrameworkElement)val3).Height = NodeButtonSize;
				((Control)val3).Background = (Brush)(object)Brushes.Black;
				Point val4 = P_0.Map2Windows(point);
				((FrameworkElement)val3).Tag = num;
				Canvas.SetLeft((UIElement)(object)val3, ((Point)(ref val4)).X - ((FrameworkElement)val3).Width / 2.0);
				Canvas.SetTop((UIElement)(object)val3, ((Point)(ref val4)).Y - ((FrameworkElement)val3).Height / 2.0);
				((Panel)val).Children.Add((UIElement)(object)val3);
				((UIElement)val3).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(base.Corner_Edit);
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
	protected override FrameworkElement CreateShape(IMap map)
	{
		return TDYjn73RtU(map, BaseBrush);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return TDYjn73RtU(map, SelectedBrush);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D KX5jA6LwdY(IMap P_0, PhongMaterial P_1, Color P_2)
	{
		MapPoint b = new MapPoint(base.Center.X, base.Center.Y);
		double num = MapPoint.MapptDist(base.Points[0], b);
		if (base.Points.Count == 4 && Math.Abs(MapPoint.MapptDist(base.Points[1], b) - num) < 0.0001 && Math.Abs(MapPoint.MapptDist(base.Points[2], b) - num) < 0.0001 && Math.Abs(MapPoint.MapptDist(base.Points[3], b) - num) < 0.0001)
		{
			MeshGeometryModel3D meshGeometryModel3D = new MeshGeometryModel3D();
			MeshBuilder meshBuilder = new MeshBuilder();
			meshGeometryModel3D.Geometry = meshBuilder.ToMeshGeometry3D();
			meshGeometryModel3D.Material = P_1;
			return meshGeometryModel3D;
		}
		LineGeometryModel3D lineGeometryModel3D = new LineGeometryModel3D();
		LineBuilder lineBuilder = new LineBuilder();
		int num2 = base.Points.Count();
		for (int i = 0; i < num2; i++)
		{
			lineBuilder.AddLine(new Vector3((float)base.Points[i].X, AGVMap.Map.pathbaseheightFor3D, 0f - (float)base.Points[i].Y), new Vector3((float)base.Points[(i + 1) % num2].X, AGVMap.Map.pathbaseheightFor3D, 0f - (float)base.Points[(i + 1) % num2].Y));
		}
		lineGeometryModel3D.Geometry = lineBuilder.ToLineGeometry3D(unshareVertices: true);
		lineGeometryModel3D.Color = P_2;
		lineGeometryModel3D.Thickness = 2.0;
		return lineGeometryModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return KX5jA6LwdY(map, BaseBrush3D, BaseBrush3D_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return KX5jA6LwdY(map, BaseBrush3D, BaseBrush3D_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		Obstruction obstruction = new Obstruction(id);
		obstruction.CopyValueFromOther(this);
		return obstruction;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Obstruction()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Gray;
		BaseBrush3D = PhongMaterials.LightGray;
		BaseBrush3D_2 = Color.Gray;
		NodeButtonSize = 100;
		SelectedBrush = Brushes.Red;
	}
}
