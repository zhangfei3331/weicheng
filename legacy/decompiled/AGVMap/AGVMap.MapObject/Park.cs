using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Serialization;
using AGV.State;
using AGVMap.HelperFunctions;
using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using g5L695wqDfUkqbXGhN;
using lJDWBq4RmlISw8hyjt;

namespace AGVMap.MapObject;

public class Park : PointObject, Of4a4tSnuFNoDGNyay, I3DObject
{
	public enum ParkMode
	{
		SingleDirection,
		DualDirection,
		FourDirection
	}

	public static double ParkEdgeThickness;

	protected static readonly SolidColorBrush BaseBrush;

	protected static readonly Color BaseBrush3D;

	protected static readonly Color BaseBrush3DWaitingIn;

	protected static readonly Color BaseBrush3DWaitingOut;

	protected static readonly SolidColorBrush SelectedBrush;

	protected static readonly SolidColorBrush TouchBrush;

	protected static readonly Color4 StartPointText3D;

	protected static readonly PhongMaterial BoxColor3D;

	protected static readonly int FontSize3D;

	[CompilerGenerated]
	private AGVPath NfZHR90JTI;

	[CompilerGenerated]
	private MapPoint EYsHgNUfj7;

	private static readonly List<string> xSWHoh53CH;

	[CompilerGenerated]
	private Element3D xpOHdoJAT8;

	private double JR1HBP3ZNs;

	private double AmXHlF7l3k;

	private ParkMode uvKHyRIMVW;

	private ParkType mqOHF3W64W;

	private StateType oPOHNSHSRa;

	private string eJ1HxntA86;

	private string OtfHM3WXU9;

	private string LrYHGev4Ki;

	private string smoHKvHHLx;

	private List<string> wvXH89ReZ6;

	private bool ciqHZCqxam;

	private bool s6NHfcGCPY;

