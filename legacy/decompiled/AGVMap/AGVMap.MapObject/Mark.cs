using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Serialization;
using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class Mark : PointObject, I3DObject
{
	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly PhongMaterial BaseBrush3D;

	protected static readonly int BaseSize;

	protected static readonly SolidColorBrush SelectedBrush;

	[CompilerGenerated]
	private Element3D kDNjtau1Zy;

	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return kDNjtau1Zy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			kDNjtau1Zy = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mark()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Mark(int objectId)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, ObjectType.Mark);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel1(int id, MapPoint position, double angle, MapLayer mapLayer, double markheight, int marksize)
	{
		SetMapObjetQuite(id, mapLayer);
		SetPointQuiet(position, angle);
		SetPointQuiet1(markheight, marksize);
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel2(int id, MapPoint position, double angle, MapLayer mapLayer, int marksize)
	{
		SetMapObjetQuite(id, mapLayer);
		SetPointQuiet(position, angle);
		SetPointQuiet2(marksize);
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel(int id, MapPoint position, double angle, MapLayer mapLayer)
	{
		SetMapObjetQuite(id, mapLayer);
		SetPointQuiet(position, angle);
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement YoIj006JKe(IMap P_0, SolidColorBrush P_1, int P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		Rectangle val = new Rectangle();
		((FrameworkElement)val).ToolTip = CreateToolTip();
		((Shape)val).Fill = (Brush)(object)P_1;
		((FrameworkElement)val).Height = P_2;
		((FrameworkElement)val).Width = P_2;
		Point val2 = P_0.Map2Windows(base.Position);
		Canvas.SetLeft((UIElement)(object)val, ((Point)(ref val2)).X - ((FrameworkElement)val).Width / 2.0);
		Canvas.SetTop((UIElement)(object)val, ((Point)(ref val2)).Y - ((FrameworkElement)val).Height / 2.0);
		((FrameworkElement)val).LayoutTransform = (Transform)new RotateTransform
		{
			Angle = base.Angle.Rad2Angle(),
			CenterX = ((Point)(ref val2)).X,
			CenterY = ((Point)(ref val2)).Y
		};
		if (base.IsSelected)
		{
			((UIElement)val).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(cZ5jENt0MF);
		}
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return YoIj006JKe(map, BaseBrush, BaseSize);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return YoIj006JKe(map, SelectedBrush, BaseSize * 2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void cZ5jENt0MF(object P_0, MouseButtonEventArgs P_1)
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
	private Element3D WjUjpAWjqG(IMap P_0, PhongMaterial P_1, double P_2)
	{
		MeshGeometryModel3D meshGeometryModel3D = new MeshGeometryModel3D();
		MeshBuilder meshBuilder = new MeshBuilder();
		meshBuilder.AddBox(new Vector3((float)base.Position.X, 0f, (float)(0.0 - base.Position.Y)), P_2, AGVMap.Map.pathbaseheightFor3D, P_2, BoxFaces.All);
		meshGeometryModel3D.Geometry = meshBuilder.ToMeshGeometry3D();
		meshGeometryModel3D.Material = P_1;
		return meshGeometryModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return WjUjpAWjqG(map, BaseBrush3D, (double)BaseSize * 0.002);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return WjUjpAWjqG(map, BaseBrush3D, (double)BaseSize * 0.002);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		Mark mark = new Mark(id);
		mark.CopyValueFromOther(this);
		return mark;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Export(string file, IEnumerable<Mark> marks)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		XmlDeclaration val2 = val.CreateXmlDeclaration("1.0", "UTF-8", (string)null);
		((XmlNode)val).AppendChild((XmlNode)(object)val2);
		XmlElement val3 = val.CreateElement("ArrayOfMarker");
		((XmlNode)val).AppendChild((XmlNode)(object)val3);
		foreach (Mark item in marks.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Mark item) =>
		{
			return item.ObjectId;
		}))
		{
			XmlElement val4 = val.CreateElement("marker");
			val4.SetAttribute("markId", item.ObjectId.ToString());
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("x", (item.Position.X * 1000.0).ToString("F1"));
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("y", (item.Position.Y * 1000.0).ToString("F1"));
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("theta", (item.Angle * 57.2957795).ToString("F5"));
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("dSize", item.MarkSize.ToString());
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("height", (item.MarkHeight * 1000.0).ToString());
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
		}
		val.Save(file);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ExportDown(string file, IEnumerable<Mark> marks)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		XmlDeclaration val2 = val.CreateXmlDeclaration("1.0", "UTF-8", (string)null);
		((XmlNode)val).AppendChild((XmlNode)(object)val2);
		XmlElement val3 = val.CreateElement("ArrayOfMarker");
		((XmlNode)val).AppendChild((XmlNode)(object)val3);
		foreach (Mark item in marks.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Mark item) =>
		{
			return item.ObjectId;
		}))
		{
			XmlElement val4 = val.CreateElement("marker");
			val4.SetAttribute("markId", item.ObjectId.ToString());
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("x", (item.Position.X * 1000.0).ToString("F1"));
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("y", (item.Position.Y * 1000.0).ToString("F1"));
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("theta", (item.Angle * 57.2957795).ToString("F5"));
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("dSize", item.MarkSize.ToString());
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
		}
		val.Save(file);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Mark()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Gold;
		BaseBrush3D = PhongMaterials.Yellow;
		BaseSize = 50;
		SelectedBrush = Brushes.Green;
	}
}
