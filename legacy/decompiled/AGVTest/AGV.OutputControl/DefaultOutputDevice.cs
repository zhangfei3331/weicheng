using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using AGV.Actuator;
using AGV.Sensor;
using AGV.i18n;
using AGVTest.OutputControl;
using ExdH0YjEWlhtWMuY6m;

namespace AGV.OutputControl;

public class DefaultOutputDevice : UserControl, IOutputControl, IComponentConnector
{
	private ItemsActuatorFactory DfkMHxxi0O;

	private HandleMove YnUMXKRKI7;

	private IHandleSteering VAvM9q7BJG;

	private HandleDevice o9KMOCK4CP;

	private HandleDevice lLUMGMKjYY;

	private HandleDevice ptZM1iqbVI;

	private HandleDevice ayJM0kF87k;

	private HandleDevice vY0M6uj68q;

	private Dictionary<Slider, IItemDevice> a2xMqXZBor;

	private BitActuatorFactory Jc2M5cHaIk;

	private Dictionary<CheckBox, OutputType> psmMVWMPDA;

	[CompilerGenerated]
	private int dYiMSoLnbj;

	[CompilerGenerated]
	private int qYBMgMVVcx;

	[CompilerGenerated]
	private readonly int LsEMps3xxj;

	[CompilerGenerated]
	private readonly int OH0MkyCDdt;

	[CompilerGenerated]
	private readonly int bjQMlT9voq;

	[CompilerGenerated]
	private readonly int P7JMZBcg2l;

	[CompilerGenerated]
	private readonly int LCmMx943Ma;

	[CompilerGenerated]
	private readonly int GAeMcAIPHL;

	internal Grid gdManual;

	internal CheckBox chkDriving;

	internal CheckBox chkSteering;

	internal CheckBox chkForkZ;

	internal CheckBox chkForkY;

	internal CheckBox chkForkC;

	internal CheckBox chkForkX;

	internal CheckBox chkForkP;

	internal Grid gdItemDevice;

	internal Grid gdBitActuator;

	private bool pyrMsh9p4X;