	public AGVPath path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return NfZHR90JTI;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			NfZHR90JTI = value;
		}
	}

	public MapPoint pathendpt
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return EYsHgNUfj7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			EYsHgNUfj7 = value;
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
			return xpOHdoJAT8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xpOHdoJAT8 = value;
		}
	}

	[XmlAttribute]
	public double Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return JR1HBP3ZNs;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (JR1HBP3ZNs != value)
			{
				JR1HBP3ZNs = value;
				OnPropertyChanged("Width", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return AmXHlF7l3k;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (AmXHlF7l3k != value)
			{
				AmXHlF7l3k = value;
				OnPropertyChanged("Length", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public ParkMode Mode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return uvKHyRIMVW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (uvKHyRIMVW != value)
			{
				uvKHyRIMVW = value;
				OnPropertyChanged("Mode", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public ParkType ParkType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return mqOHF3W64W;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (mqOHF3W64W != value)
			{
				mqOHF3W64W = value;
				OnPropertyChanged("ParkType", refreshNeeded: false);
			}
		}
	}

	[XmlIgnore]
	public StateType State
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return oPOHNSHSRa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (oPOHNSHSRa != value)
			{
				oPOHNSHSRa = value;
				OnPropertyChanged("State", refreshNeeded: true);
			}
		}
	}

	[XmlElement]
	[Description("库位名称")]
	public string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return eJ1HxntA86;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (eJ1HxntA86 != value)
			{
				eJ1HxntA86 = value;
				OnPropertyChanged("Name", refreshNeeded: false);
			}
		}
	}

	[Description("线库名称")]
	[XmlElement]
	public string StorageLine
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return OtfHM3WXU9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (OtfHM3WXU9 != value)
			{
				OtfHM3WXU9 = value;
				OnPropertyChanged("StorageLine", refreshNeeded: false);
			}
		}
	}

	[Description("库位文本")]
	[XmlElement]
	public string Text
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return LrYHGev4Ki;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (LrYHGev4Ki != value)
			{
				LrYHGev4Ki = value;
				OnPropertyChanged("Text", refreshNeeded: false);
			}
		}
	}

	[XmlElement]
	public string LockGroup
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return smoHKvHHLx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (smoHKvHHLx != value)
			{
				smoHKvHHLx = value;
				OnPropertyChanged("LockGroup", refreshNeeded: false);
			}
		}
	}

	[XmlArrayItem("ImageName")]
	[XmlArray("ImageNames")]
	public List<string> ImageNames
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return wvXH89ReZ6;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (wvXH89ReZ6 != value)
			{
				wvXH89ReZ6 = value;
				OnPropertyChanged("ImageNames", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public bool IsImageDisplayMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ciqHZCqxam;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (ciqHZCqxam != value)
			{
				ciqHZCqxam = value;
				OnPropertyChanged("IsImageDisplayMode", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Park()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Park(int objectId)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, ObjectType.库位);
		uvKHyRIMVW = ParkMode.SingleDirection;
		wvXH89ReZ6 = new List<string>();
		oPOHNSHSRa = StateType.StandBy;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Touch()
	{
		s6NHfcGCPY = true;
		base.IsSelected = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel(int id, MapPoint position, double angle, double width, double length, ParkMode mode, MapLayer mapLayer, bool isimagemode = false, StateType state = StateType.StandBy)
	{
		SetMapObjetQuite(id, mapLayer);
		SetPointQuiet(position, angle);
		Length = length;
		Width = width;
		Mode = mode;
		IsImageDisplayMode = isimagemode;
		State = state;
		Refresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreatName(string storagename, string linename)
	{
		Name = storagename;
		StorageLine = linename;
		Refresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ModifiedID(int id)
	{
		ModifiedObjectId(id);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IList<Point> ConstructOuterBound()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		foreach (Point item in new List<Point>
		{
			new Point(Length * 0.5, Width * 0.5),
			new Point(Length * -0.5, Width * 0.5),
			new Point(Length * -0.5, Width * -0.5),
			new Point(Length * 0.5, Width * -0.5)
		})
		{
			Point current = item;
			double num = Math.Sqrt(Math.Pow(((Point)(ref current)).X, 2.0) + Math.Pow(((Point)(ref current)).Y, 2.0));
			double num2 = Math.Atan2(((Point)(ref current)).Y, ((Point)(ref current)).X) - base.Angle;
			double x = base.Position.X + num * Math.Cos(num2);
			double y = base.Position.Y + num * Math.Sin(num2);
			MapPoint map = new MapPoint(x, y);
			list.Add((base.Map as Map).Map2Windows(map));
		}
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement FItHu6NvRh(IMap P_0, SolidColorBrush P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Expected O, but got Unknown
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Expected O, but got Unknown
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Expected O, but got Unknown
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Expected O, but got Unknown
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Expected O, but got Unknown
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Expected O, but got Unknown
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0814: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Expected O, but got Unknown
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Expected O, but got Unknown
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d49: Expected O, but got Unknown
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Expected O, but got Unknown
		//IL_0995: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ca: Expected O, but got Unknown
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Expected O, but got Unknown
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Expected O, but got Unknown
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Expected O, but got Unknown
		//IL_0c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd6: Expected O, but got Unknown
		Canvas val = new Canvas();
		MapPoint item = new MapPoint(base.Position.X, base.Position.Y);
		Point val2 = P_0.Map2Windows(base.Position);
		if (ParkType == ParkType.AGVPark)
		{
			RotateTransform renderTransform = new RotateTransform(0.0 - base.Angle.Rad2Angle(), Length * 0.5 * (double)AGVMap.Map.GUIRATIO, Width * 0.5 * (double)AGVMap.Map.GUIRATIO);
			Rectangle val3 = new Rectangle
			{
				Width = Length * (double)AGVMap.Map.GUIRATIO,
				Height = Width * (double)AGVMap.Map.GUIRATIO,
				StrokeThickness = 20.0,
				Stroke = (Brush)(object)P_1,
				RenderTransform = (Transform)(object)renderTransform
			};
			Canvas.SetLeft((UIElement)(object)val3, ((Point)(ref val2)).X - ((FrameworkElement)val3).Width / 2.0);
			Canvas.SetTop((UIElement)(object)val3, ((Point)(ref val2)).Y - ((FrameworkElement)val3).Height / 2.0);
			((Panel)val).Children.Add((UIElement)(object)val3);
		}
		else if (IsImageDisplayMode)
		{
			RotateTransform renderTransform2 = new RotateTransform(0.0 - base.Angle.Rad2Angle(), Math.Max(Width, Length) * 0.5 * (double)AGVMap.Map.GUIRATIO, Math.Min(Width, Length) * 0.5 * (double)AGVMap.Map.GUIRATIO);
			Image val4 = new Image
			{
				Width = Math.Max(Width, Length) * (double)AGVMap.Map.GUIRATIO,
				Height = Math.Min(Width, Length) * (double)AGVMap.Map.GUIRATIO,
				Source = (ImageSource)(object)ImageCache.GetImageByName(ImageNames[(int)State]),
				Stretch = (Stretch)1,
				RenderTransform = (Transform)(object)renderTransform2
			};
			Canvas.SetLeft((UIElement)(object)val4, ((Point)(ref val2)).X - ((FrameworkElement)val4).Width / 2.0);
			Canvas.SetTop((UIElement)(object)val4, ((Point)(ref val2)).Y - ((FrameworkElement)val4).Height / 2.0);
			((Panel)val).Children.Add((UIElement)(object)val4);
		}
		else
		{
			ObservableCollection<MapPoint> observableCollection = new ObservableCollection<MapPoint>();
			switch (Mode)
			{
			case ParkMode.SingleDirection:
			{
				Polygon val11 = new Polygon();
				((Shape)val11).Fill = (Brush)(object)P_1;
				item.X += Length / 2.0;
				item.Y += Width / 2.0;
				observableCollection.Add(item);
				item.X -= Length;
				observableCollection.Add(item);
				item.Y -= Width;
				observableCollection.Add(item);
				item.X += Length;
				observableCollection.Add(item);
				item.Y += ParkEdgeThickness;
				observableCollection.Add(item);
				item.X -= Length - ParkEdgeThickness;
				observableCollection.Add(item);
				item.Y += Width - ParkEdgeThickness * 2.0;
				observableCollection.Add(item);
				item.X += Length - ParkEdgeThickness;
				observableCollection.Add(item);
				item.Y += ParkEdgeThickness;
				observableCollection.Add(item);
				foreach (MapPoint item2 in observableCollection)
				{
					val11.Points.Add(P_0.Map2Windows(item2));
				}
				((UIElement)val11).RenderTransform = (Transform)new RotateTransform
				{
					Angle = base.Angle.Rad2Angle(),
					CenterX = ((Point)(ref val2)).X,
					CenterY = ((Point)(ref val2)).Y
				};
				((Panel)val).Children.Add((UIElement)(object)val11);
				break;
			}
			case ParkMode.DualDirection:
			{
				Polygon val9 = new Polygon();
				((Shape)val9).Fill = (Brush)(object)P_1;
				item.X += Length / 2.0;
				item.Y += Width / 2.0;
				observableCollection.Add(item);
				item.X -= Length;
				observableCollection.Add(item);
				item.Y -= ParkEdgeThickness;
				observableCollection.Add(item);
				item.X += Length;
				observableCollection.Add(item);
				foreach (MapPoint item3 in observableCollection)
				{
					val9.Points.Add(P_0.Map2Windows(item3));
				}
				((UIElement)val9).RenderTransform = (Transform)new RotateTransform
				{
					Angle = base.Angle.Rad2Angle(),
					CenterX = ((Point)(ref val2)).X,
					CenterY = ((Point)(ref val2)).Y
				};
				((Panel)val).Children.Add((UIElement)(object)val9);
				Polygon val10 = new Polygon();
				((Shape)val10).Fill = (Brush)(object)P_1;
				item = new MapPoint(base.Position.X, base.Position.Y);
				observableCollection.Clear();
				item.X -= Length / 2.0;
				item.Y -= Width / 2.0;
				observableCollection.Add(item);
				item.X += Length;
				observableCollection.Add(item);
				item.Y += ParkEdgeThickness;
				observableCollection.Add(item);
				item.X -= Length;
				observableCollection.Add(item);
				foreach (MapPoint item4 in observableCollection)
				{
					val10.Points.Add(P_0.Map2Windows(item4));
				}
				((UIElement)val10).RenderTransform = (Transform)new RotateTransform
				{
					Angle = base.Angle.Rad2Angle(),
					CenterX = ((Point)(ref val2)).X,
					CenterY = ((Point)(ref val2)).Y
				};
				((Panel)val).Children.Add((UIElement)(object)val10);
				break;
			}
			case ParkMode.FourDirection:
			{
				Polygon val5 = new Polygon();
				((Shape)val5).Fill = (Brush)(object)P_1;
				item.X += Length / 2.0 + ParkEdgeThickness;
				item.Y += Width / 2.0;
				observableCollection.Add(item);
				item.X -= Length + 2.0 * ParkEdgeThickness;
				observableCollection.Add(item);
				item.Y -= ParkEdgeThickness;
				observableCollection.Add(item);
				item.X += Length + 2.0 * ParkEdgeThickness;
				observableCollection.Add(item);
				foreach (MapPoint item5 in observableCollection)
				{
					val5.Points.Add(P_0.Map2Windows(item5));
				}
				((UIElement)val5).RenderTransform = (Transform)new RotateTransform
				{
					Angle = base.Angle.Rad2Angle(),
					CenterX = ((Point)(ref val2)).X,
					CenterY = ((Point)(ref val2)).Y
				};
				((Panel)val).Children.Add((UIElement)(object)val5);
				Polygon val6 = new Polygon();
				((Shape)val6).Fill = (Brush)(object)P_1;
				item = new MapPoint(base.Position.X, base.Position.Y);
				observableCollection.Clear();
				item.X -= Length / 2.0 + ParkEdgeThickness;
				item.Y -= Width / 2.0;
				observableCollection.Add(item);
				item.X += Length + 2.0 * ParkEdgeThickness;
				observableCollection.Add(item);
				item.Y += ParkEdgeThickness;
				observableCollection.Add(item);
				item.X -= Length + 2.0 * ParkEdgeThickness;
				observableCollection.Add(item);
				foreach (MapPoint item6 in observableCollection)
				{
					val6.Points.Add(P_0.Map2Windows(item6));
				}
				((UIElement)val6).RenderTransform = (Transform)new RotateTransform
				{
					Angle = base.Angle.Rad2Angle(),
					CenterX = ((Point)(ref val2)).X,
					CenterY = ((Point)(ref val2)).Y
				};
				((Panel)val).Children.Add((UIElement)(object)val6);
				Polygon val7 = new Polygon();
				((Shape)val7).Fill = (Brush)(object)P_1;
				item = new MapPoint(base.Position.X, base.Position.Y);
				observableCollection.Clear();
				item.X += Length / 2.0;
				item.Y += Width / 2.0 + ParkEdgeThickness;
				observableCollection.Add(item);
				item.Y -= Width + 2.0 * ParkEdgeThickness;
				observableCollection.Add(item);
				item.X -= ParkEdgeThickness;
				observableCollection.Add(item);
				item.Y += Width + 2.0 * ParkEdgeThickness;
				observableCollection.Add(item);
				foreach (MapPoint item7 in observableCollection)
				{
					val7.Points.Add(P_0.Map2Windows(item7));
				}
				((UIElement)val7).RenderTransform = (Transform)new RotateTransform
				{
					Angle = base.Angle.Rad2Angle(),
					CenterX = ((Point)(ref val2)).X,
					CenterY = ((Point)(ref val2)).Y
				};
				((Panel)val).Children.Add((UIElement)(object)val7);
				Polygon val8 = new Polygon();
				((Shape)val8).Fill = (Brush)(object)P_1;
				item = new MapPoint(base.Position.X, base.Position.Y);
				observableCollection.Clear();
				item.X -= Length / 2.0;
				item.Y -= Width / 2.0 + ParkEdgeThickness;
				observableCollection.Add(item);
				item.Y += Width + 2.0 * ParkEdgeThickness;
				observableCollection.Add(item);
				item.X += ParkEdgeThickness;
				observableCollection.Add(item);
				item.Y -= Width + 2.0 * ParkEdgeThickness;
				observableCollection.Add(item);
				foreach (MapPoint item8 in observableCollection)
				{
					val8.Points.Add(P_0.Map2Windows(item8));
				}
				((UIElement)val8).RenderTransform = (Transform)new RotateTransform
				{
					Angle = base.Angle.Rad2Angle(),
					CenterX = ((Point)(ref val2)).X,
					CenterY = ((Point)(ref val2)).Y
				};
				((Panel)val).Children.Add((UIElement)(object)val8);
				break;
			}
			}
		}
		foreach (FrameworkElement item9 in ((IEnumerable)((Panel)val).Children).OfType<FrameworkElement>())
		{
			LazyLoadToolTip(item9);
		}
		if (base.IsSelected)
		{
			((UIElement)val).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(ignHWBqgpN);
		}
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return FItHu6NvRh(map, BaseBrush);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		SolidColorBrush val = (s6NHfcGCPY ? TouchBrush : SelectedBrush);
		s6NHfcGCPY = false;
		return FItHu6NvRh(map, val);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ignHWBqgpN(object P_0, MouseButtonEventArgs P_1)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		if (P_1.ClickCount != 2)
		{
			return;
		}
		ParkUpdateWindow parkUpdateWindow = new ParkUpdateWindow(base.Position, Width, Length, base.Angle, Mode);
		((Window)parkUpdateWindow).WindowStartupLocation = (WindowStartupLocation)1;
		if (((Window)parkUpdateWindow).ShowDialog() == true)
		{
			try
			{
				base.Angle = Convert.ToDouble(parkUpdateWindow.txtParkAngle.Text) * Math.PI / 180.0;
				base.Position = MapPoint.Parse(parkUpdateWindow.txtParkPosition.Text);
				Width = Convert.ToDouble(parkUpdateWindow.txtParkWidth.Text);
				Length = Convert.ToDouble(parkUpdateWindow.txtParkHeight.Text);
				ParkMode mode = ((((ToggleButton)parkUpdateWindow.mode_singledir).IsChecked != true) ? ((((ToggleButton)parkUpdateWindow.mode_dualdir).IsChecked == true) ? ParkMode.DualDirection : ParkMode.FourDirection) : ParkMode.SingleDirection);
				Mode = mode;
				ForcedRefresh();
			}
			catch (Exception ex)
			{
				MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Element3D H2jH3aDqs0(IMap P_0, Color P_1, Color P_2, Color P_3, double P_4, Color4 P_5, int P_6, PhongMaterial P_7)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_011c: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected O, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected O, but got Unknown
		//IL_029a: Expected O, but got Unknown
		GroupModel3D groupModel3D = new GroupModel3D();
		LineGeometryModel3D lineGeometryModel3D = new LineGeometryModel3D();
		LineBuilder lineBuilder = new LineBuilder();
		lineBuilder.AddBox(new Vector3(0f, 0f, 0f), Math.Max(Width, Length), AGVMap.Map.pathbaseheightFor3D, Math.Min(Width, Length));
		lineGeometryModel3D.Geometry = lineBuilder.ToLineGeometry3D(unshareVertices: true);
		switch (State)
		{
		case StateType.WaitingIn:
			lineGeometryModel3D.Color = P_2;
			break;
		case StateType.WaitingOut:
			lineGeometryModel3D.Color = P_3;
			break;
		default:
			lineGeometryModel3D.Color = P_1;
			break;
		}
		lineGeometryModel3D.Thickness = P_4;
		lineGeometryModel3D.Transform = ((Transform3D)new RotateTransform3D((Rotation3D)new AxisAngleRotation3D(new Vector3D(0.0, 1.0, 0.0), base.Angle.Rad2Angle()))).AppendTransform((Transform3D)new TranslateTransform3D(base.Position.X, 0.0, 0.0 - base.Position.Y));
		groupModel3D.Children.Add(lineGeometryModel3D);
		BillboardTextModel3D billboardTextModel3D = new BillboardTextModel3D();
		BillboardSingleText3D geometry = new BillboardSingleText3D(0.5f, 0.5f)
		{
			TextInfo = new TextInfo(base.ObjectId.ToString(), new Vector3((float)base.Position.X, 0.5f, (float)(0.0 - base.Position.Y))),
			FontSize = P_6,
			FontColor = P_5,
			FontWeight = FontWeights.Bold,
			Padding = new Thickness(2.0)
		};
		billboardTextModel3D.Geometry = geometry;
		billboardTextModel3D.FixedSize = false;
		groupModel3D.Children.Add(billboardTextModel3D);
		if (State == StateType.Busy || State == StateType.WaitingOut)
		{
			MeshGeometryModel3D meshGeometryModel3D = new MeshGeometryModel3D();
			MeshBuilder meshBuilder = new MeshBuilder();
			meshBuilder.AddBox(new Vector3(0f, 0f, 0f), 1.0, 1.0, 0.8, BoxFaces.All);
			meshGeometryModel3D.Transform = ((Transform3D)new RotateTransform3D((Rotation3D)new AxisAngleRotation3D(new Vector3D(0.0, 1.0, 0.0), base.Angle.Rad2Angle()))).AppendTransform((Transform3D)new TranslateTransform3D(base.Position.X, 0.5, 0.0 - base.Position.Y));
			meshGeometryModel3D.Geometry = meshBuilder.ToMeshGeometry3D();
			meshGeometryModel3D.Material = P_7;
			groupModel3D.Children.Add(meshGeometryModel3D);
		}
		return groupModel3D;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateShape3D(IMap map)
	{
		return H2jH3aDqs0(map, BaseBrush3D, BaseBrush3DWaitingIn, BaseBrush3DWaitingOut, ParkEdgeThickness * 30.0, Color.Black, FontSize3D, BoxColor3D);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Element3D CreateSelectedShape3D(IMap map)
	{
		return H2jH3aDqs0(map, BaseBrush3D, BaseBrush3DWaitingIn, BaseBrush3DWaitingOut, ParkEdgeThickness * 30.0, Color.Black, FontSize3D, BoxColor3D);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		Point val = default(Point);
		((Point)(ref val))._002Ector(base.Position.X + Math.Cos(base.Angle) * Length * 0.5, base.Position.Y + Math.Sin(base.Angle) * Width * 0.5);
		int num = 1 & (((Rect)(ref range)).Contains(val) ? 1 : 0);
		Point val2 = default(Point);
		((Point)(ref val2))._002Ector(base.Position.X - Math.Cos(base.Angle) * Length * 0.5, base.Position.Y + Math.Sin(base.Angle) * Width * 0.5);
		int num2 = num & (((Rect)(ref range)).Contains(val2) ? 1 : 0);
		Point val3 = default(Point);
		((Point)(ref val3))._002Ector(base.Position.X + Math.Cos(base.Angle) * Length * 0.5, base.Position.Y - Math.Sin(base.Angle) * Width * 0.5);
		int num3 = num2 & (((Rect)(ref range)).Contains(val3) ? 1 : 0);
		Point val4 = default(Point);
		((Point)(ref val4))._002Ector(base.Position.X - Math.Cos(base.Angle) * Length * 0.5, base.Position.Y - Math.Sin(base.Angle) * Width * 0.5);
		return (byte)((uint)num3 & (((Rect)(ref range)).Contains(val4) ? 1u : 0u)) != 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ExportSql(string file, IEnumerable<Park> parks)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		if (MapObjectBase.CheckIDs(parks, out var message) && wb0HVoZpvl(parks, out message))
		{
			SingleInputWindow singleInputWindow = new SingleInputWindow("樓層訊息", "01");
			if (((Window)singleInputWindow).ShowDialog() != true)
			{
				return;
			}
			string text = singleInputWindow.input.Text;
			List<string> list = new List<string>();
			if ((int)MessageBox.Show("是否添加删除语句?", "提示", (MessageBoxButton)4) == 6)
			{
				list.Add("delete from  DATA_PARK;");
			}
			foreach (Park item in parks.Where([MethodImpl(MethodImplOptions.NoInlining)] (Park item) =>
			{
				return item.ParkType == ParkType.Normal;
			}))
			{
				list.Add(item.pBtH2NXWBm(text));
			}
			File.WriteAllLines(file, list);
		}
		else
		{
			MessageBox.Show(message);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool wb0HVoZpvl(IEnumerable<Park> P_0, out string P_1)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (Park item in P_0)
		{
			hashSet.Add(item.ObjectId.ToString());
		}
		foreach (Park item2 in P_0)
		{
			if (!string.IsNullOrEmpty(item2.Text))
			{
				if (hashSet.Contains(item2.Text))
				{
					P_1 = "文本重复:" + item2.ObjectId;
					return false;
				}
				hashSet.Add(item2.Text);
			}
			if (!string.IsNullOrEmpty(item2.Name))
			{
				if (hashSet.Contains(item2.Name))
				{
					P_1 = "名称重复:" + item2.ObjectId;
					return false;
				}
				hashSet.Add(item2.Name);
			}
			if (!string.IsNullOrEmpty(item2.StorageLine))
			{
				if (hashSet.Contains(item2.StorageLine))
				{
					P_1 = "线库名称重复:" + item2.ObjectId;
					return false;
				}
				hashSet.Add(item2.StorageLine);
			}
		}
		P_1 = "";
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string pBtH2NXWBm(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("insert into DATA_PARK (PARK_ID,PARK_NAME,EXTERNAL_NAME,POSTURE,DISTRICT,USE_STATE,STORAGE_LINE,PARK_SIZE,LOCK_GROUP,GROUPS,LAST_UPDATE_TIME) values (");
		stringBuilder.AppendFormat("'{0}',", base.ObjectId.ToString());
		stringBuilder.AppendFormat("'{0}',", Text);
		stringBuilder.AppendFormat("'{0}',", Name);
		stringBuilder.AppendFormat("'{0},{1},{2}',", base.Position.X.ToString("F3"), base.Position.Y.ToString("F3"), base.Angle.ToString("F3"));
		stringBuilder.AppendFormat("'{0}',", P_0);
		stringBuilder.AppendFormat("'{0}',", 1);
		stringBuilder.AppendFormat("'{0}',", StorageLine);
		stringBuilder.AppendFormat("'{0},{1}',", Width.ToString("F3"), Length.ToString("F3"));
		stringBuilder.AppendFormat("'{0}',", LockGroup);
		stringBuilder.AppendFormat("'{0}',", base.Groups);
		stringBuilder.AppendFormat("CURRENT_TIMESTAMP);");
		return stringBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		Park park = new Park(id);
		park.JR1HBP3ZNs = JR1HBP3ZNs;
		park.AmXHlF7l3k = AmXHlF7l3k;
		park.uvKHyRIMVW = uvKHyRIMVW;
		park.wvXH89ReZ6 = new List<string>(wvXH89ReZ6);
		park.oPOHNSHSRa = oPOHNSHSRa;
		park.CopyValueFromOther(this);
		return park;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private string CsTH5axWax()
	{
		MapPoint[] obj = new MapPoint[4]
		{
			base.Position.Offset(new MapPoint(-0.6, -0.6)),
			base.Position.Offset(new MapPoint(0.6, -0.6)),
			base.Position.Offset(new MapPoint(0.6, 0.6)),
			base.Position.Offset(new MapPoint(-0.6, 0.6))
		};
		StringBuilder stringBuilder = new StringBuilder();
		MapPoint[] array = obj;
		for (int i = 0; i < array.Length; i++)
		{
			MapPoint mapPoint = array[i];
			stringBuilder.Append(mapPoint.ToString());
			stringBuilder.Append(";");
		}
		stringBuilder.Length--;
		return stringBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void ExprotAGVParks(string file, string district, IEnumerable<Park> parks)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		XmlElement val2 = val.CreateElement("AGVParks");
		((XmlNode)val).AppendChild((XmlNode)(object)val2);
		foreach (Park item in parks.Where([MethodImpl(MethodImplOptions.NoInlining)] (Park item) =>
		{
			return item.ParkType == ParkType.AGVPark;
		}))
		{
			XmlElement val3 = val.CreateElement("AGVPark");
			val3.SetAttribute("Id", item.ObjectId.ToString());
			if (!string.IsNullOrWhiteSpace(district))
			{
				val3.SetAttribute("District", district);
			}
			((XmlNode)val2).AppendChild((XmlNode)(object)val3);
		}
		val.Save(file);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void LoadCompleted()
	{
		base.LoadCompleted();
		if (ImageNames.Count == 0)
		{
			ImageNames.AddRange(xSWHoh53CH);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Park()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		ParkEdgeThickness = 0.08;
		BaseBrush = Brushes.Yellow;
		BaseBrush3D = Color.Yellow;
		BaseBrush3DWaitingIn = Color.Green;
		BaseBrush3DWaitingOut = Color.Green;
		SelectedBrush = Brushes.Red;
		TouchBrush = Brushes.Purple;
		StartPointText3D = Color.Black;
		BoxColor3D = PhongMaterials.Bronze;
		FontSize3D = 20;
		xSWHoh53CH = new List<string> { "park_standby.png", "park_standby.png", "park_waitingin.png", "park_busy.png", "park_waitingout.png", "park_standby.png", "park_standby.png", "park_disable.png", "park_disable.png" };
	}
}
