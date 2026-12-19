using System;
using System.Collections.Generic;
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

public class PathPoint : PointObject, I3DObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly PhongMaterial BaseBrush3D;

	protected static readonly int BaseSize;

	protected static readonly SolidColorBrush SelectedBrush;

	[CompilerGenerated]
	private Element3D N3gHPGOTVD;

	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return N3gHPGOTVD;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			N3gHPGOTVD = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PathPoint()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PathPoint(int objectId)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, ObjectType.路径关键节点);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel(int id, MapPoint position, MapLayer mapLayer)
	{
		SetMapObjetQuite(id, mapLayer);
		SetPointQuiet(position, 0.0);
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement A7tHh9xoG5(IMap P_0, SolidColorBrush P_1, int P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		Ellipse val = new Ellipse();
		((FrameworkElement)val).ToolTip = CreateToolTip();
		((Shape)val).Fill = (Brush)(object)P_1;
		((FrameworkElement)val).Height = P_2;
		((FrameworkElement)val).Width = P_2;
		Point val2 = P_0.Map2Windows(base.Position);
		Canvas.SetLeft((UIElement)(object)val, ((Point)(ref val2)).X - ((FrameworkElement)val).Height / 2.0);
		Canvas.SetTop((UIElement)(object)val, ((Point)(ref val2)).Y - ((FrameworkElement)val).Height / 2.0);
		if (base.IsSelected)
		{
			((UIElement)val).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(LN5HXlJe8c);
		}
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return A7tHh9xoG5(map, BaseBrush, BaseSize);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return A7tHh9xoG5(map, SelectedBrush, BaseSize * 2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void LN5HXlJe8c(object P_0, MouseButtonEventArgs P_1)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (P_1.ClickCount != 2)
		{
			return;
		}
		ChangenodecoordWindow changenodecoordWindow = new ChangenodecoordWindow(base.Position);
		((Window)changenodecoordWindow).WindowStartupLocation = (WindowStartupLocation)1;
		if (((Window)changenodecoordWindow).ShowDialog() == true)
		{
			try
			{
				Point offset = default(Point);
				((Point)(ref offset))._002Ector(Convert.ToDouble(changenodecoordWindow.xcoord.Text) - base.Position.X, Convert.ToDouble(changenodecoordWindow.ycoord.Text) - base.Position.Y);
				Move(offset);
				ForcedRefresh();
				List<IDrawObject> list = new List<IDrawObject>();
				list.Add(this);
				(base.Map as Map).m_undoredoBuffer.AddCommand(new EditCommandMove(offset, list));
			}
			catch (Exception ex)
			{
				MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D XV8Hilc8Fp(IMap P_0, PhongMaterial P_1, double P_2)
	{
		MeshGeometryModel3D meshGeometryModel3D = new MeshGeometryModel3D();
		MeshBuilder meshBuilder = new MeshBuilder();
		meshBuilder.AddCone(new Vector3((float)base.Position.X, 0f, (float)(0.0 - base.Position.Y)), new Vector3(0f, 1f, 0f), P_2, P_2, AGVMap.Map.pathbaseheightFor3D, baseCap: true, topCap: true, 40);
		meshGeometryModel3D.Geometry = meshBuilder.ToMeshGeometry3D();
		meshGeometryModel3D.Material = P_1;
		return meshGeometryModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return XV8Hilc8Fp(map, BaseBrush3D, (double)BaseSize * 0.001);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return XV8Hilc8Fp(map, BaseBrush3D, (double)BaseSize * 0.001);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		PathPoint pathPoint = new PathPoint(id);
		pathPoint.CopyValueFromOther(this);
		return pathPoint;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static PathPoint()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Red;
		BaseBrush3D = PhongMaterials.Red;
		BaseSize = 50;
		SelectedBrush = Brushes.Green;
	}
}
