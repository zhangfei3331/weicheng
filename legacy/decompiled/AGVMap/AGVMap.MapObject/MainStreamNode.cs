using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class MainStreamNode : PointObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly double BaseScale;

	protected static readonly SolidColorBrush SelectedBrush;

	protected static readonly double Maplength;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainStreamNode()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainStreamNode(int id)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(id, ObjectType.主干道节点);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainStreamNode(int id, MapPoint position, MapLayer mapLayer)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector();
		SetMapObjetQuite(id, mapLayer);
		base.Position = position;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement oIOOb17MWG(IMap P_0, SolidColorBrush P_1, double P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Button val = new Button();
		((FrameworkElement)val).ToolTip = CreateToolTip();
		((Control)val).Background = (Brush)(object)P_1;
		((FrameworkElement)val).Height = P_2 * Maplength * (double)AGVMap.Map.GUIRATIO;
		((FrameworkElement)val).Width = P_2 * Maplength * (double)AGVMap.Map.GUIRATIO;
		Point val2 = P_0.Map2Windows(base.Position);
		Canvas.SetLeft((UIElement)(object)val, ((Point)(ref val2)).X - ((FrameworkElement)val).Width / 2.0);
		Canvas.SetTop((UIElement)(object)val, ((Point)(ref val2)).Y - ((FrameworkElement)val).Height / 2.0);
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Point change_node_coordinate_window(object sender, MouseButtonEventArgs e)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		ChangenodecoordWindow changenodecoordWindow = new ChangenodecoordWindow(base.Position);
		((Window)changenodecoordWindow).WindowStartupLocation = (WindowStartupLocation)1;
		if (((Window)changenodecoordWindow).ShowDialog() == true)
		{
			try
			{
				MapPoint mapPoint = new MapPoint(Convert.ToDouble(changenodecoordWindow.xcoord.Text), Convert.ToDouble(changenodecoordWindow.ycoord.Text));
				return new Point(mapPoint.X - base.Position.X, mapPoint.Y - base.Position.Y);
			}
			catch (Exception ex)
			{
				MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			}
		}
		return new Point(0.0, 0.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return oIOOb17MWG(map, BaseBrush, BaseScale);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return oIOOb17MWG(map, SelectedBrush, BaseScale * 2.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Move(Point offset)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		base.Move(offset);
		RefreshRelatedLines();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RefreshRelatedLines()
	{
		if (base.Map == null || !(base.Map as Map).Layers[LayerName.路径].MapObjects.OfType<MainStreamLine>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamLine P_0) =>
		{
			return P_0.Index1 == base.ObjectId || P_0.Index2 == base.ObjectId;
		}).Any())
		{
			return;
		}
		foreach (MainStreamLine item in (base.Map as Map).Layers[LayerName.路径].MapObjects.OfType<MainStreamLine>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamLine P_0) =>
		{
			return P_0.Index1 == base.ObjectId || P_0.Index2 == base.ObjectId;
		}))
		{
			item.RefreshAsNode();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		MainStreamNode mainStreamNode = new MainStreamNode(id);
		mainStreamNode.CopyValueFromOther(this);
		return mainStreamNode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MainStreamNode()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Blue;
		BaseScale = 1.0;
		SelectedBrush = Brushes.Green;
		Maplength = 0.10000000149011612;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool yiUOmpceI8(MainStreamLine P_0)
	{
		if (P_0.Index1 != base.ObjectId)
		{
			return P_0.Index2 == base.ObjectId;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool DkZOOZXQgJ(MainStreamLine P_0)
	{
		if (P_0.Index1 != base.ObjectId)
		{
			return P_0.Index2 == base.ObjectId;
		}
		return true;
	}
}
