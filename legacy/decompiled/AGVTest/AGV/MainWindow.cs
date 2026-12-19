using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using AGV.Actuator;
using AGV.Data;
using AGV.Messages;
using AGV.OutputControl;
using AGV.PrepareStatusTransactor;
using AGV.Properties;
using AGV.SencerControl;
using AGV.Sensor;
using AGV.i18n;
using ExdH0YjEWlhtWMuY6m;
using agv_fx4._5.AGVTest;
using vAk7cb43VCGerOGD7K;

namespace AGV;

public class MainWindow : Window, IComponentConnector
{
	private AGV.PrepareStatusTransactor.PrepareStatusTransactor YdVMm2j8jo;

	private AGVMessageHelper apVMNjwS1F;

	private Thread PTWMEG2Hbf;

	private List<OutputCode> EEoMP7SgNW;

	private IOutputControl J6jMFRexdH;

	private ISencerControl MYEMfWlhtW;

	private DispatcherTimer buYMh6mbpt;

	private List<ILoopTransactor> E6IMCpsR3t;

	private ManualDataLogger O06MwLWaFc;

	private MessageLogger BmNMDwsY6Z;

	private List<MenuItemAndLoopTransactor> NUiMorNGG0;

	private int JbXM7xQwcY;

	private bool Xg9M4iByna;

	private static Dictionary<string, string> RWJMT1ygvI;

	internal MenuItem mnuInitialize;

	internal MenuItem mnuAutoTransactor;

	internal MenuItem Cn;

	internal MenuItem En;

	internal MenuItem Tc;

	internal TextBox txtDataAdapter;

	internal Button btnOpen;

	internal GroupBox grpReceive;

	internal GroupBox grpSend;

	internal GroupBox grpStm32;

	internal ListBox lst;