	public int VelocityControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dYiMSoLnbj;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			dYiMSoLnbj = value;
		}
	}

	public int SteeringControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qYBMgMVVcx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			qYBMgMVVcx = value;
		}
	}

	public int LiftControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LsEMps3xxj;
		}
	}

	public int Left
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OH0MkyCDdt;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bjQMlT9voq;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return P7JMZBcg2l;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LCmMx943Ma;
		}
	}

	public int LiftStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GAeMcAIPHL;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DefaultOutputDevice()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetLanguage(Language language)
	{
		DfkMHxxi0O?.sFiYYMUJbt(language);
		Jc2M5cHaIk?.jTHMbR5Hfo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Grid_Loaded(object sender, RoutedEventArgs e)
	{
		IEnumerable<IItemDevice> enumerable = ActuatorManager.Manager.Devices.OfType<IItemDevice>();
		DfkMHxxi0O = new ItemsActuatorFactory(gdItemDevice);
		a2xMqXZBor = DfkMHxxi0O.bskMBEnEyW(enumerable);
		IEnumerable<IBitActuator> enumerable2 = ActuatorManager.Manager.Devices.OfType<IBitActuator>();
		Jc2M5cHaIk = new BitActuatorFactory(gdBitActuator);
		psmMVWMPDA = Jc2M5cHaIk.p9pMdRWMUw(enumerable2);
		PWZMnb0RBH();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PWZMnb0RBH()
	{
		YnUMXKRKI7 = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleMove>().FirstOrDefault();
		if (YnUMXKRKI7 == null)
		{
			((UIElement)chkDriving).Visibility = (Visibility)2;
		}
		VAvM9q7BJG = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().FirstOrDefault();
		if (VAvM9q7BJG == null)
		{
			((UIElement)chkSteering).Visibility = (Visibility)2;
		}
		o9KMOCK4CP = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.X;
		});
		if (o9KMOCK4CP == null)
		{
			((UIElement)chkForkX).Visibility = (Visibility)2;
		}
		lLUMGMKjYY = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Y;
		});
		if (lLUMGMKjYY == null)
		{
			((UIElement)chkForkY).Visibility = (Visibility)2;
		}
		ptZM1iqbVI = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		if (ptZM1iqbVI == null)
		{
			((UIElement)chkForkZ).Visibility = (Visibility)2;
		}
		vY0M6uj68q = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.P;
		});
		if (vY0M6uj68q == null)
		{
			((UIElement)chkForkP).Visibility = (Visibility)2;
		}
		ayJM0kF87k = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.C;
		});
		if (ayJM0kF87k == null)
		{
			((UIElement)chkForkC).Visibility = (Visibility)2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<OutputCode> GetOutputCode()
	{
		List<OutputCode> list = new List<OutputCode>();
		foreach (KeyValuePair<Slider, IItemDevice> item in a2xMqXZBor)
		{
			list.Add(new OutputCode
			{
				OutputType = item.Value.DefaultOutputType,
				Value = ((RangeBase)item.Key).Value
			});
		}
		foreach (KeyValuePair<CheckBox, OutputType> psmMVWMPDum in psmMVWMPDA)
		{
			list.Add(new OutputCode
			{
				OutputType = psmMVWMPDum.Value,
				IsEnabled = ((ToggleButton)psmMVWMPDum.Key).IsChecked.Value
			});
		}
		if (YnUMXKRKI7 != null && ((ToggleButton)chkDriving).IsChecked.HasValue && ((ToggleButton)chkDriving).IsChecked.Value)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.Velocity,
				Value = YnUMXKRKI7.Value
			});
		}
		if (VAvM9q7BJG != null && ((ToggleButton)chkSteering).IsChecked.HasValue && ((ToggleButton)chkSteering).IsChecked.Value)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.Steering,
				Value = VAvM9q7BJG.Radian
			});
		}
		if (o9KMOCK4CP != null && ((ToggleButton)chkForkX).IsChecked.HasValue && ((ToggleButton)chkForkX).IsChecked.Value)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveX,
				Value = o9KMOCK4CP.Value
			});
		}
		if (lLUMGMKjYY != null && ((ToggleButton)chkForkY).IsChecked.HasValue && ((ToggleButton)chkForkY).IsChecked.Value)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveY,
				Value = lLUMGMKjYY.Value
			});
		}
		if (ptZM1iqbVI != null && ((ToggleButton)chkForkZ).IsChecked.HasValue && ((ToggleButton)chkForkZ).IsChecked.Value)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveZ,
				Value = ptZM1iqbVI.Value
			});
		}
		if (ayJM0kF87k != null && ((ToggleButton)chkForkC).IsChecked.HasValue && ((ToggleButton)chkForkC).IsChecked.Value)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveC,
				Value = ayJM0kF87k.Value
			});
		}
		if (vY0M6uj68q != null && ((ToggleButton)chkForkP).IsChecked.HasValue && ((ToggleButton)chkForkP).IsChecked.Value)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveT,
				Value = vY0M6uj68q.Value
			});
		}
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		foreach (KeyValuePair<Slider, IItemDevice> item in a2xMqXZBor)
		{
			((RangeBase)item.Key).Value = item.Value.DefaultControl;
		}
		foreach (KeyValuePair<CheckBox, OutputType> psmMVWMPDum in psmMVWMPDA)
		{
			((ToggleButton)psmMVWMPDum.Key).IsChecked = false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!pyrMsh9p4X)
		{
			pyrMsh9p4X = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/defaultoutputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((FrameworkElement)(Grid)target).Loaded += new RoutedEventHandler(Grid_Loaded);
			break;
		case 2:
			gdManual = (Grid)target;
			break;
		case 3:
			chkDriving = (CheckBox)target;
			break;
		case 4:
			chkSteering = (CheckBox)target;
			break;
		case 5:
			chkForkZ = (CheckBox)target;
			break;
		case 6:
			chkForkY = (CheckBox)target;
			break;
		case 7:
			chkForkC = (CheckBox)target;
			break;
		case 8:
			chkForkX = (CheckBox)target;
			break;
		case 9:
			chkForkP = (CheckBox)target;
			break;
		case 10:
			gdItemDevice = (Grid)target;
			break;
		case 11:
			gdBitActuator = (Grid)target;
			break;
		default:
			pyrMsh9p4X = true;
			break;
		}
	}
}
