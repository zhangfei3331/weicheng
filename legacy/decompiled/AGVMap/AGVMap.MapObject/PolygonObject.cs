using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Xml.Serialization;
using AGV.Geometry;
using AGVSMap;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

[Guid("41476C3B-4352-461B-A72A-CCE9ED3B771E")]
public abstract class PolygonObject : MapObjectBase, IPolygonObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public Point offset;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass20_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal MapPoint _003CMove_003Eb__0(MapPoint item)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return item.Offset(offset);
		}
	}

	private ObservableCollection<MapPoint> EsPmngsr7Z;

	[XmlElement]
	public ObservableCollection<MapPoint> Points
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return EsPmngsr7Z;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (EsPmngsr7Z != value)
			{
				SetPoints(value);
				OnPropertyChanged("Points", refreshNeeded: true);
			}
		}
	}

	public double Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (Points.Count > 3)
			{
				IOrderedEnumerable<MapPoint> source = Points.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (MapPoint o) =>
				{
					return o.Y;
				});
				double val = source.Last().Y - source.First().Y;
				IOrderedEnumerable<MapPoint> source2 = Points.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (MapPoint o) =>
				{
					return o.X;
				});
				return Math.Max(source2.Last().X - source2.First().X, val);
			}
			return 0.0;
		}
	}

	public double Height
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (Points.Count > 3)
			{
				IOrderedEnumerable<MapPoint> source = Points.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (MapPoint o) =>
				{
					return o.Y;
				});
				double val = source.Last().Y - source.First().Y;
				IOrderedEnumerable<MapPoint> source2 = Points.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (MapPoint o) =>
				{
					return o.X;
				});
				return Math.Min(source2.Last().X - source2.First().X, val);
			}
			return 0.0;
		}
	}

	public Point Center
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (Points.Count > 3)
			{
				IOrderedEnumerable<MapPoint> source = Points.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (MapPoint o) =>
				{
					return o.Y;
				});
				double num = source.Last().Y - source.First().Y;
				IOrderedEnumerable<MapPoint> source2 = Points.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (MapPoint o) =>
				{
					return o.X;
				});
				double num2 = source2.Last().X - source2.First().X;
				if (num > num2)
				{
					return new Point((source.Last().Y + source.First().Y) * 0.5, (source2.Last().X + source2.First().X) * 0.5);
				}
				return new Point((source2.Last().X + source2.First().X) * 0.5, (source.Last().Y + source.First().Y) * 0.5);
			}
			return default(Point);
		}
	}

	public override string Description
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GetRegionString();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected PolygonObject(int objectId, ObjectType type)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, type);
		SetPoints(Enumerable.Empty<MapPoint>());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected PolygonObject(ObjectType type)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0, type);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetPolygonQuiet(IEnumerable<MapPoint> points)
	{
		SetPoints(points);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetPoints(IEnumerable<MapPoint> points)
	{
		if (EsPmngsr7Z != null)
		{
			EsPmngsr7Z.CollectionChanged -= FFfmttQUIj;
		}
		EsPmngsr7Z = new ObservableCollection<MapPoint>(points);
		EsPmngsr7Z.CollectionChanged += FFfmttQUIj;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void FFfmttQUIj(object P_0, NotifyCollectionChangedEventArgs P_1)
	{
		OnPropertyChanged("Points", refreshNeeded: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void Corner_Edit(object sender, RoutedEventArgs e)
	{
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)((FrameworkElement)((sender is Button) ? sender : null)).Tag;
		PropertyUpdateWindow propertyUpdateWindow = new PropertyUpdateWindow();
		((Window)propertyUpdateWindow).Title = "角点坐标修改";
		propertyUpdateWindow.txtPointId.Text = "角点@" + num;
		propertyUpdateWindow.txtPoint.Text = Points[num].ToString();
		if (((Window)propertyUpdateWindow).ShowDialog() == true)
		{
			try
			{
				MapPoint mapPoint = MapPoint.Parse(propertyUpdateWindow.txtPoint.Text);
				Point offset = default(Point);
				((Point)(ref offset))._002Ector(mapPoint.X - Points[num].X, mapPoint.Y - Points[num].Y);
				PointItemOffset(num, offset);
				List<PolygonObject> list = new List<PolygonObject>();
				List<int> list2 = new List<int>();
				list.Add(this);
				list2.Add(num);
				(base.Map as Map).m_undoredoBuffer.AddCommand(new EditCommandPolygonCornerMove(offset, list, list2));
			}
			catch (Exception ex)
			{
				MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			}
		}
		e.Handled = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void PointItemOffset(int index, Point offset)
	{
		Points[index] = new MapPoint(Points[index].X + ((Point)(ref offset)).X, Points[index].Y + ((Point)(ref offset)).Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetRegionString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (MapPoint point in Points)
		{
			stringBuilder.Append(point);
			stringBuilder.Append(";");
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Length--;
		}
		return stringBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void PolygonUpdate(object sender, MouseButtonEventArgs e)
	{
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		if (e.ClickCount != 2 && sender is Polygon)
		{
			return;
		}
		PolygonBaseUpdateWindow polygonBaseUpdateWindow = new PolygonBaseUpdateWindow();
		((Window)polygonBaseUpdateWindow).WindowStartupLocation = (WindowStartupLocation)1;
		if (((Window)polygonBaseUpdateWindow).ShowDialog() != true)
		{
			return;
		}
		try
		{
			double num = Convert.ToDouble(polygonBaseUpdateWindow.txtxshift.Text);
			double num2 = Convert.ToDouble(polygonBaseUpdateWindow.txtyshift.Text);
			if (Math.Abs(num - 0.0) > 0.0001)
			{
				for (int i = 0; i < Points.Count(); i++)
				{
					Points[i] = new MapPoint(Points[i].X - num, Points[i].Y);
				}
			}
			if (Math.Abs(num2 - 0.0) > 0.0001)
			{
				for (int j = 0; j < Points.Count(); j++)
				{
					Points[j] = new MapPoint(Points[j].X, Points[j].Y - num2);
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void CopyValueFromOther(MapObjectBase other)
	{
		PolygonObject polygonObject = other as PolygonObject;
		EsPmngsr7Z = new ObservableCollection<MapPoint>(polygonObject.Points);
		base.CopyValueFromOther(other);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Move(Point offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass20_0();
		CS_0024_003C_003E8__locals2.offset = offset;
		IEnumerable<MapPoint> collection = Points.Select([MethodImpl(MethodImplOptions.NoInlining)] (MapPoint item) =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return item.Offset(CS_0024_003C_003E8__locals2.offset);
		});
		Points = new ObservableCollection<MapPoint>(collection);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		foreach (MapPoint item in EsPmngsr7Z)
		{
			if (((Rect)(ref range)).Contains(new Point(item.X, item.Y)))
			{
				return true;
			}
		}
		return false;
	}
}