	private bool aKGMAadjWa;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainWindow()
	{
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		EEoMP7SgNW = new List<OutputCode>();
		E6IMCpsR3t = new List<ILoopTransactor>();
		NUiMorNGG0 = new List<MenuItemAndLoopTransactor>();
		((Window)this)._002Ector();
		SencerManager.InitializeManager();
		agv_fx4._5.AGVTest.ActuatorManager.CF4tJmMVh();
		if (SencerManager.Aid != null && agv_fx4._5.AGVTest.ActuatorManager.EQnI7bBmP() != null)
		{
			AGVMessageHelper aGVMessageHelper = new AGVMessageHelper(SencerManager.Aid);
			aGVMessageHelper.CacheMessage = false;
			aGVMessageHelper.MessageReceived += [MethodImpl(MethodImplOptions.NoInlining)] (object sender, MessageReceivedEventArgs e) =>
			{
				SencerManager.Aid.Refresh(e.Message);
			};
			agv_fx4._5.AGVTest.ActuatorManager.EQnI7bBmP().MessageHelper = aGVMessageHelper;
		}
		InitializeComponent();
		J6jMFRexdH = OutputControlFactory.Create();
		MYEMfWlhtW = SencerControlFactory.Create(agv: false);
		((ContentControl)grpReceive).Content = MYEMfWlhtW;
		((ContentControl)grpSend).Content = J6jMFRexdH;
		O06MwLWaFc = new ManualDataLogger();
		if ((Settings.Default.ProgramType & 1) == 1)
		{
			BmNMDwsY6Z = new MessageLogger(grpStm32, lst);
		}
		foreach (ILoopTransactor item in s124T97fUBjBOCDwP8.CMvtLVxeeC())
		{
			E6IMCpsR3t.Add(item);
			MenuItemAndLoopTransactor menuItemAndLoopTransactor = new MenuItemAndLoopTransactor(item);
			NUiMorNGG0.Add(menuItemAndLoopTransactor);
			((ItemsControl)mnuAutoTransactor).Items.Add((object)menuItemAndLoopTransactor.I5Jd67BXp());
		}
		txtDataAdapter.Text = Settings.Default.DataAdapter;
		buYMh6mbpt = new DispatcherTimer();
		buYMh6mbpt.Interval = TimeSpan.FromSeconds(0.1);
		buYMh6mbpt.Tick += RNrMYdrHXy;
		buYMh6mbpt.Start();
		YdVMm2j8jo = AGV.PrepareStatusTransactor.PrepareStatusTransactor.Create(AGV.Actuator.ActuatorManager.Manager.BoardName);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void SuKzqcylQ(object P_0, RoutedEventArgs P_1)
	{
		if (apVMNjwS1F == null)
		{
			DataAdapterBase dataAdapterBase = DataAdapterBase.CreateDataAdapter(txtDataAdapter.Text);
			apVMNjwS1F = new AGVMessageHelper(dataAdapterBase, AGV.Sensor.SencerManager.Manager);
			apVMNjwS1F.qRScXBeGM(BmNMDwsY6Z);
			agv_fx4._5.AGVTest.ActuatorManager.DFM21tAlo().MessageHelper = apVMNjwS1F;
			PTWMEG2Hbf = new Thread(j1HMKRvxIc);
			PTWMEG2Hbf.Start();
			((ContentControl)btnOpen).Content = MultilingualHelper.CreateInstance().GetLanguageValueByKey("close");
		}
		else
		{
			PTWMEG2Hbf.Abort();
			((ContentControl)btnOpen).Content = MultilingualHelper.CreateInstance().GetLanguageValueByKey("open");
			apVMNjwS1F.Close();
			apVMNjwS1F = null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void j1HMKRvxIc()
	{
		AGV.Actuator.ActuatorManager.Manager.Action();
		IAGVParameter iAGVParameter = null;
		while (!Xg9M4iByna)
		{
			Message message = apVMNjwS1F.ReadMessage();
			if (message == null)
			{
				JbXM7xQwcY++;
				if (JbXM7xQwcY > 100)
				{
					AGV.Actuator.ActuatorManager.Manager.Action();
					JbXM7xQwcY = 0;
				}
				continue;
			}
			JbXM7xQwcY = 0;
			AGV.Sensor.SencerManager.Manager.Refresh(message);
			iAGVParameter = etPMM0v0vF();
			List<OutputCode> list = new List<OutputCode>();
			foreach (ILoopTransactor item in E6IMCpsR3t)
			{
				item.AGV = iAGVParameter;
				list.AddRange(item.Transact());
			}
			AGV.Actuator.ActuatorManager.Manager.MakeOutput(EEoMP7SgNW);
			AGV.Actuator.ActuatorManager.Manager.MakeOutput(list);
			YdVMm2j8jo.Initialize();
			AGV.Actuator.ActuatorManager.Manager.Action();
		}
		foreach (Image item2 in AGV.Sensor.SencerManager.Manager.Devices.OfType<Image>())
		{
			item2.Close();
		}
		foreach (ILoopTransactor item3 in E6IMCpsR3t)
		{
			item3.Stop();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private IAGVParameter etPMM0v0vF()
	{
		return new AGVParameter();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RNrMYdrHXy(object P_0, EventArgs P_1)
	{
		tImMthmITA();
		if (BmNMDwsY6Z != null)
		{
			BmNMDwsY6Z.OayHedUfo();
		}
		foreach (MenuItemAndLoopTransactor item in NUiMorNGG0)
		{
			item.QOvRFcixK();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void tImMthmITA()
	{
		MYEMfWlhtW.Refresh();
		Interlocked.Exchange(ref EEoMP7SgNW, J6jMFRexdH.GetOutputCode());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void JtVM2fbxBX(object P_0, EventArgs P_1)
	{
		if (PTWMEG2Hbf != null)
		{
			PTWMEG2Hbf.Join();
		}
		Environment.Exit(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)this).OnPreviewKeyDown(e);
		O06MwLWaFc.T7cqb3VCG(e.Key, J6jMFRexdH);
		if ((int)e.Key == 94)
		{
			MYEMfWlhtW.Reset();
		}
		else if ((int)e.Key == 95)
		{
			foreach (ILoopTransactor item in E6IMCpsR3t)
			{
				item.Reset();
			}
		}
		else
		{
			J6jMFRexdH.OnKeyPressDown(e.Key);
		}
		((UIElement)this).OnKeyDown(e);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GwrM86oC7A(object P_0, CancelEventArgs P_1)
	{
		Xg9M4iByna = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void M9CMykTewG(object P_0, RoutedEventArgs P_1)
	{
		YdVMm2j8jo.Confirm();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void blpMIhd533(object P_0, RoutedEventArgs P_1)
	{
		MultilingualHelper.CreateInstance().DynamicSwitchingLanguage(Language.English);
		(J6jMFRexdH as DefaultOutputDevice)?.SetLanguage(Language.English);
		(MYEMfWlhtW as DefaultSencerControl)?.SetLanguage(1);
		NUiMorNGG0.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (MenuItemAndLoopTransactor m) =>
		{
			((HeaderedItemsControl)m.I5Jd67BXp()).Header = (RWJMT1ygvI.ContainsKey(((FrameworkElement)m.I5Jd67BXp()).Tag.ToString()) ? RWJMT1ygvI[((FrameworkElement)m.I5Jd67BXp()).Tag.ToString()] : ((HeaderedItemsControl)m.I5Jd67BXp()).Header);
		});
		qyvM3avar8();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void O8FMvb1P2f(object P_0, RoutedEventArgs P_1)
	{
		MultilingualHelper.CreateInstance().DynamicSwitchingLanguage(Language.Chinese);
		(J6jMFRexdH as DefaultOutputDevice)?.SetLanguage(Language.Chinese);
		(MYEMfWlhtW as DefaultSencerControl)?.SetLanguage(0);
		NUiMorNGG0.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (MenuItemAndLoopTransactor m) =>
		{
			((HeaderedItemsControl)m.I5Jd67BXp()).Header = MultilingualHelper.CreateInstance().GetLanguageValueByKey(((FrameworkElement)m.I5Jd67BXp()).Tag.ToString());
		});
		qyvM3avar8();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void qyvM3avar8()
	{
		if (apVMNjwS1F != null)
		{
			((ContentControl)btnOpen).Content = MultilingualHelper.CreateInstance().GetLanguageValueByKey("close");
		}
		else
		{
			((ContentControl)btnOpen).Content = MultilingualHelper.CreateInstance().GetLanguageValueByKey("open");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ouWMr1BwKI(object P_0, RoutedEventArgs P_1)
	{
		MultilingualHelper.CreateInstance().DynamicSwitchingLanguage(Language.TC);
		(J6jMFRexdH as DefaultOutputDevice)?.SetLanguage(Language.TC);
		(MYEMfWlhtW as DefaultSencerControl)?.SetLanguage(2);
		NUiMorNGG0.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (MenuItemAndLoopTransactor m) =>
		{
			((HeaderedItemsControl)m.I5Jd67BXp()).Header = MultilingualHelper.CreateInstance().GetLanguageValueByKey(((FrameworkElement)m.I5Jd67BXp()).Tag.ToString());
		});
		qyvM3avar8();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!aKGMAadjWa)
		{
			aKGMAadjWa = true;
			Uri uri = new Uri("/AGVTest;component/mainwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((Window)(MainWindow)target).Closed += JtVM2fbxBX;
			((Window)(MainWindow)target).Closing += GwrM86oC7A;
			break;
		case 2:
			mnuInitialize = (MenuItem)target;
			mnuInitialize.Click += new RoutedEventHandler(M9CMykTewG);
			break;
		case 3:
			mnuAutoTransactor = (MenuItem)target;
			break;
		case 4:
			Cn = (MenuItem)target;
			Cn.Click += new RoutedEventHandler(O8FMvb1P2f);
			break;
		case 5:
			En = (MenuItem)target;
			En.Click += new RoutedEventHandler(blpMIhd533);
			break;
		case 6:
			Tc = (MenuItem)target;
			Tc.Click += new RoutedEventHandler(ouWMr1BwKI);
			break;
		case 7:
			txtDataAdapter = (TextBox)target;
			break;
		case 8:
			btnOpen = (Button)target;
			((ButtonBase)btnOpen).Click += new RoutedEventHandler(SuKzqcylQ);
			break;
		case 9:
			grpReceive = (GroupBox)target;
			break;
		case 10:
			grpSend = (GroupBox)target;
			break;
		case 11:
			grpStm32 = (GroupBox)target;
			break;
		case 12:
			lst = (ListBox)target;
			break;
		default:
			aKGMAadjWa = true;
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MainWindow()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		RWJMT1ygvI = new Dictionary<string, string>
		{
			{ "数据自动采集", "AutomaticallyCollectData" },
			{ "转向自动标定", "AutomaticallySetTurn" }
		};
	}
}
