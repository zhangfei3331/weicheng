using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using AGV.Breakdowns;
using AGV.Diagnosis;
using AGV.Multilingual;
using AGV.RunStatus;
using AGV.Sensor;
using AGV.Task;
using AGV.UI.Controls;
using CircularGauge;
using WfmIcDAvM3qwsSLkFJK;
using hNVhfoNY7cpAMwaF6Si;
using log4net;
using qTUR0vAZBCpqMbKDM97;

namespace AGV.UI.Windows;

public class UserWindow : Window, IComponentConnector
{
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
		internal string _003CbtnPrepare_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass21_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnManual_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass23_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnAdjust_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass24_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnHalt_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass25_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnCancel_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass27_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnPause_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass28_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnRecover_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass29_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnSetting_Click_003Eb__0()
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
		internal string _003ClabelStatus_MouseDoubleClick_003Eb__0()
		{
			object obj = sender;
			Label val = (Label)((obj is Label) ? obj : null);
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
		internal string _003CbtnMute_Click_003Eb__0()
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
		internal string _003CbtnComplete_Click_003Eb__0()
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
		internal string _003CbtnUnlock_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass38_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnEn_Click_003Eb__0()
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
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass39_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnCh_Click_003Eb__0()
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
		public object sender;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass40_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CbtnTC_Click_003Eb__0()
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

	private LoggerHelper SrLkMtBExK;

	private DispatcherTimer mWtks2DSsf;

	private SwitchSencer sbSk1bts38;

	private SettingControl jgMkETfGbo;

	private IBatteryManager XE8kCS1vcr;

	private ImageBrush Ym6kumtpTh;

	private ImageBrush X4KkcBdO8n;

	private ImageBrush UnXkKOKTSE;

	private ImageBrush BtakV4Z8HB;

	private ImageBrush fKekSkBHC0;

	private ImageBrush WPakFBMOC2;

	private ImageBrush V28knW6hRr;

	private ImageBrush TrPk7LUNCj;

	private ImageBrush aJXkZ1hk2b;

	internal UserWindow mainWindow;

	internal Grid gridSettings;

	internal Grid gridMain;

	internal Label labelTime;

	internal Label labelWifi;

	internal Grid gridStatus;

	internal Label labelStatus;

	internal BatteryDisplayControl ucBattery;

	internal StackPanel lingBtn;

	internal Button btnTC;

	internal Button btnEn;

	internal Button btnCh;

	internal Rectangle rectLoad;

	internal TextBox txtInfo;

	internal CircularGaugeControl gaugeSteering;

	internal CircularGaugeControl gaugeVelocity;

	internal Label labelLocation;

	internal Label labelDirection;

	internal StackPanel stackPanelBottom;

	internal Button btnPrepare;

	internal Button btnManual;

	internal Button btnAdjust;

	internal Button btnMute;

	internal Button btnUnlock;

	internal Button btnCancel;

	internal Button btnPause;

	internal Button btnRecover;

	internal Button btnComplete;

	internal Button btnHalt;

	internal Button btnSetting;

	private bool LXxkdlnpto;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public UserWindow()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		SrLkMtBExK = new LoggerHelper();
		mWtks2DSsf = new DispatcherTimer();
		((Window)this)._002Ector();
		InitializeComponent();
		((Window)this).WindowStyle = (WindowStyle)0;
		((Window)this).WindowState = (WindowState)2;
		XE8kCS1vcr = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IBatteryManager>().First();
		sbSk1bts38 = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private bool a08kGVfg0h()
	{
		return AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First().MaintenanceMode;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void h8pkl6a8fE(object P_0, RoutedEventArgs P_1)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected O, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		jgMkETfGbo = new SettingControl();
		jgMkETfGbo.ReturnButtonClicked += ylRkoEnjSP;
		((Panel)gridSettings).Children.Add((UIElement)(object)jgMkETfGbo);
		gaugeSteering.CurrentValue = 0.0;
		mWtks2DSsf.Interval = TimeSpan.FromSeconds(0.1);
		mWtks2DSsf.Tick += cYrk56d7qA;
		mWtks2DSsf.Start();
		UnXkKOKTSE = new ImageBrush();
		UnXkKOKTSE.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Images/YellowStatus.png"));
		Ym6kumtpTh = new ImageBrush();
		Ym6kumtpTh.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Images/GreenStatus.png"));
		X4KkcBdO8n = new ImageBrush();
		X4KkcBdO8n.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Images/RedStatus.png"));
		BtakV4Z8HB = new ImageBrush();
		BtakV4Z8HB.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Images/Manul.png"));
		fKekSkBHC0 = new ImageBrush();
		fKekSkBHC0.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Images/Auto.png"));
		WPakFBMOC2 = new ImageBrush();
		WPakFBMOC2.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Images/Mute.png"));
		V28knW6hRr = new ImageBrush();
		V28knW6hRr.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Images/Sound.png"));
		TrPk7LUNCj = new ImageBrush();
		TrPk7LUNCj.ImageSource = (ImageSource)new BitmapImage(new Uri("pack://application:,,,/Images/ling.png"));
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image/main.jpg");
		if (File.Exists(text))
		{
			Uri uri = new Uri(text, UriKind.Relative);
			aJXkZ1hk2b = new ImageBrush();
			aJXkZ1hk2b.ImageSource = (ImageSource)new BitmapImage(uri);
			((Panel)gridMain).Background = (Brush)(object)aJXkZ1hk2b;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void cYrk56d7qA(object P_0, EventArgs P_1)
	{
		QQ2kJFZfdS();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void QQ2kJFZfdS()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Expected O, but got Unknown
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Expected O, but got Unknown
		MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
		switch ((Language)MultilingualHelper.CurrentLanguage)
		{
		case Language.Chinese:
			((Control)btnCh).Background = (Brush)(object)TrPk7LUNCj;
			((Control)btnEn).Foreground = (Brush)new SolidColorBrush(Colors.White);
			((Control)btnEn).Background = null;
			((Control)btnCh).Foreground = (Brush)new SolidColorBrush(Colors.Black);
			((Control)btnTC).Background = null;
			((Control)btnTC).Foreground = (Brush)new SolidColorBrush(Colors.White);
			break;
		case Language.English:
			((Control)btnEn).Background = (Brush)(object)TrPk7LUNCj;
			((Control)btnEn).Foreground = (Brush)new SolidColorBrush(Colors.Black);
			((Control)btnCh).Background = null;
			((Control)btnCh).Foreground = (Brush)new SolidColorBrush(Colors.White);
			((Control)btnTC).Background = null;
			((Control)btnTC).Foreground = (Brush)new SolidColorBrush(Colors.White);
			break;
		case Language.TC:
			((Control)btnTC).Background = (Brush)(object)TrPk7LUNCj;
			((Control)btnTC).Foreground = (Brush)new SolidColorBrush(Colors.White);
			((Control)btnEn).Background = null;
			((Control)btnCh).Foreground = (Brush)new SolidColorBrush(Colors.Black);
			((Control)btnCh).Background = null;
			((Control)btnCh).Foreground = (Brush)new SolidColorBrush(Colors.White);
			break;
		default:
			((Control)btnCh).Background = (Brush)(object)TrPk7LUNCj;
			((Control)btnEn).Foreground = (Brush)new SolidColorBrush(Colors.White);
			((Control)btnEn).Background = null;
			((Control)btnCh).Foreground = (Brush)new SolidColorBrush(Colors.Black);
			((Control)btnTC).Background = null;
			((Control)btnTC).Foreground = (Brush)new SolidColorBrush(Colors.White);
			break;
		}
		((ContentControl)labelTime).Content = DateTime.Now.ToString("HH:mm:ss");
		((ContentControl)labelLocation).Content = multilingualHelper.GetLanguageValueByKey("Position") + App.AGV.PostureAnalyser.Posture.GetPosition().ToString("F1");
		((ContentControl)labelDirection).Content = multilingualHelper.GetLanguageValueByKey("YawAngle:") + (App.AGV.PostureAnalyser.ArmPosture.Theata * 180.0 / Math.PI).ToString("F1") + "°";
		gaugeSteering.CurrentValue = App.AGV.kpDb49tlZJ().SteeringAngle * 180.0 / Math.PI;
		gaugeVelocity.CurrentValue = Math.Abs(App.AGV.kpDb49tlZJ().Velocity);
		RunStatusBase runStatusBase = App.AGV.KNRbkBLh4g() as RunStatusBase;
		((ContentControl)labelStatus).Content = multilingualHelper.GetLanguageValueByKey(runStatusBase.Description);
		Visibility val = (Visibility)2;
		val = (Visibility)0;
		if (runStatusBase.RunStatusType == RunStatusType.Breakdown)
		{
			((Panel)gridStatus).Background = (Brush)(object)X4KkcBdO8n;
		}
		else if (runStatusBase.ErrorLevel > 2)
		{
			((Panel)gridStatus).Background = (Brush)(object)X4KkcBdO8n;
		}
		else if (runStatusBase.ErrorLevel == 2)
		{
			((Panel)gridStatus).Background = (Brush)(object)UnXkKOKTSE;
		}
		else
		{
			((Panel)gridStatus).Background = (Brush)(object)Ym6kumtpTh;
		}
		((UIElement)txtInfo).Visibility = val;
		Label obj = labelLocation;
		Label obj2 = labelDirection;
		Visibility visibility = (Visibility)0;
		((UIElement)obj2).Visibility = (Visibility)0;
		((UIElement)obj).Visibility = visibility;
		((Control)btnMute).Background = (Brush)(object)(App.AGV.Mute ? V28knW6hRr : WPakFBMOC2);
		((Control)btnManual).Background = (Brush)(object)BtakV4Z8HB;
		((UIElement)btnMute).Visibility = (Visibility)0;
		((UIElement)btnSetting).Visibility = (Visibility)0;
		((UIElement)btnHalt).Visibility = (Visibility)0;
		((UIElement)btnPrepare).Visibility = (Visibility)2;
		((UIElement)btnComplete).Visibility = (Visibility)2;
		((UIElement)btnUnlock).Visibility = (Visibility)2;
		((UIElement)btnManual).Visibility = (Visibility)2;
		((UIElement)btnAdjust).Visibility = (Visibility)2;
		((UIElement)btnRecover).Visibility = (Visibility)2;
		((UIElement)btnCancel).Visibility = (Visibility)2;
		((UIElement)btnPause).Visibility = (Visibility)2;
		((ContentControl)btnAdjust).Content = multilingualHelper.GetLanguageValueByKey("Calib");
		((ContentControl)btnUnlock).Content = multilingualHelper.GetLanguageValueByKey("DisableLaser");
		if (runStatusBase is MaintenanceStatus)
		{
			jgMkETfGbo.IP8qzpbP0i(_0020: false);
		}
		switch (runStatusBase.RunStatusType)
		{
		case RunStatusType.Prepare:
			((UIElement)btnPrepare).Visibility = (Visibility)0;
			break;
		case RunStatusType.StandBy:
			if ((runStatusBase as StandByStatus).Og3avnkalv())
			{
				((UIElement)btnManual).Visibility = (Visibility)2;
			}
			else
			{
				((UIElement)btnManual).Visibility = (Visibility)((!Predefine.MoseQkpfFD().ShowManualBtn || a08kGVfg0h()) ? 2 : 0);
			}
			((UIElement)btnAdjust).Visibility = (Visibility)0;
			((ContentControl)btnManual).Content = multilingualHelper.GetLanguageValueByKey("Manual");
			break;
		case RunStatusType.Manual:
		{
			if (runStatusBase is MaintenanceStatus)
			{
				jgMkETfGbo.IP8qzpbP0i(_0020: true);
				((UIElement)btnManual).Visibility = (Visibility)((!Predefine.MoseQkpfFD().ShowManualBtn || a08kGVfg0h()) ? 2 : 0);
				((ContentControl)btnManual).Content = multilingualHelper.GetLanguageValueByKey("Auto");
				((Control)btnManual).Background = (Brush)(object)fKekSkBHC0;
			}
			((UIElement)btnAdjust).Visibility = (Visibility)0;
			z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y2 = App.AGV.Y40bt9954L();
			if (z3BhX8A7cWWMh32cd5Y2 != null && z3BhX8A7cWWMh32cd5Y2 is mMeSPIAGgAdVvTNGqZO)
			{
				((UIElement)btnComplete).Visibility = (Visibility)0;
			}
			((UIElement)btnUnlock).Visibility = (Visibility)0;
			break;
		}
		case RunStatusType.Auto:
		{
			((ContentControl)btnManual).Content = multilingualHelper.GetLanguageValueByKey("Manual");
			((UIElement)btnManual).Visibility = (Visibility)((!Predefine.MoseQkpfFD().ShowManualBtn) ? 2 : 0);
			z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y3 = App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx();
			if (z3BhX8A7cWWMh32cd5Y3 != null)
			{
				((UIElement)btnCancel).Visibility = (Visibility)0;
				((ContentControl)btnCancel).Content = multilingualHelper.GetLanguageValueByKey("Cancel");
				bool flag = z3BhX8A7cWWMh32cd5Y3.lr9VVvbDeWl() == TaskStatus.Suspended;
				((UIElement)btnPause).Visibility = (Visibility)((!Predefine.MoseQkpfFD().ShowContinueBtn) ? 2 : 0);
				((ContentControl)btnPause).Content = (flag ? multilingualHelper.GetLanguageValueByKey("Start") : multilingualHelper.GetLanguageValueByKey("Pause"));
				string uriString = (flag ? "pack://application:,,,/Images/Auto.png" : "pack://application:,,,/Images/Pause.png");
				ImageBrush val2 = new ImageBrush();
				val2.ImageSource = (ImageSource)new BitmapImage(new Uri(uriString));
				((Control)btnPause).Background = (Brush)(object)val2;
				if (z3BhX8A7cWWMh32cd5Y3.lr9VVvbDeWl() == TaskStatus.Suspended || z3BhX8A7cWWMh32cd5Y3.lr9VVvbDeWl() == TaskStatus.Transacting)
				{
					((UIElement)btnPause).Visibility = (Visibility)((!Predefine.MoseQkpfFD().ShowContinueBtn) ? 2 : 0);
				}
				else
				{
					((UIElement)btnPause).Visibility = (Visibility)2;
				}
			}
			else
			{
				((UIElement)btnCancel).Visibility = (Visibility)0;
				((UIElement)btnPause).Visibility = (Visibility)((!Predefine.MoseQkpfFD().ShowContinueBtn) ? 2 : 0);
			}
			((UIElement)btnUnlock).Visibility = (Visibility)0;
			break;
		}
		case RunStatusType.Breakdown:
		{
			z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y = App.AGV.MJWbihxvDx();
			if (z3BhX8A7cWWMh32cd5Y != null)
			{
				((UIElement)btnCancel).Visibility = (Visibility)0;
				((ContentControl)btnCancel).Content = multilingualHelper.GetLanguageValueByKey("Cancel");
			}
			if (z3BhX8A7cWWMh32cd5Y != null && z3BhX8A7cWWMh32cd5Y is mMeSPIAGgAdVvTNGqZO)
			{
				((UIElement)btnComplete).Visibility = (Visibility)0;
			}
			((UIElement)btnAdjust).Visibility = (Visibility)0;
			((UIElement)btnRecover).Visibility = (Visibility)((!Predefine.MoseQkpfFD().ShowResetBtn) ? 2 : 0);
			((UIElement)btnManual).Visibility = (Visibility)((!Predefine.MoseQkpfFD().ShowManualBtn) ? 2 : 0);
			((ContentControl)btnManual).Content = multilingualHelper.GetLanguageValueByKey("Manual");
			break;
		}
		}
		j9gk4fHD7o();
		txtInfo.Text = runStatusBase.Information;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void nP6k2HrjM6(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass20_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (App.AGV.KNRbkBLh4g() is PrepareStatus prepareStatus)
		{
			prepareStatus.Confirm();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KoskPjy5Dt(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass21_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass21_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		YSbkD4y04i("btnManual_Click");
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (!((App.AGV.KNRbkBLh4g() as RunStatusBase) is MaintenanceStatus))
		{
			MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
			UnlockWindow unlockWindow = new UnlockWindow();
			unlockWindow.textBox.Text = multilingualHelper.GetLanguageValueByKey("请输入密码");
			if (((Window)unlockWindow).ShowDialog() == true)
			{
				jgMkETfGbo.IP8qzpbP0i(_0020: true);
				vQEk9d3a6y();
			}
		}
		else
		{
			jgMkETfGbo.IP8qzpbP0i(_0020: false);
			vQEk9d3a6y();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void vQEk9d3a6y()
	{
		if (App.AGV.KNRbkBLh4g() is MaintenanceStatus maintenanceStatus)
		{
			maintenanceStatus.Complete();
			return;
		}
		((ContentControl)btnManual).Content = MultilingualHelper.CreateInstance().GetLanguageValueByKey("Manual");
		RunStatusCenter.Center.UlrahpiylY(RunStatusType.Manual);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GBWkXJgvP9(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass23_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
		ConfirmWindow confirmWindow = new ConfirmWindow();
		confirmWindow.textBox.Text = multilingualHelper.GetLanguageValueByKey("是否确认校准？");
		if (((Window)confirmWindow).ShowDialog() == true)
		{
			App.AGV.PostureAnalyser.Reset();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void mODk6jjt5R(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass24_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
		ConfirmWindow confirmWindow = new ConfirmWindow();
		confirmWindow.textBox.Text = multilingualHelper.GetLanguageValueByKey("是否确认关机？");
		if (((Window)confirmWindow).ShowDialog() == true)
		{
			RunStatusCenter.Center.Halt = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void lerkLk6v9o(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (!((App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx()) is TaskBase taskBase))
		{
			return;
		}
		if (taskBase.Cancelable)
		{
			taskBase.Cancel();
			return;
		}
		MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
		ConfirmWindow confirmWindow = new ConfirmWindow();
		confirmWindow.textBox.Text = multilingualHelper.GetLanguageValueByKey("该任务不可取消,您是否要强制取消");
		if (((Window)confirmWindow).ShowDialog() == true)
		{
			taskBase.Cancel();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnClosing(CancelEventArgs e)
	{
		e.Cancel = true;
		MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
		ConfirmWindow confirmWindow = new ConfirmWindow();
		confirmWindow.textBox.Text = multilingualHelper.GetLanguageValueByKey("是否确认关机？");
		if (((Window)confirmWindow).ShowDialog() == true)
		{
			RunStatusCenter.Center.Halt = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void f7Pkx9qhM7(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass27_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass27_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (App.AGV.KNRbkBLh4g() is AutoStatus autoStatus)
		{
			if (((ContentControl)btnPause).Content.ToString() == MultilingualHelper.CreateInstance().GetLanguageValueByKey("Pause"))
			{
				autoStatus.Pause();
			}
			else
			{
				autoStatus.Bmta5lEmlc();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void JBZk0CTELw(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass28_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass28_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		Diagnoser.Reset();
		BreakdownManager.LalQzPqFBI().Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zGXkrt3RIw(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass29_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		((UIElement)gridSettings).Visibility = (Visibility)0;
		((UIElement)gridMain).Visibility = (Visibility)2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ylRkoEnjSP()
	{
		((UIElement)gridMain).Visibility = (Visibility)0;
		((UIElement)gridSettings).Visibility = (Visibility)2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void YSbkD4y04i(string P_0)
	{
		ILog logger = LogManager.GetLogger("AGV");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void j9gk4fHD7o()
	{
		switch (App.AGV.KNRbkBLh4g().RunStatusType)
		{
		case RunStatusType.StandBy:
		case RunStatusType.Auto:
		case RunStatusType.Manual:
		case RunStatusType.Breakdown:
			((UIElement)ucBattery).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)ucBattery).Visibility = (Visibility)1;
			break;
		}
		ucBattery.BatteryEnergyPercentage = XE8kCS1vcr.BatteryPercentage;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WSbkh1fnpb(object P_0, MouseButtonEventArgs P_1)
	{
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass33_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Label val = (Label)((obj is Label) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		((Window)this).WindowState = (WindowState)1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void LH1kWGd18s(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass34_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		App.AGV.Mute = !App.AGV.Mute;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VHdkYkZED1(object P_0, RoutedEventArgs P_1)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass35_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (App.AGV.KNRbkBLh4g().RunStatusType == RunStatusType.Breakdown)
		{
			if (!(App.AGV.MJWbihxvDx() is mMeSPIAGgAdVvTNGqZO mMeSPIAGgAdVvTNGqZO))
			{
				return;
			}
			MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
			ConfirmWindow confirmWindow = new ConfirmWindow();
			confirmWindow.textBox.Text = multilingualHelper.GetLanguageValueByKey("是否确认手动完成？");
			if (((Window)confirmWindow).ShowDialog() == true)
			{
				if (mMeSPIAGgAdVvTNGqZO.PsZVVQZZN6Z(out var text))
				{
					MessageBox.Show(multilingualHelper.GetLanguageValueByKey("任务手动完成成功"), multilingualHelper.GetLanguageValueByKey("WarmPrompt"));
				}
				else
				{
					MessageBox.Show(text, multilingualHelper.GetLanguageValueByKey("WarmPrompt"));
				}
			}
		}
		else
		{
			if (App.AGV.KNRbkBLh4g().RunStatusType != RunStatusType.Manual || !(App.AGV.Y40bt9954L() is mMeSPIAGgAdVvTNGqZO mMeSPIAGgAdVvTNGqZO2))
			{
				return;
			}
			MultilingualHelper multilingualHelper2 = MultilingualHelper.CreateInstance();
			ConfirmWindow confirmWindow2 = new ConfirmWindow();
			confirmWindow2.textBox.Text = multilingualHelper2.GetLanguageValueByKey("是否确认手动完成？");
			if (((Window)confirmWindow2).ShowDialog() == true)
			{
				if (mMeSPIAGgAdVvTNGqZO2.PsZVVQZZN6Z(out var text2))
				{
					MessageBox.Show(multilingualHelper2.GetLanguageValueByKey("任务手动完成成功"), multilingualHelper2.GetLanguageValueByKey("WarmPrompt"));
				}
				else
				{
					MessageBox.Show(text2, multilingualHelper2.GetLanguageValueByKey("WarmPrompt"));
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void nZqkgHEamm(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass36_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass36_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
		if (LaserHelper.xDt8x41b1j())
		{
			LaserHelper.x5T80p476P(_0020: false);
		}
		else if (((Window)new UnlockWindow()).ShowDialog() == true)
		{
			LaserHelper.x5T80p476P(_0020: true);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void EGKkfMu8O8(object P_0, MouseEventArgs P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		new BitmapImage();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void viTkaU6grQ(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass38_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		MultilingualHelper.CreateInstance().DynamicSwitchingLanguage(Language.English);
		jgMkETfGbo.SetLanguage(1);
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void iFdkpvilGm(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass39_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		MultilingualHelper.CreateInstance().DynamicSwitchingLanguage(Language.Chinese);
		jgMkETfGbo.SetLanguage(0);
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void etWkmNtkNo(object P_0, RoutedEventArgs P_1)
	{
		_003C_003Ec__DisplayClass40_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass40_0();
		CS_0024_003C_003E8__locals2.sender = P_0;
		MultilingualHelper.CreateInstance().DynamicSwitchingLanguage(Language.TC);
		jgMkETfGbo.SetLanguage(2);
		SrLkMtBExK.VhwtkQJJgi(((FrameworkElement)this).Name.ToString(), [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			object obj = CS_0024_003C_003E8__locals2.sender;
			Button val = (Button)((obj is Button) ? obj : null);
			return (val != null) ? ((ContentControl)val).Content.ToString() : "";
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!LXxkdlnpto)
		{
			LXxkdlnpto = true;
			Uri uri = new Uri("/AGV;component/ui/windows/userwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate X9kkQf6V5P(Type P_0, string P_1)
	{
		return Delegate.CreateDelegate(P_0, this, P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected O, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected O, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected O, but got Unknown
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected O, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected O, but got Unknown
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Expected O, but got Unknown
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Expected O, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Expected O, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Expected O, but got Unknown
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Expected O, but got Unknown
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected O, but got Unknown
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Expected O, but got Unknown
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Expected O, but got Unknown
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected O, but got Unknown
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Expected O, but got Unknown
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			mainWindow = (UserWindow)target;
			((FrameworkElement)mainWindow).Loaded += new RoutedEventHandler(h8pkl6a8fE);
			break;
		case 2:
			gridSettings = (Grid)target;
			break;
		case 3:
			gridMain = (Grid)target;
			break;
		case 4:
			labelTime = (Label)target;
			break;
		case 5:
			labelWifi = (Label)target;
			break;
		case 6:
			gridStatus = (Grid)target;
			break;
		case 7:
			labelStatus = (Label)target;
			((Control)labelStatus).MouseDoubleClick += new MouseButtonEventHandler(WSbkh1fnpb);
			break;
		case 8:
			ucBattery = (BatteryDisplayControl)target;
			break;
		case 9:
			lingBtn = (StackPanel)target;
			break;
		case 10:
			btnTC = (Button)target;
			((ButtonBase)btnTC).Click += new RoutedEventHandler(etWkmNtkNo);
			break;
		case 11:
			btnEn = (Button)target;
			((ButtonBase)btnEn).Click += new RoutedEventHandler(viTkaU6grQ);
			break;
		case 12:
			btnCh = (Button)target;
			((ButtonBase)btnCh).Click += new RoutedEventHandler(iFdkpvilGm);
			break;
		case 13:
			rectLoad = (Rectangle)target;
			break;
		case 14:
			txtInfo = (TextBox)target;
			break;
		case 15:
			gaugeSteering = (CircularGaugeControl)target;
			break;
		case 16:
			gaugeVelocity = (CircularGaugeControl)target;
			break;
		case 17:
			labelLocation = (Label)target;
			break;
		case 18:
			labelDirection = (Label)target;
			break;
		case 19:
			stackPanelBottom = (StackPanel)target;
			break;
		case 20:
			btnPrepare = (Button)target;
			((ButtonBase)btnPrepare).Click += new RoutedEventHandler(nP6k2HrjM6);
			break;
		case 21:
			btnManual = (Button)target;
			((ButtonBase)btnManual).Click += new RoutedEventHandler(KoskPjy5Dt);
			break;
		case 22:
			btnAdjust = (Button)target;
			((ButtonBase)btnAdjust).Click += new RoutedEventHandler(GBWkXJgvP9);
			break;
		case 23:
			btnMute = (Button)target;
			((ButtonBase)btnMute).Click += new RoutedEventHandler(LH1kWGd18s);
			break;
		case 24:
			btnUnlock = (Button)target;
			((ButtonBase)btnUnlock).Click += new RoutedEventHandler(nZqkgHEamm);
			break;
		case 25:
			btnCancel = (Button)target;
			((ButtonBase)btnCancel).Click += new RoutedEventHandler(lerkLk6v9o);
			break;
		case 26:
			btnPause = (Button)target;
			((ButtonBase)btnPause).Click += new RoutedEventHandler(f7Pkx9qhM7);
			break;
		case 27:
			btnRecover = (Button)target;
			((ButtonBase)btnRecover).Click += new RoutedEventHandler(JBZk0CTELw);
			break;
		case 28:
			btnComplete = (Button)target;
			((ButtonBase)btnComplete).Click += new RoutedEventHandler(VHdkYkZED1);
			break;
		case 29:
			btnHalt = (Button)target;
			((ButtonBase)btnHalt).Click += new RoutedEventHandler(mODk6jjt5R);
			break;
		case 30:
			btnSetting = (Button)target;
			((ButtonBase)btnSetting).Click += new RoutedEventHandler(zGXkrt3RIw);
			break;
		default:
			LXxkdlnpto = true;
			break;
		}
	}
}
