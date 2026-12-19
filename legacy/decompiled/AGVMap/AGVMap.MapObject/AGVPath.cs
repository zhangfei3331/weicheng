using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Serialization;
using AGV;
using AGV.Geometry;
using AGV.Paths;
using AGVMap.HelperFunctions;
using AGVSMap;
using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class AGVPath : MapObjectBase, I3DObject, IDrawObject
{
	private struct AGVPath_nested : IComparable<AGVPath_nested>
	{
		[CompilerGenerated]
		private AGVPath MMRSZ5QDEr;

		[CompilerGenerated]
		private double MH7SfPcBau;

		public AGVPath Path
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return MMRSZ5QDEr;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				MMRSZ5QDEr = mMRSZ5QDEr;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public double NkNSGQVy2w()
		{
			return MH7SfPcBau;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public void uBiSKyqduV(double P_0)
		{
			MH7SfPcBau = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int CompareTo(AGVPath_nested P_0)
		{
			return NkNSGQVy2w().CompareTo(P_0.NkNSGQVy2w());
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass69_0
	{
		public AGVPath _item;

		public AGVPath _003C_003E4__this;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass69_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CAGVPathUpdateMenu_003Eb__1(object sender2, MouseButtonEventArgs e2)
		{
			_003C_003E4__this.CdBOef4jUE(sender2, e2, _item);
		}
	}

	public static int ButtonBaseSize;

	protected static readonly int SpecialLargeButtonSize;

	protected static readonly double SelectionHelperMargin;

	protected static readonly double CheckSamePathCoordAccThrd;

	protected static readonly int StartEndNodeFontSize;

	protected static readonly PhongMaterial BaseBrush3DForNode;

	protected static readonly PhongMaterial StartPointBrush3D;

	protected static readonly PhongMaterial EndPointBrush3D;

	protected static readonly Color4 StartPointText3D;

	protected static readonly Color4 EndPointText3D;

	protected static readonly SolidColorBrush BaseBrushForward;

	protected static readonly SolidColorBrush BaseBrushBackward;

	protected static readonly SolidColorBrush BackParkBrushBackward;

	protected static readonly SolidColorBrush StartPointBrush;

	protected static readonly SolidColorBrush EndPointBrush;

	protected static readonly SolidColorBrush SelectedBrushForward;

	protected static readonly SolidColorBrush SelectedBrushBackward;

	protected static readonly Color BaseBrushForward3D;

	protected static readonly Color BaseBrushBackward3D;

	protected static readonly Color SelectedBrushForward3D;

	protected static readonly Color SelectedBrushBackward3D;

	protected static readonly SolidColorBrush ButtonBaseColor;

	protected static readonly SolidColorBrush ButtonSelectedColor;

	protected static readonly SolidColorBrush HighlightedForwardBrush;

	protected static readonly SolidColorBrush HighlightedBackwardBrush;

	protected static readonly int ArrowStrokeLength;

	protected static readonly int PathThickness;

	protected static readonly int FontSize3D;

	private Window D0xjl5uQBd;

	[CompilerGenerated]
	private bool DwxjyqCKT4;

	[CompilerGenerated]
	private Element3D yaijF2lQ3E;

	private ObservableCollection<AGVPathItem> xdtjNkUIQe;

	private bool FISjxcw57C;

	private string MH3jM0RRjm;

	private string mmTjG2tpPa;

	private List<MapPosture> mfAjKIbcOs;

	public bool Highlighted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DwxjyqCKT4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DwxjyqCKT4 = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Element3D UIelement3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return yaijF2lQ3E;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			yaijF2lQ3E = value;
		}
	}

	[XmlElement]
	public ObservableCollection<AGVPathItem> PathItems
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return xdtjNkUIQe;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (xdtjNkUIQe != value)
			{
				StHOrNLyxT(value);
				OnPropertyChanged("PathItem", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public bool Forward
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return FISjxcw57C;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (FISjxcw57C != value)
			{
				FISjxcw57C = value;
				OnPropertyChanged("IsForward", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public string BackParkIds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return MH3jM0RRjm;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (MH3jM0RRjm != value)
			{
				MH3jM0RRjm = value;
				OnPropertyChanged("BackParkIds", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return mmTjG2tpPa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (mmTjG2tpPa != value)
			{
				mmTjG2tpPa = value;
				OnPropertyChanged("Information", refreshNeeded: false);
			}
		}
	}

	public double StartDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			IList<ISegment> source = QEWjHeJKu4();
			if (source.Any())
			{
				return source.First().StartDirection.Value;
			}
			return double.NaN;
		}
	}

	public double EndDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			IList<ISegment> source = QEWjHeJKu4();
			if (source.Any())
			{
				return source.Last().EndDirection.Value;
			}
			return double.NaN;
		}
	}

	public override string Description
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Forward ? "F" : "B");
			foreach (AGVPathItem pathItem in PathItems)
			{
				stringBuilder.Append(";");
				stringBuilder.Append(pathItem.ToString());
			}
			return stringBuilder.ToString();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVPath()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVPath(int id)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		mfAjKIbcOs = new List<MapPosture>();
		base._002Ector(id, ObjectType.路径);
		StHOrNLyxT(new ObservableCollection<AGVPathItem>());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void StHOrNLyxT(ObservableCollection<AGVPathItem> P_0)
	{
		if (xdtjNkUIQe != null)
		{
			xdtjNkUIQe.CollectionChanged -= fQBOvsG6Y4;
		}
		xdtjNkUIQe = P_0;
		xdtjNkUIQe.CollectionChanged += fQBOvsG6Y4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void fQBOvsG6Y4(object P_0, NotifyCollectionChangedEventArgs P_1)
	{
		OnPropertyChanged("PathItems", refreshNeeded: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool IsLine()
	{
		bool result = true;
		foreach (AGVPathItem pathItem in PathItems)
		{
			if (pathItem.R != 0.0)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel(int id, bool forward, IEnumerable<AGVPathItem> pathItem, MapLayer mapLayer)
	{
		SetMapObjetQuite(id, mapLayer);
		FISjxcw57C = forward;
		xdtjNkUIQe = new ObservableCollection<AGVPathItem>(pathItem);
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel2(int id, bool forward, MapPosture startpoint, MapPosture endpoint, ObservableCollection<MapPosture> passingPoint, MapLayer mapLayer)
	{
		CorrectPallet correctPallet = new CorrectPallet();
		Posture posture = default(Posture);
		Posture pointB = default(Posture);
		ArcSegment curveA;
		ArcSegment curveB;
		ObservableCollection<AGVPathItem> pathItem;
		if (passingPoint == null)
		{
			posture = new Posture(startpoint.X, startpoint.Y, startpoint.Theta);
			pointB = new Posture(endpoint.X, endpoint.Y, endpoint.Theta);
			correctPallet.CreateSCurve(posture, pointB, out curveA, out curveB);
			ObservableCollection<ArcSegment> observableCollection = new ObservableCollection<ArcSegment>();
			observableCollection.Add(curveA);
			observableCollection.Add(curveB);
			pathItem = AGVPathItem.PathItemsParse2(new AGV.Paths.Path(forward: true, observableCollection).ToString());
		}
		else
		{
			ObservableCollection<MapPosture> observableCollection2 = new ObservableCollection<MapPosture>();
			ObservableCollection<ArcSegment> observableCollection3 = new ObservableCollection<ArcSegment>();
			observableCollection2 = passingPoint;
			posture = new Posture(startpoint.X, startpoint.Y, startpoint.Theta);
			pointB = new Posture(observableCollection2[0].X, observableCollection2[0].Y, observableCollection2[0].Theta);
			correctPallet.CreateSCurve(posture, pointB, out curveA, out curveB);
			observableCollection3.Add(curveA);
			observableCollection3.Add(curveB);
			for (int i = 0; i < observableCollection2.Count - 1; i++)
			{
				posture = new Posture(observableCollection2[i].X, observableCollection2[i].Y, observableCollection2[i].Theta);
				pointB = new Posture(observableCollection2[i + 1].X, observableCollection2[i + 1].Y, observableCollection2[i + 1].Theta);
				correctPallet.CreateSCurve(posture, pointB, out curveA, out curveB);
				observableCollection3.Add(curveA);
				observableCollection3.Add(curveB);
			}
			posture = new Posture(observableCollection2[observableCollection2.Count - 1].X, observableCollection2[observableCollection2.Count - 1].Y, observableCollection2[observableCollection2.Count - 1].Theta);
			correctPallet.CreateSCurve(pointB: new Posture(endpoint.X, endpoint.Y, endpoint.Theta), pointA: posture, curveA: out curveA, curveB: out curveB);
			observableCollection3.Add(curveA);
			observableCollection3.Add(curveB);
			pathItem = AGVPathItem.PathItemsParse2(new AGV.Paths.Path(forward: true, observableCollection3).ToString());
		}
		CreateModel(id, forward, pathItem, mapLayer);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement nqwOcqf5Ju(Point P_0, double P_1, SolidColorBrush P_2, int P_3)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		double num = P_1 + Math.PI;
		Canvas val = new Canvas();
		Line val2 = new Line();
		val2.X1 = ((Point)(ref P_0)).X;
		val2.Y1 = ((Point)(ref P_0)).Y;
		val2.X2 = ((Point)(ref P_0)).X + (double)ArrowStrokeLength * Math.Cos(num + 0.6283185400806344);
		val2.Y2 = ((Point)(ref P_0)).Y - (double)ArrowStrokeLength * Math.Sin(num + 0.6283185400806344);
		((Shape)val2).Stroke = (Brush)(object)P_2;
		((Shape)val2).StrokeThickness = P_3;
		((Panel)val).Children.Add((UIElement)(object)val2);
		Line val3 = new Line();
		val3.X1 = ((Point)(ref P_0)).X;
		val3.Y1 = ((Point)(ref P_0)).Y;
		val3.X2 = ((Point)(ref P_0)).X + (double)ArrowStrokeLength * Math.Cos(num - 0.6283185400806344);
		val3.Y2 = ((Point)(ref P_0)).Y - (double)ArrowStrokeLength * Math.Sin(num - 0.6283185400806344);
		((Shape)val3).Stroke = (Brush)(object)P_2;
		((Shape)val3).StrokeThickness = P_3;
		((Panel)val).Children.Add((UIElement)(object)val3);
		return (FrameworkElement)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string CreateToolTip()
	{
		string text = base.ObjectType.ToString() + " 编号:" + base.ObjectId + " " + (FISjxcw57C ? "前进" : "后退");
		text += "\n节点:";
		foreach (AGVPathItem pathItem in PathItems)
		{
			text = text + "[" + pathItem.X.ToString("F3") + ", " + pathItem.Y.ToString("F3") + "] ";
		}
		IEnumerable<AGVPath> enumerable = base.MapLayer.MapObjects.OfType<AGVPath>().Where([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath P_0) =>
		{
			return CheckIfSamePhysicalAGVPath(this, P_0) && P_0.ObjectId != base.ObjectId;
		});
		if (enumerable.Any())
		{
			text += "\n\n其他物理相同线段:\n";
			foreach (AGVPath item in enumerable)
			{
				text = text + "编号:" + item.ObjectId + " " + (item.FISjxcw57C ? "前进" : "后退") + "\n";
			}
		}
		return text;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement D1pOqpOZjQ(IMap P_0, SolidColorBrush P_1, SolidColorBrush P_2, SolidColorBrush P_3, int P_4, bool P_5)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Expected O, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected O, but got Unknown
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Expected O, but got Unknown
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		Path val = WindowPathHelper.x4eHw1hcpb(Forward, PathItems, P_0);
		LazyLoadToolTip((FrameworkElement)(object)val);
		((Shape)val).StrokeThickness = P_4;
		if (!Forward && !string.IsNullOrWhiteSpace(BackParkIds))
		{
			((Shape)val).Stroke = (Brush)(object)P_3;
		}
		else
		{
			((Shape)val).Stroke = (Brush)(object)(FISjxcw57C ? P_1 : P_2);
		}
		((Shape)val).StrokeEndLineCap = (PenLineCap)3;
		Canvas val2 = new Canvas();
		int num = 0;
		foreach (AGVPathItem pathItem in PathItems)
		{
			Button val3 = new Button();
			MapPoint map = new MapPoint(pathItem.X, pathItem.Y);
			Point val4 = P_0.Map2Windows(map);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.ObjectType);
			stringBuilder.Append(" 编号：");
			stringBuilder.Append(base.ObjectId);
			stringBuilder.Append("@坐标 X:");
			stringBuilder.Append(map.X.ToString("F3"));
			stringBuilder.Append(", Y:");
			stringBuilder.Append(map.Y.ToString("F3"));
			((FrameworkElement)val3).ToolTip = stringBuilder.ToString();
			if ((base.Map as Map).StartPathID == base.ObjectId && (base.Map as Map).StartPathItemID == num)
			{
				double width = (((FrameworkElement)val3).Height = SpecialLargeButtonSize);
				((FrameworkElement)val3).Width = width;
				((Control)val3).Background = (Brush)(object)StartPointBrush;
				Label val5 = new Label();
				((ContentControl)val5).Content = "Start";
				((Control)val5).FontSize = StartEndNodeFontSize;
				((FrameworkElement)val5).Height = 320.0;
				((FrameworkElement)val5).Width = 100 * (((ContentControl)val5).Content as string).Length;
				((Control)val5).Foreground = (Brush)(object)StartPointBrush;
				((Control)val5).HorizontalContentAlignment = (HorizontalAlignment)1;
				Canvas.SetTop((UIElement)(object)val5, ((Point)(ref val4)).Y - ((FrameworkElement)val5).Height / 2.0 - 100.0);
				Canvas.SetLeft((UIElement)(object)val5, ((Point)(ref val4)).X - ((FrameworkElement)val5).Width / 2.0);
				((Panel)val2).Children.Add((UIElement)(object)val5);
			}
			else if ((base.Map as Map).EndPathID == base.ObjectId && (base.Map as Map).EndPathItemID == num)
			{
				double width = (((FrameworkElement)val3).Height = SpecialLargeButtonSize);
				((FrameworkElement)val3).Width = width;
				((Control)val3).Background = (Brush)(object)EndPointBrush;
				Label val6 = new Label();
				((ContentControl)val6).Content = "End";
				((Control)val6).FontSize = StartEndNodeFontSize;
				((FrameworkElement)val6).Height = 320.0;
				((FrameworkElement)val6).Width = 100 * (((ContentControl)val6).Content as string).Length;
				((Control)val6).Foreground = (Brush)(object)EndPointBrush;
				((Control)val6).HorizontalContentAlignment = (HorizontalAlignment)1;
				Canvas.SetTop((UIElement)(object)val6, ((Point)(ref val4)).Y - ((FrameworkElement)val6).Height / 2.0 - 100.0);
				Canvas.SetLeft((UIElement)(object)val6, ((Point)(ref val4)).X - ((FrameworkElement)val6).Width / 2.0);
				((Panel)val2).Children.Add((UIElement)(object)val6);
			}
			else
			{
				double width = (((FrameworkElement)val3).Height = (P_5 ? SpecialLargeButtonSize : ButtonBaseSize));
				((FrameworkElement)val3).Width = width;
				((Control)val3).Background = (Brush)(object)(P_5 ? ButtonSelectedColor : ButtonBaseColor);
			}
			((FrameworkElement)val3).Tag = num;
			Canvas.SetLeft((UIElement)(object)val3, ((Point)(ref val4)).X - ((FrameworkElement)val3).Width / 2.0);
			Canvas.SetTop((UIElement)(object)val3, ((Point)(ref val4)).Y - ((FrameworkElement)val3).Height / 2.0);
			((Panel)val2).Children.Add((UIElement)(object)val3);
			IList<ISegment> list = QEWjHeJKu4();
			if (num != 0 && P_5 && list[num - 1].EndDirection.Value == list[num - 1].EndDirection.Value)
			{
				((Panel)val2).Children.Add((UIElement)(object)nqwOcqf5Ju(val4, list[num - 1].EndDirection.Value, FISjxcw57C ? P_1 : P_2, P_4));
			}
			if ((base.Map as Map).IsEditorMode)
			{
				((UIElement)val3).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(APNjjQJQTg);
			}
			num++;
		}
		if (P_5)
		{
			((UIElement)val).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(H5QOsEltHG);
		}
		((Panel)val2).Children.Add((UIElement)(object)val);
		return (FrameworkElement)(object)val2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void l6aOIgq9Pj(object P_0, MouseButtonEventArgs P_1)
	{
		D0xjl5uQBd.Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CdBOef4jUE(object P_0, MouseButtonEventArgs P_1, AGVPath P_2)
	{
		base.IsSelected = false;
		P_2.IsSelected = true;
		D0xjl5uQBd.Close();
		((RoutedEventArgs)P_1).Handled = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void H5QOsEltHG(object P_0, MouseButtonEventArgs P_1)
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
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Expected O, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected O, but got Unknown
		if (P_1.ClickCount != 2)
		{
			return;
		}
		D0xjl5uQBd = new Window();
		D0xjl5uQBd.SizeToContent = (SizeToContent)3;
		D0xjl5uQBd.ResizeMode = (ResizeMode)0;
		D0xjl5uQBd.WindowStartupLocation = (WindowStartupLocation)0;
		Point position = ((MouseEventArgs)P_1).MouseDevice.GetPosition((IInputElement)(object)Application.Current.MainWindow);
		Point val = ((Visual)Application.Current.MainWindow).PointToScreen(position);
		D0xjl5uQBd.Left = ((Point)(ref val)).X;
		D0xjl5uQBd.Top = ((Point)(ref val)).Y;
		StackPanel val2 = new StackPanel();
		IEnumerable<AGVPath> enumerable = base.MapLayer.MapObjects.OfType<AGVPath>().Where([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath aGVPath) =>
		{
			return CheckIfSamePhysicalAGVPath(this, aGVPath) && aGVPath.ObjectId != base.ObjectId;
		});
		if (enumerable.Any())
		{
			using IEnumerator<AGVPath> enumerator = enumerable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				_003C_003Ec__DisplayClass69_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass69_0();
				CS_0024_003C_003E8__locals6._003C_003E4__this = this;
				CS_0024_003C_003E8__locals6._item = enumerator.Current;
				Button val3 = new Button();
				((ContentControl)val3).Content = "编号:" + CS_0024_003C_003E8__locals6._item.ObjectId + " " + (CS_0024_003C_003E8__locals6._item.FISjxcw57C ? "前进" : "后退") + "\n";
				((FrameworkElement)val3).Width = 150.0;
				((FrameworkElement)val3).Height = 40.0;
				((UIElement)val3).PreviewMouseLeftButtonDown += (MouseButtonEventHandler)([MethodImpl(MethodImplOptions.NoInlining)] (object sender2, MouseButtonEventArgs e2) =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.CdBOef4jUE(sender2, e2, CS_0024_003C_003E8__locals6._item);
				});
				((Panel)val2).Children.Add((UIElement)(object)val3);
			}
		}
		if (PathItems.Count() == 2 && Math.Abs(PathItems[1].R) > 0.0 && Math.Abs(Math.Abs(PathItems[0].X - PathItems[1].X) - Math.Abs(PathItems[1].R)) < 0.001 && Math.Abs(Math.Abs(PathItems[0].Y - PathItems[1].Y) - Math.Abs(PathItems[1].R)) < 0.001)
		{
			Button val4 = new Button();
			((ContentControl)val4).Content = "路径圆弧半径修改";
			((FrameworkElement)val4).Width = 150.0;
			((FrameworkElement)val4).Height = 40.0;
			((UIElement)val4).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(zIpjmRnZFi);
			((UIElement)val4).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(l6aOIgq9Pj);
			((Panel)val2).Children.Add((UIElement)(object)val4);
		}
		((ContentControl)D0xjl5uQBd).Content = val2;
		D0xjl5uQBd.ShowDialog();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool CheckIfSamePhysicalAGVPath(AGVPath path1, AGVPath path2, bool IsConsiderStartEndDifferently = false)
	{
		if (path1.PathItems.Count() != path2.PathItems.Count())
		{
			return false;
		}
		bool flag = true;
		for (int i = 0; i < path1.PathItems.Count() - 1; i++)
		{
			AGVPath aGVPath = new AGVPath();
			aGVPath.PathItems.Add(path1.PathItems[i]);
			aGVPath.PathItems.Add(path1.PathItems[i + 1]);
			AGVPath aGVPath2 = new AGVPath();
			aGVPath2.PathItems.Add(path2.PathItems[i]);
			aGVPath2.PathItems.Add(path2.PathItems[i + 1]);
			if (aGVPath.PathItems[1].R == 0.0 || aGVPath2.PathItems[1].R == 0.0)
			{
				flag &= qnJODlC71f(aGVPath, aGVPath2, IsConsiderStartEndDifferently);
			}
			else if (Math.Abs(aGVPath.PathItems[1].R) > 0.0 && Math.Abs(aGVPath2.PathItems[1].R) > 0.0)
			{
				flag &= BbROz7Cdb8(aGVPath, aGVPath2, IsConsiderStartEndDifferently);
			}
		}
		return flag;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool qnJODlC71f(AGVPath P_0, AGVPath P_1, bool P_2 = false)
	{
		if (P_0.PathItems.Count() != 2 || P_1.PathItems.Count() != 2)
		{
			return false;
		}
		if (Math.Abs(P_0.PathItems[1].R) > 0.0 || Math.Abs(P_1.PathItems[1].R) > 0.0)
		{
			return false;
		}
		if (Math.Abs(P_0.PathItems[0].X - P_1.PathItems[0].X) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[0].Y - P_1.PathItems[0].Y) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[1].X - P_1.PathItems[1].X) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[1].Y - P_1.PathItems[1].Y) < CheckSamePathCoordAccThrd)
		{
			return true;
		}
		if (!P_2 && Math.Abs(P_0.PathItems[0].X - P_1.PathItems[1].X) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[0].Y - P_1.PathItems[1].Y) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[1].X - P_1.PathItems[0].X) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[1].Y - P_1.PathItems[0].Y) < CheckSamePathCoordAccThrd)
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool BbROz7Cdb8(AGVPath P_0, AGVPath P_1, bool P_2 = false)
	{
		if (P_0.PathItems.Count() != 2 || P_1.PathItems.Count() != 2)
		{
			return false;
		}
		if (P_0.PathItems[1].R == 0.0 || P_1.PathItems[1].R == 0.0)
		{
			return false;
		}
		if (Math.Abs(P_0.PathItems[0].X - P_1.PathItems[0].X) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[0].Y - P_1.PathItems[0].Y) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[1].X - P_1.PathItems[1].X) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[1].Y - P_1.PathItems[1].Y) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[1].R - P_1.PathItems[1].R) < CheckSamePathCoordAccThrd)
		{
			return true;
		}
		if (!P_2 && Math.Abs(P_0.PathItems[0].X - P_1.PathItems[1].X) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[0].Y - P_1.PathItems[1].Y) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[1].X - P_1.PathItems[0].X) < CheckSamePathCoordAccThrd && Math.Abs(P_0.PathItems[1].Y - P_1.PathItems[0].Y) < CheckSamePathCoordAccThrd && Math.Abs(Math.Abs(P_0.PathItems[1].R) - Math.Abs(P_1.PathItems[1].R)) < CheckSamePathCoordAccThrd && P_0.PathItems[1].R * P_1.PathItems[1].R < 0.0)
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Point sRbj6eaRoO(AGVPath P_0)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		Point a = new Point(P_0.PathItems[0].X, P_0.PathItems[0].Y);
		Point c = default(Point);
		((Point)(ref c))._002Ector(P_0.PathItems[1].X, P_0.PathItems[1].Y);
		Point val = default(Point);
		((Point)(ref val))._002Ector(P_0.PathItems[0].X, P_0.PathItems[1].Y);
		Point result = default(Point);
		((Point)(ref result))._002Ector(P_0.PathItems[1].X, P_0.PathItems[0].Y);
		if (GeometryUtils.OrientationOfTri(a, val, c) == Math.Sign(P_0.PathItems[1].R))
		{
			return result;
		}
		return val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void fmvjbwMju1(AGVPath P_0, double P_1, Point P_2)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (P_0.PathItems.Count() != 2 || P_0.PathItems[1].R == 0.0 || P_0.PathItems[1].R == P_1)
		{
			return;
		}
		Point end = default(Point);
		((Point)(ref end))._002Ector(P_0.PathItems[0].X, P_0.PathItems[0].Y);
		Point val = GeometryUtils.PointOnTheWayOfLine(P_2, end, Math.Abs(P_1));
		Point end2 = default(Point);
		((Point)(ref end2))._002Ector(P_0.PathItems[1].X, P_0.PathItems[1].Y);
		Point val2 = GeometryUtils.PointOnTheWayOfLine(P_2, end2, Math.Abs(P_1));
		int num = (P_0.Map as Map).Layers[LayerName.路径].MapObjects.OfType<AGVPath>().OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath o) =>
		{
			return o.ObjectId;
		}).Last()
			.ObjectId + 1;
		for (int num2 = 0; num2 < 2; num2++)
		{
			AGVPath aGVPath = new AGVPath();
			ObservableCollection<AGVPathItem> observableCollection = new ObservableCollection<AGVPathItem>();
			observableCollection.Add(new AGVPathItem(((Point)(ref end)).X, ((Point)(ref end)).Y, 0.0));
			observableCollection.Add(new AGVPathItem(((Point)(ref val)).X, ((Point)(ref val)).Y, 0.0));
			if (num2 == 1)
			{
				AGVPathItem value = observableCollection[0];
				observableCollection[0] = observableCollection[1];
				observableCollection[1] = value;
			}
			aGVPath.CreateModel(num + num2, P_0.FISjxcw57C, observableCollection, P_0.MapLayer);
			(P_0.Map as Map).Layers[LayerName.路径].MapObjects.Add(aGVPath);
		}
		P_0.PathItems[0] = new AGVPathItem(((Point)(ref val)).X, ((Point)(ref val)).Y, 0.0);
		P_0.PathItems[1] = new AGVPathItem(((Point)(ref val2)).X, ((Point)(ref val2)).Y, Math.Abs(P_1) * (double)Math.Sign(P_0.PathItems[1].R));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zIpjmRnZFi(object P_0, MouseButtonEventArgs P_1)
	{
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		PathArcUpdateWindow pathArcUpdateWindow = new PathArcUpdateWindow();
		((Window)pathArcUpdateWindow).WindowStartupLocation = (WindowStartupLocation)1;
		pathArcUpdateWindow.txtradius.Text = PathItems[1].R.ToString();
		if (((Window)pathArcUpdateWindow).ShowDialog() != true)
		{
			return;
		}
		try
		{
			double num = Convert.ToDouble(pathArcUpdateWindow.txtradius.Text);
			if (num * PathItems[1].R < 0.0)
			{
				throw new Exception();
			}
			Point val = sRbj6eaRoO(this);
			if (((ToggleButton)pathArcUpdateWindow.changeallarcrelated).IsChecked == true)
			{
				IEnumerable<AGVPath> source = base.MapLayer.MapObjects.OfType<AGVPath>().Where([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath o) =>
				{
					return o.PathItems.Count() == 2;
				});
				int num2 = source.Count();
				for (int num3 = 0; num3 < num2; num3++)
				{
					if (BbROz7Cdb8(source.ElementAt(num3), this) && source.ElementAt(num3) != this)
					{
						fmvjbwMju1(source.ElementAt(num3), num, val);
					}
				}
			}
			fmvjbwMju1(this, num, val);
		}
		catch (Exception ex)
		{
			MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return D1pOqpOZjQ(map, BaseBrushForward, BaseBrushBackward, BackParkBrushBackward, PathThickness, _0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		if (Highlighted)
		{
			return D1pOqpOZjQ(map, HighlightedForwardBrush, HighlightedBackwardBrush, HighlightedBackwardBrush, (int)((double)PathThickness * 2.5), _0020: true);
		}
		return D1pOqpOZjQ(map, SelectedBrushForward, SelectedBrushBackward, SelectedBrushBackward, (int)((double)PathThickness * 2.5), _0020: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void FanjOQOi2X(bool P_0, bool P_1, int P_2)
	{
		AGVPath aGVPath = null;
		if (P_0)
		{
			if ((base.Map as Map).StartPathID >= 0 && base.MapLayer.MapObjects.Where([MethodImpl(MethodImplOptions.NoInlining)] (MapObjectBase mapObjectBase) =>
			{
				return mapObjectBase.ObjectId == (base.Map as Map).StartPathID;
			}).Any())
			{
				aGVPath = base.MapLayer.MapObjects.Where([MethodImpl(MethodImplOptions.NoInlining)] (MapObjectBase mapObjectBase) =>
				{
					return mapObjectBase.ObjectId == (base.Map as Map).StartPathID;
				}).First() as AGVPath;
			}
			(base.Map as Map).StartPathID = base.ObjectId;
			(base.Map as Map).StartPathItemID = P_2;
		}
		if (P_1)
		{
			if ((base.Map as Map).EndPathID >= 0 && base.MapLayer.MapObjects.Where([MethodImpl(MethodImplOptions.NoInlining)] (MapObjectBase mapObjectBase) =>
			{
				return mapObjectBase.ObjectId == (base.Map as Map).EndPathID;
			}).Any())
			{
				aGVPath = base.MapLayer.MapObjects.Where([MethodImpl(MethodImplOptions.NoInlining)] (MapObjectBase mapObjectBase) =>
				{
					return mapObjectBase.ObjectId == (base.Map as Map).EndPathID;
				}).First() as AGVPath;
			}
			(base.Map as Map).EndPathID = base.ObjectId;
			(base.Map as Map).EndPathItemID = P_2;
		}
		if (P_0 || P_1)
		{
			ForcedRefresh();
		}
		aGVPath?.ForcedRefresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void APNjjQJQTg(object P_0, RoutedEventArgs P_1)
	{
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)((FrameworkElement)((P_0 is Button) ? P_0 : null)).Tag;
		PathPointUpdateWindow pathPointUpdateWindow = new PathPointUpdateWindow();
		pathPointUpdateWindow.txtPointId.Text = "路径节点@" + num;
		AGV.Geometry.Point point = new AGV.Geometry.Point(PathItems[num].X, PathItems[num].Y);
		pathPointUpdateWindow.txtPoint.Text = point.ToString("F3");
		if (((Window)pathPointUpdateWindow).ShowDialog() != true)
		{
			return;
		}
		try
		{
			AGV.Geometry.Point point2 = AGV.Geometry.Point.Parse(pathPointUpdateWindow.txtPoint.Text);
			double x = PathItems[num].X;
			double y = PathItems[num].Y;
			Point offset = default(Point);
			((Point)(ref offset))._002Ector(point2.X - x, point2.Y - y);
			List<AGVPath> list = new List<AGVPath>();
			List<int> list2 = new List<int>();
			MapPoint mapPoint = new MapPoint
			{
				X = x,
				Y = y
			};
			if (((ToggleButton)pathPointUpdateWindow.editallrelated).IsChecked == true)
			{
				foreach (AGVPath item in base.MapLayer.MapObjects.OfType<AGVPath>())
				{
					for (int i = 0; i < item.PathItems.Count(); i++)
					{
						if (item.PathItems[i].GetPosition() == mapPoint)
						{
							item.PathItemOffset(i, offset);
							list.Add(item);
							list2.Add(i);
						}
					}
				}
			}
			else
			{
				List<AGVPath> list3 = base.MapLayer.MapObjects.OfType<AGVPath>().Where([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath aGVPath) =>
				{
					return CheckIfSamePhysicalAGVPath(this, aGVPath) && aGVPath.ObjectId != base.ObjectId;
				}).ToList();
				PathItemOffset(num, offset);
				list.Add(this);
				list2.Add(num);
				if (list3.Any() && PathItems.Count() == 2)
				{
					foreach (AGVPath item2 in list3)
					{
						item2.ForcedRefresh();
					}
				}
			}
			(base.Map as Map).m_undoredoBuffer.AddCommand(new EditCommandAGVPathItemMove(offset, list, list2));
			FanjOQOi2X(pathPointUpdateWindow.IsStart, pathPointUpdateWindow.IsEnd, num);
		}
		catch (Exception ex)
		{
			MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void PathItemOffset(int index, Point offset)
	{
		PathItems[index] = new AGVPathItem(PathItems[index].X + ((Point)(ref offset)).X, PathItems[index].Y + ((Point)(ref offset)).Y, PathItems[index].R);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<MapPosture> CalculatePoints(ObservableCollection<AGVPathItem> pathItem, double distance = 0.1)
	{
		List<MapPosture> list = new List<MapPosture>();
		bool flag = true;
		for (int i = 1; i < pathItem.Count; i++)
		{
			double num = AGVPathItem.CalculateDistance(pathItem[i], pathItem[i - 1]);
			if (pathItem[i].R == 0.0)
			{
				int num2 = (int)(num / distance);
				double num3 = AGVPathItem.CalculateAngle(pathItem[i], pathItem[i - 1]);
				if (flag)
				{
					list.Add(new MapPosture(pathItem[0].X, pathItem[0].Y, num3));
					flag = false;
				}
				for (int j = 1; j < num2 + 1; j++)
				{
					double x = pathItem[i - 1].X + distance * (double)j * Math.Cos(num3);
					double y = pathItem[i - 1].Y + distance * (double)j * Math.Sin(num3);
					list.Add(new MapPosture(x, y, num3));
				}
				continue;
			}
			if (pathItem[i].R > 0.0)
			{
				double x2 = pathItem[i].X - pathItem[i - 1].X;
				double num4 = Math.Atan2(pathItem[i].Y - pathItem[i - 1].Y, x2);
				double num5 = Math.Acos(num / 2.0 / pathItem[i].R);
				double num6 = num4 + num5;
				double num7 = Math.PI - num5 * 2.0;
				int num8 = (int)(num7 * pathItem[i].R / distance);
				double num9 = num7 / (double)num8;
				double num10 = num4 + (Math.PI / 2.0 - num5) - num7;
				double x3 = pathItem[i - 1].X + pathItem[i].R * Math.Cos(num6);
				double y2 = pathItem[i - 1].Y + pathItem[i].R * Math.Sin(num6);
				new MapPoint(x3, y2);
				if (flag)
				{
					list.Add(new MapPosture(pathItem[0].X, pathItem[0].Y, num10));
					flag = false;
				}
				for (int k = 1; k < num8 + 1; k++)
				{
					double theta = num10 + (double)k * num9;
					double num11 = num10 + Math.PI / 2.0 - (Math.PI - (double)k * num9) / 2.0;
					double num12 = 2.0 * (pathItem[i].R * Math.Sin((double)k * num9 / 2.0));
					double x4 = pathItem[i - 1].X + num12 * Math.Cos(num11);
					double y3 = pathItem[i - 1].Y + num12 * Math.Sin(num11);
					list.Add(new MapPosture(x4, y3, theta));
				}
			}
			if (pathItem[i].R < 0.0)
			{
				double num13 = Math.Abs(pathItem[i].R);
				double x5 = pathItem[i].X - pathItem[i - 1].X;
				double num14 = Math.Atan2(pathItem[i].Y - pathItem[i - 1].Y, x5);
				double num15 = Math.Acos(num / 2.0 / num13);
				double num16 = num14 - num15;
				double num17 = Math.PI - num15 * 2.0;
				int num18 = (int)(num17 * num13 / distance);
				double num19 = num17 / (double)num18;
				double num20 = num14 - (Math.PI / 2.0 - num15) + num17;
				double x6 = pathItem[i - 1].X + num13 * Math.Cos(num16);
				double y4 = pathItem[i - 1].Y + num13 * Math.Sin(num16);
				new MapPoint(x6, y4);
				if (flag)
				{
					list.Add(new MapPosture(pathItem[0].X, pathItem[0].Y, num20));
					flag = false;
				}
				for (int l = 1; l < num18 + 1; l++)
				{
					double theta2 = num20 - (double)l * num19;
					double num21 = num20 - (Math.PI / 2.0 - (Math.PI - (double)l * num19) / 2.0);
					double num22 = 2.0 * (num13 * Math.Sin((double)l * num19 / 2.0));
					double x7 = pathItem[i - 1].X + num22 * Math.Cos(num21);
					double y5 = pathItem[i - 1].Y + num22 * Math.Sin(num21);
					list.Add(new MapPosture(x7, y5, theta2));
				}
			}
		}
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetExportStringCore()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Forward ? "F" : "B");
		stringBuilder.Append(";");
		foreach (AGVPathItem pathItem in PathItems)
		{
			stringBuilder.Append(pathItem.ToString());
			stringBuilder.Append(";");
		}
		stringBuilder.Length--;
		return stringBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Move(Point offset)
	{
		ObservableCollection<AGVPathItem> observableCollection = new ObservableCollection<AGVPathItem>();
		for (int i = 0; i < PathItems.Count; i++)
		{
			observableCollection.Add(new AGVPathItem(PathItems[i].X + ((Point)(ref offset)).X, PathItems[i].Y + ((Point)(ref offset)).Y, PathItems[i].R));
		}
		PathItems = observableCollection;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MapObjectBase JudgeWhichAGVPath(MapPoint mapPoint, MapLayer mapLayer, Func<AGVPath, bool> filter)
	{
		List<AGVPath_nested> list = new List<AGVPath_nested>();
		foreach (AGVPath item2 in mapLayer.MapObjects.OfType<AGVPath>().Where(filter))
		{
			AGVPath_nested item = default(AGVPath_nested);
			item.Path = item2;
			item.uBiSKyqduV(item2.CalculateDistance(mapPoint));
			list.Add(item);
		}
		AGVPath_nested aGVPath_nested = list.Min();
		if (aGVPath_nested.NkNSGQVy2w() < SelectionHelperMargin)
		{
			return aGVPath_nested.Path;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double CalculateDistance(MapPoint mapPoint)
	{
		List<double> list = new List<double>();
		List<MapPosture> list2 = CalculatePoints(PathItems);
		for (int i = 0; i < list2.Count; i++)
		{
			MapPoint b = new MapPoint(list2[i].X, list2[i].Y);
			list.Add(MapPoint.MapptDist(mapPoint, b));
		}
		return list.Min();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		foreach (AGVPathItem pathItem in PathItems)
		{
			if (!((Rect)(ref range)).Contains(new Point(pathItem.X, pathItem.Y)))
			{
				return false;
			}
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IList<ISegment> QEWjHeJKu4()
	{
		List<PathSegment> list = new List<PathSegment>();
		foreach (AGVPathItem pathItem in PathItems)
		{
			list.Add(new PathSegment(pathItem.X, pathItem.Y, pathItem.R));
		}
		return new AGV.Paths.Path(FISjxcw57C, list).GetSegments();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D PsUjSZfaen(IMap P_0, Color P_1, Color P_2, Color P_3, Color P_4, PhongMaterial P_5, PhongMaterial P_6, PhongMaterial P_7, Color4 P_8, Color4 P_9, double P_10, double P_11, int P_12)
	{
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		IList<ISegment> list = QEWjHeJKu4();
		GroupModel3D groupModel3D = new GroupModel3D();
		LineGeometryModel3D lineGeometryModel3D = new LineGeometryModel3D();
		MeshGeometryModel3D meshGeometryModel3D = new MeshGeometryModel3D();
		LineBuilder lineBuilder = new LineBuilder();
		MeshBuilder meshBuilder = new MeshBuilder();
		for (int i = 0; i < PathItems.Count; i++)
		{
			if (i > 0)
			{
				if (base.IsSelected)
				{
					_ = list[i - 1].EndDirection.Value;
					_ = list[i - 1].EndDirection.Value;
				}
				if (PathItems[i].R == 0.0)
				{
					Vector3 p = new Vector3((float)PathItems[i].X, AGVMap.Map.pathbaseheightFor3D, (float)(0.0 - PathItems[i].Y));
					Vector3 p2 = new Vector3((float)PathItems[i - 1].X, AGVMap.Map.pathbaseheightFor3D, (float)(0.0 - PathItems[i - 1].Y));
					lineBuilder.AddLine(p, p2);
				}
				else
				{
					double r = PathItems[i].R;
					double x = PathItems[i].X - PathItems[i - 1].X;
					double y = PathItems[i].Y - PathItems[i - 1].Y;
					double num = AGVPathItem.CalculateDistance(PathItems[i - 1], PathItems[i]);
					double num2 = Math.Atan2(y, x);
					double num3 = Math.Acos(num / 2.0 / r);
					double num4 = num2 + num3;
					double num5 = PathItems[i - 1].X + r * Math.Cos(num4);
					double num6 = PathItems[i - 1].Y + r * Math.Sin(num4);
					double num7 = Math.PI - num3 * 2.0;
					double num8 = Math.Atan2(PathItems[i].Y - num6, PathItems[i].X - num5);
					double num9 = num8 - num7;
					float startAngle = (float)Math.Min(0.0 - num9, 0.0 - num8);
					float endAngle = (float)Math.Max(0.0 - num9, 0.0 - num8);
					lineBuilder.AddYPlaneArc((float)Math.Abs(r), Convert.ToInt16((double)AGVMap.Map.ArcSegmentFrequencyFor3D * Math.Abs(r)), (float)num5, (float)(0.0 - num6), startAngle, endAngle, AGVMap.Map.pathbaseheightFor3D);
				}
			}
			if ((base.Map as Map).StartPathID == base.ObjectId && (base.Map as Map).StartPathItemID == i)
			{
				MeshGeometryModel3D meshGeometryModel3D2 = new MeshGeometryModel3D();
				MeshBuilder meshBuilder2 = new MeshBuilder();
				meshBuilder2.AddSphere(new Vector3((float)PathItems[i].X, 0f, (float)(0.0 - PathItems[i].Y)), P_11 * 1.5);
				meshGeometryModel3D2.Geometry = meshBuilder2.ToMeshGeometry3D();
				meshGeometryModel3D2.Material = P_6;
				groupModel3D.Children.Add(meshGeometryModel3D2);
				BillboardTextModel3D billboardTextModel3D = new BillboardTextModel3D();
				BillboardSingleText3D geometry = new BillboardSingleText3D(0.5f, 0.5f)
				{
					TextInfo = new TextInfo("Start", new Vector3((float)PathItems[i].X, 0.5f, (float)(0.0 - PathItems[i].Y))),
					FontSize = P_12,
					FontColor = P_8,
					FontWeight = FontWeights.Bold,
					Padding = new Thickness(2.0)
				};
				billboardTextModel3D.Geometry = geometry;
				billboardTextModel3D.FixedSize = false;
				groupModel3D.Children.Add(billboardTextModel3D);
			}
			else if ((base.Map as Map).EndPathID == base.ObjectId && (base.Map as Map).EndPathItemID == i)
			{
				MeshGeometryModel3D meshGeometryModel3D3 = new MeshGeometryModel3D();
				MeshBuilder meshBuilder3 = new MeshBuilder();
				meshBuilder3.AddSphere(new Vector3((float)PathItems[i].X, 0f, (float)(0.0 - PathItems[i].Y)), P_11 * 1.5);
				meshGeometryModel3D3.Geometry = meshBuilder3.ToMeshGeometry3D();
				meshGeometryModel3D3.Material = P_7;
				groupModel3D.Children.Add(meshGeometryModel3D3);
				BillboardTextModel3D billboardTextModel3D2 = new BillboardTextModel3D();
				BillboardSingleText3D geometry2 = new BillboardSingleText3D(0.5f, 0.5f)
				{
					TextInfo = new TextInfo("End", new Vector3((float)PathItems[i].X, 0.5f, (float)(0.0 - PathItems[i].Y))),
					FontSize = P_12,
					FontColor = P_9,
					FontWeight = FontWeights.Bold,
					Padding = new Thickness(2.0)
				};
				billboardTextModel3D2.Geometry = geometry2;
				billboardTextModel3D2.FixedSize = false;
				groupModel3D.Children.Add(billboardTextModel3D2);
			}
			meshBuilder.AddBox(new Vector3((float)PathItems[i].X, 0f, (float)(0.0 - PathItems[i].Y)), P_11, AGVMap.Map.pathbaseheightFor3D, P_11, BoxFaces.All);
		}
		lineGeometryModel3D.Geometry = lineBuilder.ToLineGeometry3D(unshareVertices: true);
		lineGeometryModel3D.Color = ((!base.IsSelected) ? (Forward ? P_1 : P_2) : (Forward ? P_3 : P_4));
		lineGeometryModel3D.Thickness = P_10;
		meshGeometryModel3D.Geometry = meshBuilder.ToMeshGeometry3D();
		meshGeometryModel3D.Material = P_5;
		groupModel3D.Children.Add(lineGeometryModel3D);
		groupModel3D.Children.Add(meshGeometryModel3D);
		return groupModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return PsUjSZfaen(map, BaseBrushForward3D, BaseBrushBackward3D, SelectedBrushForward3D, SelectedBrushBackward3D, BaseBrush3DForNode, StartPointBrush3D, EndPointBrush3D, StartPointText3D, EndPointText3D, (double)PathThickness * 0.1, (double)ButtonBaseSize * 0.002, FontSize3D);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return PsUjSZfaen(map, BaseBrushForward3D, BaseBrushBackward3D, SelectedBrushForward3D, SelectedBrushBackward3D, BaseBrush3DForNode, StartPointBrush3D, EndPointBrush3D, StartPointText3D, EndPointText3D, (double)PathThickness * 0.1 * 3.0, (double)ButtonBaseSize * 0.002, FontSize3D);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ExportBackParkTable(string file, IEnumerable<AGVPath> paths)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (!paths.Any([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath o) =>
		{
			return !o.Forward && !string.IsNullOrWhiteSpace(o.BackParkIds);
		}))
		{
			MessageBox.Show("地图上没有与库位关联的路径", "错误", (MessageBoxButton)0, (MessageBoxImage)16);
		}
		else
		{
			if (!SingleInputWindow.TryGetInput("货架层数", "1", out string input))
			{
				return;
			}
			if (!int.TryParse(input, out var result))
			{
				MessageBox.Show("输入的层数信息不正确", "错误", (MessageBoxButton)0, (MessageBoxImage)16);
				return;
			}
			int result2 = 100000;
			if (result > 1)
			{
				if (!SingleInputWindow.TryGetInput("单层货架的库位规模", "1000", out input))
				{
					return;
				}
				if (!int.TryParse(input, out result2))
				{
					MessageBox.Show("输入的规模信息不正确", "错误", (MessageBoxButton)0, (MessageBoxImage)16);
					return;
				}
			}
			XmlDocument val = new XmlDocument();
			XmlDeclaration val2 = val.CreateXmlDeclaration("1.0", "UTF-8", (string)null);
			((XmlNode)val).AppendChild((XmlNode)(object)val2);
			XmlElement val3 = val.CreateElement("ParkAndPaths");
			val3.SetAttribute("LevelCount", result.ToString());
			val3.SetAttribute("LevelScope", result2.ToString());
			((XmlNode)val).AppendChild((XmlNode)(object)val3);
			foreach (AGVPath item in paths.Where([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath o) =>
			{
				return !o.Forward && !string.IsNullOrWhiteSpace(o.BackParkIds);
			}).OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath item) =>
			{
				return item.BackParkIds;
			}))
			{
				string[] array = item.BackParkIds.TrimEnd(new char[1] { ',' }).Split(new char[1] { ',' });
				foreach (string text in array)
				{
					XmlElement val4 = val.CreateElement("Record");
					val4.SetAttribute("ParkId", text);
					((XmlNode)val3).AppendChild((XmlNode)(object)val4);
					val4.SetAttribute("PathNo", item.ObjectId.ToString());
					((XmlNode)val3).AppendChild((XmlNode)(object)val4);
					if (!string.IsNullOrWhiteSpace(item.Information))
					{
						val4.SetAttribute("Function", item.Information);
					}
					((XmlNode)val3).AppendChild((XmlNode)(object)val4);
				}
			}
			val.Save(file);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool ExportPath(IEnumerable<AGVPath> paths, out string content)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected O, but got Unknown
		if (!paths.Any())
		{
			MessageBox.Show("地图上没有路径!", "错误", (MessageBoxButton)0, (MessageBoxImage)16);
			content = null;
			return false;
		}
		if (!MapObjectBase.CheckIDs(paths, out var message))
		{
			MessageBox.Show(message, "错误", (MessageBoxButton)0, (MessageBoxImage)16);
			content = null;
			return false;
		}
		if (!segjuwmfJX(paths, out message))
		{
			MessageBox.Show(message, "错误", (MessageBoxButton)0, (MessageBoxImage)16);
			content = null;
			return false;
		}
		if (!CuZjWe6rG8(paths, out message))
		{
			MessageBox.Show(message, "错误", (MessageBoxButton)0, (MessageBoxImage)16);
			content = null;
			return false;
		}
		if (!uAXj44piWu(paths, out message))
		{
			MessageBox.Show(message, "错误", (MessageBoxButton)0, (MessageBoxImage)16);
			content = null;
			return false;
		}
		XmlDocument val = new XmlDocument();
		val.PreserveWhitespace = true;
		XmlDeclaration val2 = val.CreateXmlDeclaration("1.0", "UTF-8", (string)null);
		((XmlNode)val).AppendChild((XmlNode)(object)val2);
		XmlElement val3 = val.CreateElement("Paths");
		((XmlNode)val).AppendChild((XmlNode)(object)val3);
		foreach (AGVPath item in paths.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath item) =>
		{
			return item.ObjectId;
		}))
		{
			XmlElement val4 = val.CreateElement("Path");
			val4.SetAttribute("No", item.ObjectId.ToString());
			val4.SetAttribute("Detail", item.GetExportStringCore());
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter val5 = new XmlTextWriter((TextWriter)new StringWriter(stringBuilder));
			try
			{
				val5.Formatting = (Formatting)1;
				val5.Indentation = 1;
				val5.IndentChar = '\t';
				((XmlNode)val).WriteTo((XmlWriter)(object)val5);
				content = stringBuilder.ToString();
				return true;
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		catch
		{
			content = string.Empty;
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool uAXj44piWu(IEnumerable<MapObjectBase> P_0, out string P_1)
	{
		if (!SingleInputWindow.TryGetInput("允许最短的倒库路径长度", 1.0, out var input))
		{
			P_1 = "人工取消";
			return false;
		}
		double num = double.MaxValue;
		List<int> list = new List<int>();
		foreach (AGVPath item in P_0.OfType<AGVPath>())
		{
			if (!string.IsNullOrEmpty(item.BackParkIds))
			{
				AGV.Paths.Path path = AGV.Paths.Path.Parse(item.Description);
				if (path.Length < input)
				{
					list.Add(item.ObjectId);
				}
				if (num > path.Length)
				{
					num = path.Length;
				}
			}
		}
		if (list.Any())
		{
			string text = string.Join(",", list);
			Thread thread = new Thread(wOdjJdfcDO);
			thread.ApartmentState = ApartmentState.STA;
			thread.Start(text);
			thread.Join();
			P_1 = $"最短倒库路径长为{num},请检查{text}";
			return false;
		}
		P_1 = null;
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void wOdjJdfcDO(object P_0)
	{
		try
		{
			Clipboard.SetText(P_0 as string);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		AGVPath aGVPath = new AGVPath(id);
		aGVPath.CopyValueFromOther(this);
		aGVPath.CreateModel(id, Forward, PathItems, base.MapLayer);
		return aGVPath;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool segjuwmfJX(IEnumerable<MapObjectBase> P_0, out string P_1)
	{
		Dictionary<string, SortedSet<string>> dictionary = new Dictionary<string, SortedSet<string>>();
		foreach (AGVPath item in P_0.OfType<AGVPath>())
		{
			double x = item.PathItems[0].X;
			double y = item.PathItems[0].Y;
			double x2 = item.PathItems[1].X;
			double y2 = item.PathItems[1].Y;
			if (e2Oj3xkrap(x, x2) && e2Oj3xkrap(y, y2))
			{
				P_1 = $"路径{item.ObjectId}起止点坐标距离过近";
				return false;
			}
			if (!jm5jVm3uRn(dictionary, x, y))
			{
				P_1 = $"路径{item.ObjectId}起点存在过近点";
				return false;
			}
			if (!jm5jVm3uRn(dictionary, x2, y2))
			{
				P_1 = $"路径{item.ObjectId}终点存在过近点";
				return false;
			}
		}
		P_1 = "";
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool CuZjWe6rG8(IEnumerable<MapObjectBase> P_0, out string P_1)
	{
		foreach (AGVPath item in P_0.OfType<AGVPath>())
		{
			if (!item.IsLine() && (double.IsNaN(item.StartDirection) || double.IsNaN(item.StartDirection)))
			{
				P_1 = $"弧线路径{item.ObjectId}存在问题";
				return false;
			}
		}
		P_1 = "";
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool e2Oj3xkrap(double P_0, double P_1)
	{
		if (Math.Abs(P_0 - P_1) < 0.005)
		{
			return P_0.ToString("F3") != P_1.ToString("F3");
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool jm5jVm3uRn(Dictionary<string, SortedSet<string>> P_0, double P_1, double P_2)
	{
		string text = P_1.ToString("F3");
		string text2 = P_2.ToString("F3");
		foreach (KeyValuePair<string, SortedSet<string>> item in P_0)
		{
			if (!(Math.Abs(double.Parse(item.Key) - P_1) < 0.005))
			{
				continue;
			}
			foreach (string item2 in item.Value)
			{
				if (Math.Abs(double.Parse(item2) - P_2) < 0.005 && (!(text == item.Key) || !(text2 == item2)))
				{
					return false;
				}
			}
		}
		if (P_0.TryGetValue(text, out var value))
		{
			if (!value.Contains(text2))
			{
				value.Add(text2);
			}
		}
		else
		{
			P_0.Add(text, new SortedSet<string> { P_2.ToString("F3") });
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static AGVPath()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		ButtonBaseSize = 40;
		SpecialLargeButtonSize = 60;
		SelectionHelperMargin = 0.1;
		CheckSamePathCoordAccThrd = 0.0001;
		StartEndNodeFontSize = 160;
		BaseBrush3DForNode = PhongMaterials.Black;
		StartPointBrush3D = PhongMaterials.Green;
		EndPointBrush3D = PhongMaterials.Blue;
		StartPointText3D = Color.Green;
		EndPointText3D = Color.Blue;
		BaseBrushForward = Brushes.Black;
		BaseBrushBackward = Brushes.Black;
		BackParkBrushBackward = Brushes.DarkGray;
		StartPointBrush = Brushes.Green;
		EndPointBrush = Brushes.Blue;
		SelectedBrushForward = Brushes.Green;
		SelectedBrushBackward = Brushes.Red;
		BaseBrushForward3D = Color.Black;
		BaseBrushBackward3D = Color.Black;
		SelectedBrushForward3D = Color.Green;
		SelectedBrushBackward3D = Color.Red;
		ButtonBaseColor = Brushes.Black;
		ButtonSelectedColor = Brushes.DarkGray;
		HighlightedForwardBrush = Brushes.LightGreen;
		HighlightedBackwardBrush = Brushes.Orange;
		ArrowStrokeLength = 80;
		PathThickness = 10;
		FontSize3D = 20;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool Dl7j2oaw0m(AGVPath P_0)
	{
		if (CheckIfSamePhysicalAGVPath(this, P_0))
		{
			return P_0.ObjectId != base.ObjectId;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool cycj5Hbr5M(AGVPath P_0)
	{
		if (CheckIfSamePhysicalAGVPath(this, P_0))
		{
			return P_0.ObjectId != base.ObjectId;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool Hm8jRoO7Pu(MapObjectBase P_0)
	{
		return P_0.ObjectId == (base.Map as Map).StartPathID;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool QKWjgUVtBj(MapObjectBase P_0)
	{
		return P_0.ObjectId == (base.Map as Map).StartPathID;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool vexjoMyKUk(MapObjectBase P_0)
	{
		return P_0.ObjectId == (base.Map as Map).EndPathID;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool WPvjdoaXFd(MapObjectBase P_0)
	{
		return P_0.ObjectId == (base.Map as Map).EndPathID;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool bakjBGEkvC(AGVPath P_0)
	{
		if (CheckIfSamePhysicalAGVPath(this, P_0))
		{
			return P_0.ObjectId != base.ObjectId;
		}
		return false;
	}
}
