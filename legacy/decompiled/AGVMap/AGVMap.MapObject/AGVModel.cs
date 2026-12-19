using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Xml.Serialization;
using AGVMap.HelperFunctions;
using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using g5L695wqDfUkqbXGhN;
using lJDWBq4RmlISw8hyjt;

namespace AGVMap.MapObject;

public class AGVModel : PolygonObject, Of4a4tSnuFNoDGNyay, I3DObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass68_0
	{
		public double AngleThreshold;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass68_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CDist_to_4side_Wall_003Eb__0(Tuple<double, Point, int, double> o)
		{
			return GeometryUtils.AngleDiff(o.Item4, 0.0) < AngleThreshold;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CDist_to_4side_Wall_003Eb__1(Tuple<double, Point, int, double> o)
		{
			return GeometryUtils.AngleDiff(o.Item4, Math.PI / 2.0) < AngleThreshold;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CDist_to_4side_Wall_003Eb__2(Tuple<double, Point, int, double> o)
		{
			return GeometryUtils.AngleDiff(o.Item4, Math.PI) < AngleThreshold;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CDist_to_4side_Wall_003Eb__3(Tuple<double, Point, int, double> o)
		{
			return GeometryUtils.AngleDiff(o.Item4, 4.71238898038469) < AngleThreshold;
		}
	}

	private static readonly List<string> tTmOVDD0TY;

	private static readonly List<string> UwNO263FMc;

	protected static readonly int LaserRegionBoundaryThickness;

	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly int AGVBoundaryThickness;

	protected static readonly int ButtonSize;

	protected static readonly SolidColorBrush SelectedBrush;

	protected static readonly Color LaserRegionColor;

	protected static readonly Color RunSpaceColor;

	protected static readonly Color TextColor3D;

	protected static readonly int FontSize3D;

	protected static readonly PhongMaterial SphereColor3D;

	protected static readonly double SphereSize;

	protected static readonly PhongMaterial BoxColor3D;

	private Window xQtO55EoAu;

	[CompilerGenerated]
	private Element3D mgQORINxGO;

	private string I5oOgDHmI2;

	protected double _angle;

	protected MapPoint _position;

	private List<AGVModelLaserRegion> y4aOo65vdD;

	private List<string> mqWOdyO7RL;

	private List<string> DJdOB9criL;

	private AGVModelState A5QOlqZoWV;

	private bool uEGOynCMBw;

	private double fSMOF08HuC;

	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mgQORINxGO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			mgQORINxGO = value;
		}
	}

	[XmlElement]
	public string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return I5oOgDHmI2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (I5oOgDHmI2 != value)
			{
				I5oOgDHmI2 = value;
				OnPropertyChanged("Name", refreshNeeded: false);
			}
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
	public List<AGVModelLaserRegion> LaserRegion
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return y4aOo65vdD;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (y4aOo65vdD != value)
			{
				y4aOo65vdD = value;
				OnPropertyChanged("LaserRegion", refreshNeeded: true);
			}
		}
	}

	[XmlArray("ImageNames")]
	[XmlArrayItem("ImageName")]
	public List<string> ImageNames
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return mqWOdyO7RL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (mqWOdyO7RL != value)
			{
				mqWOdyO7RL = value;
				OnPropertyChanged("ImageNames", refreshNeeded: true);
			}
		}
	}

	[XmlArray("ObjNames")]
	[XmlArrayItem("ObjName")]
	public List<string> ObjNames
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return DJdOB9criL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (DJdOB9criL != value)
			{
				DJdOB9criL = value;
				OnPropertyChanged("ObjNames", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public AGVModelState State
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return A5QOlqZoWV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (A5QOlqZoWV != value)
			{
				A5QOlqZoWV = value;
				OnPropertyChanged("State", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public bool IsImageDisplayMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return uEGOynCMBw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (uEGOynCMBw != value)
			{
				uEGOynCMBw = value;
				OnPropertyChanged("IsImageDisplayMode", refreshNeeded: true);
			}
		}
	}

	[XmlIgnore]
	public double LiftHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return fSMOF08HuC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (fSMOF08HuC != value)
			{
				fSMOF08HuC = value;
				OnPropertyChanged("LiftHeight", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVModel(int id)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(id, ObjectType.小车模型);
		y4aOo65vdD = new List<AGVModelLaserRegion>();
		mqWOdyO7RL = new List<string>();
		DJdOB9criL = new List<string>();
		A5QOlqZoWV = AGVModelState.StandBy;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVModel()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVModel(AGVModel rhs, MapPoint newpos, double newangle)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector();
		_position = newpos;
		_angle = newangle;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel(int id, MapPoint pos, double angle, ObservableCollection<MapPoint> allpoints, MapLayer mapLayer, bool isimagemode = false, AGVModelState state = AGVModelState.StandBy)
	{
		SetMapObjetQuite(id, mapLayer);
		SetPolygonQuiet(allpoints);
		_position = pos;
		_angle = angle;
		A5QOlqZoWV = state;
		uEGOynCMBw = isimagemode;
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IList<List<Point>> ConstructOuterBound()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		List<List<Point>> list = new List<List<Point>>();
		list.Add(new List<Point>());
		foreach (MapPoint point in base.Points)
		{
			double num = Math.Sqrt(Math.Pow(point.X, 2.0) + Math.Pow(point.Y, 2.0));
			double num2 = Math.Atan2(point.Y, point.X) + Angle;
			double x = Position.X + num * Math.Cos(num2);
			double y = Position.Y + num * Math.Sin(num2);
			MapPoint map = new MapPoint(x, y);
			list[0].Add((base.Map as Map).Map2Windows(map));
		}
		foreach (AGVModelLaserRegion item in LaserRegion)
		{
			if (!item.IsTouchDetect)
			{
				continue;
			}
			List<Point> list2 = new List<Point>();
			foreach (MapPoint point2 in item.Points)
			{
				double num3 = Math.Sqrt(Math.Pow(point2.X, 2.0) + Math.Pow(point2.Y, 2.0));
				double num4 = Math.Atan2(point2.Y, point2.X) + Angle;
				double x2 = Position.X + num3 * Math.Cos(num4);
				double y2 = Position.Y + num3 * Math.Sin(num4);
				MapPoint map2 = new MapPoint(x2, y2);
				list2.Add((base.Map as Map).Map2Windows(map2));
			}
			list.Add(list2);
		}
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string CreateToolTip()
	{
		return base.ObjectType.ToString() + " 编号:" + base.ObjectId + " 名称:" + Name + " @中心坐标 X:" + Position.X.ToString("F3") + ", Y:" + Position.Y.ToString("F3");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement Q8YOjPuwUE(IMap P_0, SolidColorBrush P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected O, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected O, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected O, but got Unknown
		Canvas val = new Canvas();
		string toolTip = CreateToolTip();
		bool flag = base.MapLayer.Name == "RunSpace";
		Polygon val2 = new Polygon();
		((Shape)val2).Stroke = (Brush)(object)Brushes.LightBlue;
		((Shape)val2).StrokeThickness = AGVBoundaryThickness;
		((FrameworkElement)val2).ToolTip = toolTip;
		int num = 0;
		foreach (MapPoint point in base.Points)
		{
			double num2 = Math.Sqrt(Math.Pow(point.X, 2.0) + Math.Pow(point.Y, 2.0));
			double num3 = Math.Atan2(point.Y, point.X) + Angle;
			double x = Position.X + num2 * Math.Cos(num3);
			double y = Position.Y + num2 * Math.Sin(num3);
			MapPoint map = new MapPoint(x, y);
			val2.Points.Add(P_0.Map2Windows(map));
			if (base.IsSelected)
			{
				Button val3 = new Button();
				((FrameworkElement)val3).Width = ButtonSize;
				((FrameworkElement)val3).Height = ButtonSize;
				((Control)val3).Background = (Brush)(object)Brushes.Black;
				Point val4 = P_0.Map2Windows(map);
				((FrameworkElement)val3).Tag = num;
				Canvas.SetLeft((UIElement)(object)val3, ((Point)(ref val4)).X - ((FrameworkElement)val3).Width / 2.0);
				Canvas.SetTop((UIElement)(object)val3, ((Point)(ref val4)).Y - ((FrameworkElement)val3).Height / 2.0);
				((Panel)val).Children.Add((UIElement)(object)val3);
				((UIElement)val3).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(base.Corner_Edit);
				num++;
			}
		}
		if (!flag)
		{
			((Shape)val2).Fill = (Brush)(object)P_1;
		}
		if (base.IsSelected)
		{
			((UIElement)val).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(qQdOSEj3Q9);
		}
		if (IsImageDisplayMode && !flag)
		{
			P_0.Map2Windows(Position);
			Point val5 = P_0.Map2Windows(new MapPoint(base.Center.X + Position.X, base.Center.Y + Position.Y));
			RotateTransform renderTransform = new RotateTransform(0.0 - Angle.Rad2Angle(), (base.Width * 0.5 - base.Center.X) * (double)AGVMap.Map.GUIRATIO, (base.Height * 0.5 - base.Center.Y) * (double)AGVMap.Map.GUIRATIO);
			Image val6 = new Image
			{
				Width = base.Width * (double)AGVMap.Map.GUIRATIO,
				Height = base.Height * (double)AGVMap.Map.GUIRATIO,
				Source = (ImageSource)(object)ImageCache.GetImageByName("agv.png"),
				Stretch = (Stretch)1,
				ToolTip = toolTip,
				RenderTransform = (Transform)(object)renderTransform
			};
			Canvas.SetLeft((UIElement)(object)val6, ((Point)(ref val5)).X - ((FrameworkElement)val6).Width / 2.0);
			Canvas.SetTop((UIElement)(object)val6, ((Point)(ref val5)).Y - ((FrameworkElement)val6).Height / 2.0);
			((Panel)val).Children.Add((UIElement)(object)val6);
		}
		else
		{
			((Panel)val).Children.Add((UIElement)(object)val2);
		}
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return Q8YOjPuwUE(map, BaseBrush);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return Q8YOjPuwUE(map, SelectedBrush);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void l7aOHoYhar(object P_0, MouseButtonEventArgs P_1)
	{
		xQtO55EoAu.Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void qQdOSEj3Q9(object P_0, MouseButtonEventArgs P_1)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		if (P_1.ClickCount == 2)
		{
			xQtO55EoAu = new Window();
			xQtO55EoAu.SizeToContent = (SizeToContent)3;
			xQtO55EoAu.ResizeMode = (ResizeMode)0;
			xQtO55EoAu.WindowStartupLocation = (WindowStartupLocation)0;
			Point position = ((MouseEventArgs)P_1).MouseDevice.GetPosition((IInputElement)(object)Application.Current.MainWindow);
			Point val = ((Visual)Application.Current.MainWindow).PointToScreen(position);
			xQtO55EoAu.Left = ((Point)(ref val)).X;
			xQtO55EoAu.Top = ((Point)(ref val)).Y;
			StackPanel val2 = new StackPanel();
			Button val3 = new Button();
			((ContentControl)val3).Content = "更新叉车本体属性";
			((FrameworkElement)val3).Width = 150.0;
			((FrameworkElement)val3).Height = 40.0;
			((UIElement)val3).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(base.PolygonUpdate);
			((UIElement)val3).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(l7aOHoYhar);
			((Panel)val2).Children.Add((UIElement)(object)val3);
			Button val4 = new Button();
			((ContentControl)val4).Content = "编辑安全激光区域";
			((FrameworkElement)val4).Width = 150.0;
			((FrameworkElement)val4).Height = 40.0;
			((UIElement)val4).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(xV8OJSZGjo);
			((UIElement)val4).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(l7aOHoYhar);
			((Panel)val2).Children.Add((UIElement)(object)val4);
			Button val5 = new Button();
			((ContentControl)val5).Content = "切換圖形/抽像視圖";
			((FrameworkElement)val5).Width = 150.0;
			((FrameworkElement)val5).Height = 40.0;
			((UIElement)val5).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(vi6O4iG04v);
			((UIElement)val5).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(l7aOHoYhar);
			((Panel)val2).Children.Add((UIElement)(object)val5);
			((ContentControl)xQtO55EoAu).Content = val2;
			xQtO55EoAu.ShowDialog();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void vi6O4iG04v(object P_0, MouseButtonEventArgs P_1)
	{
		IsImageDisplayMode = !IsImageDisplayMode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void xV8OJSZGjo(object P_0, MouseButtonEventArgs P_1)
	{
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		AddAGVModelLaserRegion addAGVModelLaserRegion = new AddAGVModelLaserRegion(this);
		((Window)addAGVModelLaserRegion).WindowStartupLocation = (WindowStartupLocation)1;
		if (((Window)addAGVModelLaserRegion).ShowDialog() != true)
		{
			return;
		}
		try
		{
			string text = addAGVModelLaserRegion.txtAGVmodelLaserRegionName.Text;
			int id = Convert.ToInt32(addAGVModelLaserRegion.txtAGVmodelLaserRegionId.Text);
			switch (((Selector)addAGVModelLaserRegion.drawmode).SelectedIndex)
			{
			case 0:
				if (((Selector)addAGVModelLaserRegion.currentlist).SelectedIndex == 0)
				{
					ObservableCollection<MapPoint> points = MapPoint.PointsParse(addAGVModelLaserRegion.txtAGVmodelLaserRegionPtArray.Text);
					AGVModelLaserRegion aGVModelLaserRegion2 = new AGVModelLaserRegion();
					aGVModelLaserRegion2.CreateModel(id, text, LaserRegionBoundaryThickness, points, ((ToggleButton)addAGVModelLaserRegion.UseInRunSpace).IsChecked == true, ((ToggleButton)addAGVModelLaserRegion.UseInCrash).IsChecked == true, null);
					LaserRegion.Add(aGVModelLaserRegion2);
				}
				else if (addAGVModelLaserRegion.IsDelete && ((Selector)addAGVModelLaserRegion.currentlist).SelectedIndex > 0)
				{
					AGVModelLaserRegion regionFromCurrentListString3 = addAGVModelLaserRegion.GetRegionFromCurrentListString();
					LaserRegion.Remove(regionFromCurrentListString3);
				}
				else if (!addAGVModelLaserRegion.IsDelete)
				{
					AGVModelLaserRegion regionFromCurrentListString4 = addAGVModelLaserRegion.GetRegionFromCurrentListString();
					regionFromCurrentListString4.ObjectId = Convert.ToUInt16(addAGVModelLaserRegion.txtAGVmodelLaserRegionId.Text);
					regionFromCurrentListString4.Name = addAGVModelLaserRegion.txtAGVmodelLaserRegionName.Text;
					regionFromCurrentListString4.Points = MapPoint.PointsParse(addAGVModelLaserRegion.txtAGVmodelLaserRegionPtArray.Text);
					regionFromCurrentListString4.IsRunSpace = ((ToggleButton)addAGVModelLaserRegion.UseInRunSpace).IsChecked == true;
					regionFromCurrentListString4.IsTouchDetect = ((ToggleButton)addAGVModelLaserRegion.UseInCrash).IsChecked == true;
				}
				break;
			case 1:
				if (((Selector)addAGVModelLaserRegion.currentlist).SelectedIndex == 0)
				{
					PolyonEdge.EdgesParse(addAGVModelLaserRegion.txtAGVmodelLaserRegionPtArray.Text);
					MapPoint.Parse(addAGVModelLaserRegion.txtstartpoint.Text);
					AGVModelLaserRegion aGVModelLaserRegion = new AGVModelLaserRegion();
					aGVModelLaserRegion.CreateModel2(id, text, LaserRegionBoundaryThickness, ((ToggleButton)addAGVModelLaserRegion.UseInRunSpace).IsChecked == true, ((ToggleButton)addAGVModelLaserRegion.UseInCrash).IsChecked == true, null);
					LaserRegion.Add(aGVModelLaserRegion);
				}
				else if (addAGVModelLaserRegion.IsDelete && ((Selector)addAGVModelLaserRegion.currentlist).SelectedIndex > 0)
				{
					AGVModelLaserRegion regionFromCurrentListString = addAGVModelLaserRegion.GetRegionFromCurrentListString();
					LaserRegion.Remove(regionFromCurrentListString);
				}
				else if (!addAGVModelLaserRegion.IsDelete)
				{
					AGVModelLaserRegion regionFromCurrentListString2 = addAGVModelLaserRegion.GetRegionFromCurrentListString();
					regionFromCurrentListString2.ObjectId = Convert.ToUInt16(addAGVModelLaserRegion.txtAGVmodelLaserRegionId.Text);
					regionFromCurrentListString2.Name = addAGVModelLaserRegion.txtAGVmodelLaserRegionName.Text;
					regionFromCurrentListString2.IsRunSpace = ((ToggleButton)addAGVModelLaserRegion.UseInRunSpace).IsChecked == true;
					regionFromCurrentListString2.IsTouchDetect = ((ToggleButton)addAGVModelLaserRegion.UseInCrash).IsChecked == true;
				}
				break;
			}
			ForcedRefresh();
		}
		catch (Exception ex)
		{
			MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IList<double> Dist_to_4side_Wall()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass68_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass68_0();
		CS_0024_003C_003E8__locals11.AngleThreshold = 0.05;
		List<double> list = new List<double>();
		IEnumerable<LineShape> enumerable = (base.Map as Map).Layers[LayerName.背景].MapObjects.OfType<LineShape>();
		Point p = default(Point);
		((Point)(ref p))._002Ector(base.Center.X + Position.X, base.Center.Y + Position.Y);
		List<Tuple<double, Point, int, double>> list2 = new List<Tuple<double, Point, int, double>>();
		Point prev = default(Point);
		foreach (LineShape item2 in enumerable)
		{
			Point curr = new Point(item2.Start.X, item2.Start.Y);
			((Point)(ref prev))._002Ector(item2.End.X, item2.End.Y);
			Tuple<double, Point> tuple = GeometryUtils.Dist_Pt_To_Line_With_Pt(curr, prev, p);
			if (tuple.Item1 >= 0.0)
			{
				Point item = tuple.Item2;
				double y = -1.0 * (((Point)(ref item)).Y - ((Point)(ref p)).Y);
				item = tuple.Item2;
				double num = Math.Atan2(y, ((Point)(ref item)).X - ((Point)(ref p)).X);
				if (GeometryUtils.AngleDiff(num, 0.0) < CS_0024_003C_003E8__locals11.AngleThreshold || GeometryUtils.AngleDiff(num, Math.PI / 2.0) < CS_0024_003C_003E8__locals11.AngleThreshold || GeometryUtils.AngleDiff(num, Math.PI) < CS_0024_003C_003E8__locals11.AngleThreshold || GeometryUtils.AngleDiff(num, 4.71238898038469) < CS_0024_003C_003E8__locals11.AngleThreshold)
				{
					list2.Add(new Tuple<double, Point, int, double>(tuple.Item1, tuple.Item2, item2.ObjectId, num));
				}
			}
		}
		if (list2.Any())
		{
			IEnumerable<Tuple<double, Point, int, double>> source = list2.Where([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<double, Point, int, double> o) =>
			{
				return GeometryUtils.AngleDiff(o.Item4, 0.0) < CS_0024_003C_003E8__locals11.AngleThreshold;
			});
			IEnumerable<Tuple<double, Point, int, double>> source2 = list2.Where([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<double, Point, int, double> o) =>
			{
				return GeometryUtils.AngleDiff(o.Item4, Math.PI / 2.0) < CS_0024_003C_003E8__locals11.AngleThreshold;
			});
			IEnumerable<Tuple<double, Point, int, double>> source3 = list2.Where([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<double, Point, int, double> o) =>
			{
				return GeometryUtils.AngleDiff(o.Item4, Math.PI) < CS_0024_003C_003E8__locals11.AngleThreshold;
			});
			IEnumerable<Tuple<double, Point, int, double>> source4 = list2.Where([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<double, Point, int, double> o) =>
			{
				return GeometryUtils.AngleDiff(o.Item4, 4.71238898038469) < CS_0024_003C_003E8__locals11.AngleThreshold;
			});
			if (source.Any())
			{
				list.Add(source.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<double, Point, int, double> o) =>
				{
					return o.Item1;
				}).First().Item1);
			}
			else
			{
				list.Add(-9999.0);
			}
			if (source2.Any())
			{
				list.Add(source2.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<double, Point, int, double> o) =>
				{
					return o.Item1;
				}).First().Item1);
			}
			else
			{
				list.Add(-9999.0);
			}
			if (source3.Any())
			{
				list.Add(source3.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<double, Point, int, double> o) =>
				{
					return o.Item1;
				}).First().Item1);
			}
			else
			{
				list.Add(-9999.0);
			}
			if (source4.Any())
			{
				list.Add(source4.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<double, Point, int, double> o) =>
				{
					return o.Item1;
				}).First().Item1);
			}
			else
			{
				list.Add(-9999.0);
			}
			if (GeometryUtils.AngleDiff(Angle, 0.0) < CS_0024_003C_003E8__locals11.AngleThreshold || GeometryUtils.AngleDiff(Angle, Math.PI) < CS_0024_003C_003E8__locals11.AngleThreshold)
			{
				list[0] -= base.Width * 0.5;
				list[2] -= base.Width * 0.5;
				list[1] -= base.Height * 0.5;
				list[3] -= base.Height * 0.5;
			}
			else
			{
				list[0] -= base.Height * 0.5;
				list[2] -= base.Height * 0.5;
				list[1] -= base.Width * 0.5;
				list[3] -= base.Width * 0.5;
			}
		}
		return list.AsReadOnly();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private BoundingBox v6MOudAM5r(Element3DCollection P_0)
	{
		BoundingBox boundingBox = (P_0[0] as MeshGeometryModel3D).Bounds;
		foreach (Element3D item in P_0.Skip(1))
		{
			if (item is MeshGeometryModel3D && ((FrameworkElement)item).Name != "SphereDisplay")
			{
				boundingBox = BoundingBox.Merge((item as MeshGeometryModel3D).Bounds, boundingBox);
			}
		}
		return boundingBox;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string HbGOWAwrJp()
	{
		if (ObjNames == null)
		{
			ObjNames = new List<string>(UwNO263FMc);
		}
		return ObjNames[(int)State];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D k5vO3ALf0u(Color P_0, Color P_1, int P_2, PhongMaterial P_3, double P_4, PhongMaterial P_5)
	{
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected O, but got Unknown
		//IL_0274: Expected O, but got Unknown
		//IL_0279: Expected O, but got Unknown
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0137: Expected O, but got Unknown
		if (base.MapLayer.Name == "RunSpace")
		{
			LineGeometryModel3D lineGeometryModel3D = new LineGeometryModel3D();
			LineBuilder lineBuilder = new LineBuilder();
			int num = base.Points.Count();
			for (int i = 0; i < num; i++)
			{
				lineBuilder.AddLine(new Vector3((float)base.Points[i].X, AGVMap.Map.pathbaseheightFor3D, 0f - (float)base.Points[i].Y), new Vector3((float)base.Points[(i + 1) % num].X, AGVMap.Map.pathbaseheightFor3D, 0f - (float)base.Points[(i + 1) % num].Y));
			}
			lineGeometryModel3D.Transform = ((Transform3D)new RotateTransform3D((Rotation3D)new AxisAngleRotation3D(new Vector3D(0.0, 1.0, 0.0), Angle.Rad2Angle()))).AppendTransform((Transform3D)new TranslateTransform3D(Position.X, 0.0, 0.0 - Position.Y));
			lineGeometryModel3D.Geometry = lineBuilder.ToLineGeometry3D(unshareVertices: true);
			lineGeometryModel3D.Color = P_0;
			lineGeometryModel3D.Thickness = 2.0;
			return lineGeometryModel3D;
		}
		GroupModel3D groupModel3D = new GroupModel3D();
		groupModel3D.Children = new Element3DCollection(ObjCache.GetObjByName(HbGOWAwrJp()));
		BoundingBox boundingBox = v6MOudAM5r(groupModel3D.Children);
		Vector3D val = default(Vector3D);
		((Vector3D)(ref val)).X = base.Width / (double)(boundingBox.Maximum.X - boundingBox.Minimum.X);
		((Vector3D)(ref val)).Y = 1.0;
		((Vector3D)(ref val)).Z = base.Height / (double)(boundingBox.Maximum.Z - boundingBox.Minimum.Z);
		Vector3D val2 = val;
		groupModel3D.Transform = ((Transform3D)new ScaleTransform3D(val2)).AppendTransform(((Transform3D)new RotateTransform3D((Rotation3D)new AxisAngleRotation3D(new Vector3D(0.0, 1.0, 0.0), 180.0 + Angle.Rad2Angle()))).AppendTransform((Transform3D)new TranslateTransform3D(Position.X, 0.0, 0.0 - Position.Y)));
		_ = (groupModel3D.Children[0] as MeshGeometryModel3D).Bounds;
		float num2 = boundingBox.Maximum.Y - boundingBox.Minimum.Y;
		float num3 = -1.7f;
		MeshGeometryModel3D meshGeometryModel3D = new MeshGeometryModel3D();
		MeshBuilder meshBuilder = new MeshBuilder();
		meshBuilder.AddSphere(new Vector3(num3, num2 + 0.4f, 0f), P_4);
		meshGeometryModel3D.Geometry = meshBuilder.ToMeshGeometry3D();
		meshGeometryModel3D.Material = P_3;
		((FrameworkElement)meshGeometryModel3D).Name = "SphereDisplay";
		groupModel3D.Children.Add(meshGeometryModel3D);
		BillboardTextModel3D billboardTextModel3D = new BillboardTextModel3D();
		BillboardSingleText3D geometry = new BillboardSingleText3D(0.5f, 0.5f)
		{
			TextInfo = new TextInfo("ID:" + base.ObjectId, new Vector3(num3 + 0.8f, num2 + 0.4f, 0f)),
			FontSize = P_2,
			FontColor = P_1,
			Padding = new Thickness(2.0)
		};
		billboardTextModel3D.Geometry = geometry;
		billboardTextModel3D.FixedSize = false;
		groupModel3D.Children.Add(billboardTextModel3D);
		if (State == AGVModelState.Carrying)
		{
			MeshGeometryModel3D meshGeometryModel3D2 = new MeshGeometryModel3D();
			MeshBuilder meshBuilder2 = new MeshBuilder();
			meshBuilder2.AddBox(new Vector3(-0.5f, 0.5f, 0f), 1.0, 1.0, 0.8, BoxFaces.All);
			meshGeometryModel3D2.Geometry = meshBuilder2.ToMeshGeometry3D();
			meshGeometryModel3D2.Material = P_5;
			groupModel3D.Children.Add(meshGeometryModel3D2);
		}
		return groupModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return k5vO3ALf0u(RunSpaceColor, TextColor3D, FontSize3D, SphereColor3D, SphereSize, BoxColor3D);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return k5vO3ALf0u(RunSpaceColor, TextColor3D, FontSize3D, SphereColor3D, SphereSize, BoxColor3D);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		return new AGVModel
		{
			y4aOo65vdD = new List<AGVModelLaserRegion>(y4aOo65vdD),
			uEGOynCMBw = IsImageDisplayMode,
			mqWOdyO7RL = new List<string>(mqWOdyO7RL),
			DJdOB9criL = new List<string>(DJdOB9criL),
			A5QOlqZoWV = A5QOlqZoWV
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static AGVModel CreateDefaultAGVModel(int id, MapLayer layer)
	{
		AGVModel aGVModel = new AGVModel();
		aGVModel.SetMapObjetQuite(id, layer);
		ObservableCollection<MapPoint> polygonQuiet = new ObservableCollection<MapPoint>
		{
			new MapPoint(-0.365, 0.2825),
			new MapPoint(0.94, 0.2825),
			new MapPoint(0.94, 0.4625),
			new MapPoint(2.006, 0.4625),
			new MapPoint(2.006, -0.4625),
			new MapPoint(0.94, -0.4625),
			new MapPoint(0.94, -0.2825),
			new MapPoint(-0.365, -0.2825),
			new MapPoint(-0.365, -0.1175),
			new MapPoint(0.94, -0.1175),
			new MapPoint(0.94, 0.1175),
			new MapPoint(-0.365, 0.1175)
		};
		aGVModel.SetPolygonQuiet(polygonQuiet);
		aGVModel._position = new MapPoint(0.0, 0.0);
		aGVModel._angle = 0.0;
		aGVModel.SetRefreshNeeded();
		return aGVModel;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void LoadCompleted()
	{
		base.LoadCompleted();
		if (ImageNames.Count == 0)
		{
			ImageNames.AddRange(tTmOVDD0TY);
		}
		if (ObjNames.Count == 0)
		{
			ObjNames.AddRange(UwNO263FMc);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static AGVModel()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		tTmOVDD0TY = new List<string> { "standby.png", "standby.png", "standby.png", "standby.png", "standby.png" };
		UwNO263FMc = new List<string> { "agv.obj", "agv.obj", "agv.obj", "agv.obj", "agv.obj" };
		LaserRegionBoundaryThickness = 8;
		BaseBrush = Brushes.Black;
		AGVBoundaryThickness = 15;
		ButtonSize = 50;
		SelectedBrush = Brushes.Red;
		LaserRegionColor = Color.Red;
		RunSpaceColor = Color.LightBlue;
		TextColor3D = Color.Black;
		FontSize3D = 30;
		SphereColor3D = PhongMaterials.Red;
		SphereSize = 0.3;
		BoxColor3D = PhongMaterials.Bronze;
	}
}
