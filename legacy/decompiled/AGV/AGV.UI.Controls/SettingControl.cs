using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using AGV.Geometry;
using AGV.Multilingual;
using AGV.Paths;
using AGV.SencerControl;
using AGV.UI.Authority;
using AGV.UI.ViewModel;
using AGV.UI.Windows;
using AGVMap;
using AGVMap.MapObject;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using netDxf.Collections;
using phfJcBKffc4ElfgoMp;
using qTUR0vAZBCpqMbKDM97;

namespace AGV.UI.Controls;

public class SettingControl : UserControl, IComponentConnector
{
	public delegate void ReturnButtonClickedHandler();

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass20_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnReturn_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass31_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CZoomIn_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass32_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CZoomOut_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass33_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CUp_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass34_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CDown_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass35_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CLeft_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass36_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CRight_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass37_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CTrace_Click_003Eb__0()
		{
			object obj = sender;
			Button val = (Button)((obj is Button) ? obj : null);
			if (val != null)
			{
				return ((ContentControl)val).Content.ToString();
			}
			return "";
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass40_0
	{
		public SelectionChangedEventArgs e;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass40_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CtabControl_SelectionChanged_003Eb__0()
		{
			object? obj = e.AddedItems[0];
			TabItem val = (TabItem)((obj is TabItem) ? obj : null);
			if (val != null)
			{
				return ((HeaderedContentControl)val).Header.ToString();
			}
			return "";
		}
	}

	private LoggerHelper uVql8n19NE;

	private DispatcherTimer cmiliqosqx;

	[CompilerGenerated]
	private ReturnButtonClickedHandler EJcltg8Go0;

	private ISencerControl R3llNhwQwY;

	private IBatteryManager lPklR245NW;

	private LoginHelper srXler9FhO;

	private AGV.Paths.Path THelbiiAdi;

	private AGV.Paths.Path GJslH2wUac;

	internal Label lbTime;

	internal BatteryDisplayControl ucBattery;

	internal TabControl tabControl;

	internal TabItem tabItemVelocity;

	internal VelocitySettingControl velocitySetting;

	internal OdometerControl odometerControl;

	internal StatusControl statusControl;

	internal RowDefinition row_btn;

	internal RowDefinition row_map;

	internal Map map;

	internal CheckBox operationHideShow;

	internal CheckBox informationHideShow;

	internal Grid information;

	internal Label itemPosture;

	internal Label itemArmPosture;

	internal Label itemVelocity;

	internal TabItem tabItemSenserSettings;

	internal SensorControl sensorcontrol;

	internal TabItem tabItemTaskSettings;

	internal TabItem tabItemBreaks;

	internal TabItem tabItemSeniorSettings;

	internal LoginControl loginControl;

	internal Button btnReturn;

	private bool r0Xljq0lQS;

	public double Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return odometerControl.Distance;
		}
	}

	public double ToltalDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return odometerControl.All;
		}
	}

	public event ReturnButtonClickedHandler ReturnButtonClicked
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			ReturnButtonClickedHandler returnButtonClickedHandler = EJcltg8Go0;
			ReturnButtonClickedHandler returnButtonClickedHandler2;
			do
			{
				returnButtonClickedHandler2 = returnButtonClickedHandler;
				ReturnButtonClickedHandler value2 = (ReturnButtonClickedHandler)Delegate.Combine(returnButtonClickedHandler2, value);
				returnButtonClickedHandler = Interlocked.CompareExchange(ref EJcltg8Go0, value2, returnButtonClickedHandler2);
			}
			while ((object)returnButtonClickedHandler != returnButtonClickedHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			ReturnButtonClickedHandler returnButtonClickedHandler = EJcltg8Go0;
			ReturnButtonClickedHandler returnButtonClickedHandler2;
			do
			{
				returnButtonClickedHandler2 = returnButtonClickedHandler;
				ReturnButtonClickedHandler value2 = (ReturnButtonClickedHandler)Delegate.Remove(returnButtonClickedHandler2, value);
				returnButtonClickedHandler = Interlocked.CompareExchange(ref EJcltg8Go0, value2, returnButtonClickedHandler2);
			}
			while ((object)returnButtonClickedHandler != returnButtonClickedHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SettingControl()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		uVql8n19NE = new LoggerHelper();
		cmiliqosqx = new DispatcherTimer();
		srXler9FhO = LoginHelper.pbcHFSlBLN();
		((UserControl)this)._002Ector();
		InitializeComponent();
		((FrameworkElement)this).DataContext = new IoViewModel();
		R3llNhwQwY = SencerControlFactory.Create();
		((ContentControl)sensorcontrol.scrollViewerSensorSettings).Content = R3llNhwQwY;
		loginControl.Login = HN8qvtaRnM;
		if (!Predefine.MoseQkpfFD().UsePassword)
		{
			VMNqsZyvCq();
		}
		if (Predefine.MoseQkpfFD().LoadFullMap)
		{
			map.ImportPathFromXML("config/path.config");
		}
		map.AddAGVModel(Predefine.MoseQkpfFD().WBsAoEPRAt.Points);
		map.Refresh();
		cmiliqosqx.Interval = TimeSpan.FromSeconds(0.1);
		cmiliqosqx.Tick += fC3qQlOXpA;
		cmiliqosqx.Start();
		lPklR245NW = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IBatteryManager>().First();
		string text = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image/second.jpg");
		if (File.Exists(text))
		{
			Uri uri = new Uri(text, UriKind.Relative);
			ImageBrush val = new ImageBrush();
			val.ImageSource = (ImageSource)new BitmapImage(uri);
			((Control)this).Background = (Brush)(object)val;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void wVnqpFUWFZ(AGV.Paths.Path P_0, bool P_1 = false)
	{
		List<MapObjectBase> list = new List<MapObjectBase>();
		int freeId = map.Layers[LayerName.路径].GetFreeId<AGVPath>();
		AGVPath aGVPath = new AGVPath();
		ObservableCollection<AGVPathItem> observableCollection = new ObservableCollection<AGVPathItem>();
		foreach (PathSegment pathSegment in P_0.PathSegments)
		{
			observableCollection.Add(new AGVPathItem(pathSegment.X, pathSegment.Y, pathSegment.R));
		}
		aGVPath.CreateModel(freeId++, P_0.Forward, observableCollection, map.Layers[LayerName.路径]);
		aGVPath.Highlighted = P_1;
		aGVPath.IsSelected = true;
		list.Add(aGVPath);
		map.m_undoredoBuffer.AddCommand(new EditCommandAdd(list));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AiOqmMVovR()
	{
		bool num = App.AGV.MotionControl.Path != null && THelbiiAdi != App.AGV.MotionControl.Path;
		bool flag = App.AGV.MotionControl.hHZVQvR3oCy() != null && GJslH2wUac != App.AGV.MotionControl.hHZVQvR3oCy();
		if (num || flag)
		{
			if (THelbiiAdi != null)
			{
				map.m_undoredoBuffer.DoUndo(map);
			}
			if (GJslH2wUac != null)
			{
				map.m_undoredoBuffer.DoUndo(map);
			}
			map.m_undoredoBuffer.Clear();
			if (App.AGV.MotionControl.Path != null)
			{
				THelbiiAdi = App.AGV.MotionControl.Path;
				wVnqpFUWFZ(THelbiiAdi);
			}
			if (App.AGV.MotionControl.hHZVQvR3oCy() != null)
			{
				GJslH2wUac = App.AGV.MotionControl.hHZVQvR3oCy();
				wVnqpFUWFZ(GJslH2wUac, _0020: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetLanguage(int language)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void fC3qQlOXpA(object P_0, EventArgs P_1)
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)this).DataContext is IoViewModel ioViewModel)
		{
			ioViewModel.District = App.AGV.PostureAnalyser.District;
		}
		(((FrameworkElement)odometerControl).DataContext as IoViewModel)?.Refresh();
		R3llNhwQwY.Refresh();
		((ContentControl)itemVelocity).Content = Math.Abs(App.AGV.kpDb49tlZJ().Velocity) + "m/s";
		((ContentControl)itemPosture).Content = App.AGV.kpDb49tlZJ().Posture.ToString();
		((ContentControl)itemArmPosture).Content = App.AGV.kpDb49tlZJ().ArmPosture.ToString();
		((ContentControl)lbTime).Content = DateTime.Now.ToString("HH:mm:ss");
		ucBattery.BatteryEnergyPercentage = lPklR245NW.BatteryPercentage;
		Point position = App.AGV.kpDb49tlZJ().ArmPosture.GetPosition();
		map.MoveWorldPtToScreenCenter(new Point(position.X, position.Y));
		if (map.Layers[LayerName.叉车模型].MapObjects.FirstOrDefault() is AGVModel aGVModel)
		{
			aGVModel.Position = new MapPoint(position.X, position.Y);
			aGVModel.Angle = App.AGV.kpDb49tlZJ().ArmPosture.Theata;
		}
		z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y = App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx() ?? App.AGV.Y40bt9954L();
		if (z3BhX8A7cWWMh32cd5Y != null && z3BhX8A7cWWMh32cd5Y is OJ7UTQAdFESyZ2y2uSi)
		{
			AiOqmMVovR();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Pt2qGT0KAa(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass20_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		uVql8n19NE.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (srXler9FhO != null && srXler9FhO.JaEzBjrb4p() != 0 && srXler9FhO.OZIzR0hZuK())
		{
			EGFqM5SQmx();
		}
		if (EJcltg8Go0 != null)
		{
			EJcltg8Go0();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool HN8qvtaRnM(string P_0, string P_1)
	{
		if (srXler9FhO != null && srXler9FhO.JaEzBjrb4p() == (vYPrTqcMxDSF8G8L16)0 && srXler9FhO.Login(P_0, P_1))
		{
			EGFqM5SQmx();
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void EGFqM5SQmx()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (srXler9FhO == null)
		{
			return;
		}
		if (srXler9FhO.JaEzBjrb4p() == vYPrTqcMxDSF8G8L16.Admin)
		{
			VMNqsZyvCq();
			return;
		}
		TabItem obj = tabItemSenserSettings;
		TabItem obj2 = tabItemTaskSettings;
		Visibility visibility = (Visibility)2;
		((UIElement)obj2).Visibility = (Visibility)2;
		((UIElement)obj).Visibility = visibility;
		((UIElement)tabItemSeniorSettings).Visibility = (Visibility)0;
		if (tabItemSenserSettings.IsSelected || tabItemTaskSettings.IsSelected)
		{
			tabItemVelocity.IsSelected = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VMNqsZyvCq()
	{
		if (Predefine.MoseQkpfFD().ShowSensorTab)
		{
			((UIElement)tabItemSenserSettings).Visibility = (Visibility)0;
		}
		((UIElement)tabItemTaskSettings).Visibility = (Visibility)0;
		((UIElement)tabItemSeniorSettings).Visibility = (Visibility)2;
		if (tabItemSeniorSettings.IsSelected)
		{
			tabItemTaskSettings.IsSelected = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void SIwq1I44js(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GdfqEpe4i3(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GhEqC5fOLX(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ny8quQ92Dn(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void m1hqcNueOb(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void w3bqKMfE0W(object P_0, RoutedEventArgs P_1)
	{
		MultilingualHelper.CreateInstance().DynamicSwitchingLanguage(Language.Chinese);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void nOIqV4tnWC(object P_0, RoutedEventArgs P_1)
	{
		MultilingualHelper.CreateInstance().DynamicSwitchingLanguage(Language.English);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CTMqSW7otJ(object P_0, RoutedEventArgs P_1)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass31_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		uVql8n19NE.VhwtkQJJgi("SettingControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		map.MoveMode = true;
		map.ZoomIn(Mouse.GetPosition((IInputElement)(object)map.canvas));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KipqFXTpom(object P_0, RoutedEventArgs P_1)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass32_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		uVql8n19NE.VhwtkQJJgi("SettingControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		map.MoveMode = true;
		map.ZoomOut(Mouse.GetPosition((IInputElement)(object)map.canvas));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void YDAqnsOLHy(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass33_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		uVql8n19NE.VhwtkQJJgi("SettingControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		map.MoveMode = true;
		map.TranslateViewDown();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void n4rq7Fi3ei(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass34_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		uVql8n19NE.VhwtkQJJgi("SettingControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		map.MoveMode = true;
		map.TranslateViewUp();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Kg4qZEfSKw(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass35_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		uVql8n19NE.VhwtkQJJgi("SettingControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		map.MoveMode = true;
		map.TranslateViewRight();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void dEdqdkwaf4(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass36_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass36_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		uVql8n19NE.VhwtkQJJgi("SettingControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		map.MoveMode = true;
		map.TranslateViewLeft();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VK7qIZvfXA(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass37_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		uVql8n19NE.VhwtkQJJgi("SettingControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		map.MoveMode = false;
		fC3qQlOXpA(this, null);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void IP8qzpbP0i(bool P_0)
	{
		((UIElement)velocitySetting.btnSetting).Visibility = (Visibility)((!P_0) ? 2 : 0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Q6clTBM0Vs(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void JeQlUrV9X5(object P_0, SelectionChangedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass40_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass40_0();
		CS_0024_003C_003E8__locals4.e = P_1;
		if (CS_0024_003C_003E8__locals4.e.RemovedItems.Count <= 0 || CS_0024_003C_003E8__locals4.e.AddedItems.Count <= 0)
		{
			return;
		}
		uVql8n19NE.VhwtkQJJgi("SettingControl", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object? obj = CS_0024_003C_003E8__locals4.e.AddedItems[0];
			TabItem val = (TabItem)((obj is TabItem) ? obj : null);
			return (val != null) ? ((HeaderedContentControl)val).Header.ToString() : "";
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!r0Xljq0lQS)
		{
			r0Xljq0lQS = true;
			Uri uri = new Uri("/AGV;component/ui/controls/settingcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate og9lAYF3Vk(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected O, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected O, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected O, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected O, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected O, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected O, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected O, but got Unknown
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected O, but got Unknown
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected O, but got Unknown
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Expected O, but got Unknown
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Expected O, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			lbTime = (Label)target;
			break;
		case 2:
			ucBattery = (BatteryDisplayControl)target;
			break;
		case 3:
			tabControl = (TabControl)target;
			((Selector)tabControl).SelectionChanged += new SelectionChangedEventHandler(JeQlUrV9X5);
			break;
		case 4:
			tabItemVelocity = (TabItem)target;
			break;
		case 5:
			velocitySetting = (VelocitySettingControl)target;
			break;
		case 6:
			odometerControl = (OdometerControl)target;
			break;
		case 7:
			statusControl = (StatusControl)target;
			break;
		case 8:
			row_btn = (RowDefinition)target;
			break;
		case 9:
			row_map = (RowDefinition)target;
			break;
		case 10:
			map = (Map)target;
			((UIElement)map).MouseLeftButtonUp += new MouseButtonEventHandler(SIwq1I44js);
			((UIElement)map).MouseLeftButtonDown += new MouseButtonEventHandler(GdfqEpe4i3);
			((UIElement)map).MouseMove += new MouseEventHandler(GhEqC5fOLX);
			((UIElement)map).PreviewKeyDown += new KeyEventHandler(ny8quQ92Dn);
			((UIElement)map).PreviewMouseRightButtonDown += new MouseButtonEventHandler(m1hqcNueOb);
			((FrameworkElement)map).Loaded += new RoutedEventHandler(Q6clTBM0Vs);
			break;
		case 11:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(KipqFXTpom);
			break;
		case 12:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(CTMqSW7otJ);
			break;
		case 13:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(YDAqnsOLHy);
			break;
		case 14:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(n4rq7Fi3ei);
			break;
		case 15:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Kg4qZEfSKw);
			break;
		case 16:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(dEdqdkwaf4);
			break;
		case 17:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(VK7qIZvfXA);
			break;
		case 18:
			operationHideShow = (CheckBox)target;
			break;
		case 19:
			informationHideShow = (CheckBox)target;
			break;
		case 20:
			information = (Grid)target;
			break;
		case 21:
			itemPosture = (Label)target;
			break;
		case 22:
			itemArmPosture = (Label)target;
			break;
		case 23:
			itemVelocity = (Label)target;
			break;
		case 24:
			tabItemSenserSettings = (TabItem)target;
			break;
		case 25:
			sensorcontrol = (SensorControl)target;
			break;
		case 26:
			tabItemTaskSettings = (TabItem)target;
			break;
		case 27:
			tabItemBreaks = (TabItem)target;
			break;
		case 28:
			tabItemSeniorSettings = (TabItem)target;
			break;
		case 29:
			loginControl = (LoginControl)target;
			break;
		case 30:
			btnReturn = (Button)target;
			((ButtonBase)btnReturn).Click += new RoutedEventHandler(Pt2qGT0KAa);
			break;
		default:
			r0Xljq0lQS = true;
			break;
		}
	}
}
