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
using ExdH0YjEWlhtWMuY6m;

namespace AGV.OutputControl;

public class CounterBalancedOutputDevice : UserControl, IOutputControl, IComponentConnector
{
	private IHandleSteering kYLYRIdgeK;

	private IHandleMove L2xYdRCpWY;

	private HandleDevice zeQYbcgdKi;

	private SteeringDevice HjIYema5iQ;

	private MoveDevice gcNYjPLaxS;

	private ForkDevice StqYuj7VDi;

	private SwitchSencer wi0Ynppc6n;

	internal Label lblSteering;

	internal Slider slSteering;

	internal CheckBox chkAttS;

	internal Label lblVelocity;

	internal Slider slVelocity;

	internal CheckBox chkAttV;

	internal Label lblLift;

	internal Slider slLift;

	internal CheckBox chkAttL;

	internal CheckBox chkDriverEnable;

	internal CheckBox chkBrake;

	internal CheckBox chkCharing;

	internal CheckBox chkShutdown;

	internal CheckBox chkTorqueOff;

	internal CheckBox chkLRR;

	internal CheckBox chkLRY;

	internal CheckBox chkLRG;

	internal CheckBox chkHorn;

	internal CheckBox chkLLR;

	internal CheckBox chkLLY;

	internal CheckBox chkLLG;

	internal CheckBox chkSpeaker;

	internal CheckBox chkCO1;

	internal CheckBox chkCO2;

	internal CheckBox chkLED;

	internal CheckBox chkLight;

	internal CheckBox chkFLO1;

	internal CheckBox chkFLO2;

	internal CheckBox chkFLO3;

	internal CheckBox chkFLO4;

	internal CheckBox chkBLO1;

	internal CheckBox chkBLO2;

	internal CheckBox chkBLO3;

	internal CheckBox chkBLO4;

	internal CheckBox chkLLO1;

	internal CheckBox chkLLO2;

	internal CheckBox chkLLO3;

	internal CheckBox chkLLO4;

	internal CheckBox chkRLO1;

	internal CheckBox chkRLO2;

	internal CheckBox chkRLO3;

	internal CheckBox chkRLO4;

	internal CheckBox chkParking;

	internal CheckBox chkDisableLaser;

	internal CheckBox chkDisalbeAutoRestart;

	private bool T3tYHYmA2S;

	public double Steering
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ((RangeBase)slSteering).Value;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((RangeBase)slSteering).Value = value;
		}
	}

	public int VelocityControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (int)((RangeBase)slVelocity).Value;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((RangeBase)slVelocity).Value = value;
		}
	}

	public int SteeringControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (int)((RangeBase)slSteering).Value;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((RangeBase)slSteering).Value = value;
		}
	}

	public int Left
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return HjIYema5iQ.MaxControl;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return HjIYema5iQ.MinControl;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return HjIYema5iQ.Middle;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return gcNYjPLaxS.Still;
		}
	}

	public int LiftStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return StqYuj7VDi.Still;
		}
	}

	public int LiftControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (int)((RangeBase)slLift).Value;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((RangeBase)slLift).Value = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CounterBalancedOutputDevice()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
		wi0Ynppc6n = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		kYLYRIdgeK = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().First();
		L2xYdRCpWY = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleMove>().First();
		zeQYbcgdKi = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		HjIYema5iQ = ActuatorManager.Manager.Devices.OfType<SteeringDevice>().First();
		gcNYjPLaxS = ActuatorManager.Manager.Devices.OfType<MoveDevice>().First();
		StqYuj7VDi = ActuatorManager.Manager.Devices.OfType<ForkDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (ForkDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		((RangeBase)slSteering).Minimum = HjIYema5iQ.MinControl;
		((RangeBase)slSteering).Value = HjIYema5iQ.Middle;
		((RangeBase)slSteering).Maximum = HjIYema5iQ.MaxControl;
		((RangeBase)slVelocity).Minimum = gcNYjPLaxS.MinControl;
		((RangeBase)slVelocity).Value = gcNYjPLaxS.Still;
		((RangeBase)slVelocity).Maximum = gcNYjPLaxS.MaxControl;
		((RangeBase)slLift).Minimum = StqYuj7VDi.MinControl;
		((RangeBase)slLift).Value = StqYuj7VDi.Still;
		((RangeBase)slLift).Maximum = StqYuj7VDi.MaxControl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<OutputCode> GetOutputCode()
	{
		List<OutputCode> list = new List<OutputCode>();
		if (((ToggleButton)chkAttS).IsChecked == true)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.Steering,
				Value = kYLYRIdgeK.Radian
			});
		}
		else
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.SteeringDA,
				Value = ((RangeBase)slSteering).Value
			});
		}
		if (((ToggleButton)chkAttV).IsChecked == true)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.Velocity,
				Value = L2xYdRCpWY.Velocity
			});
		}
		else
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.VelocityDA,
				Value = ((RangeBase)slVelocity).Value
			});
		}
		if (((ToggleButton)chkAttL).IsChecked == true)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveZ,
				Value = zeQYbcgdKi.Velocity
			});
		}
		else
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveZDA,
				Value = ((RangeBase)slLift).Value
			});
		}
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserLeft1,
			IsEnabled = ((ToggleButton)chkLLO1).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserLeft2,
			IsEnabled = ((ToggleButton)chkLLO2).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserLeft3,
			IsEnabled = ((ToggleButton)chkLLO3).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserLeft4,
			IsEnabled = ((ToggleButton)chkLLO4).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserRight1,
			IsEnabled = ((ToggleButton)chkRLO1).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserRight2,
			IsEnabled = ((ToggleButton)chkRLO2).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserRight3,
			IsEnabled = ((ToggleButton)chkRLO3).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserRight4,
			IsEnabled = ((ToggleButton)chkRLO4).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserFront1,
			IsEnabled = ((ToggleButton)chkFLO1).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserFront2,
			IsEnabled = ((ToggleButton)chkFLO2).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserFront3,
			IsEnabled = ((ToggleButton)chkFLO3).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserFront4,
			IsEnabled = ((ToggleButton)chkFLO4).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserBack1,
			IsEnabled = ((ToggleButton)chkBLO1).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserBack2,
			IsEnabled = ((ToggleButton)chkBLO2).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserBack3,
			IsEnabled = ((ToggleButton)chkBLO3).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserBack4,
			IsEnabled = ((ToggleButton)chkBLO4).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.CameraOutputDown,
			IsEnabled = ((ToggleButton)chkCO1).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.CameraOutputUp,
			IsEnabled = ((ToggleButton)chkCO2).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.CameraLedDown,
			IsEnabled = ((ToggleButton)chkLED).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.CameraLedUp,
			IsEnabled = ((ToggleButton)chkLED).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Horn,
			IsEnabled = ((ToggleButton)chkHorn).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Speaker,
			IsEnabled = ((ToggleButton)chkSpeaker).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.DriversEnable,
			IsEnabled = ((ToggleButton)chkDriverEnable).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Shutdown,
			IsEnabled = ((ToggleButton)chkShutdown).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.TorqueOff,
			IsEnabled = ((ToggleButton)chkTorqueOff).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Brake,
			IsEnabled = ((ToggleButton)chkBrake).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Charging,
			IsEnabled = ((ToggleButton)chkCharing).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightG,
			IsEnabled = ((ToggleButton)chkLRG).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightLeftG,
			IsEnabled = ((ToggleButton)chkLLG).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightLeftY,
			IsEnabled = ((ToggleButton)chkLLY).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightLeftR,
			IsEnabled = ((ToggleButton)chkLLR).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Floodlight,
			IsEnabled = ((ToggleButton)chkLight).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Parking,
			IsEnabled = ((ToggleButton)chkParking).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.DisableAutoRestart,
			IsEnabled = ((ToggleButton)chkDisalbeAutoRestart).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.DisableLaser,
			IsEnabled = ((ToggleButton)chkDisableLaser).IsChecked.Value
		});
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First().HandleHorn)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.ForceMove,
				IsEnabled = true
			});
		}
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First().ForceMove && AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First().LowLayerStop)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LowLayerStopReset,
				IsEnabled = true
			});
		}
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		((RangeBase)slSteering).Value = Middle;
		((RangeBase)slVelocity).Value = MoveStill;
		((RangeBase)slLift).Value = StqYuj7VDi.Still;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!T3tYHYmA2S)
		{
			T3tYHYmA2S = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/legacy/counterbalancedoutputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected O, but got Unknown
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Expected O, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected O, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected O, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected O, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected O, but got Unknown
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected O, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected O, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected O, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected O, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Expected O, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected O, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected O, but got Unknown
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Expected O, but got Unknown
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Expected O, but got Unknown
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Expected O, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			lblSteering = (Label)target;
			break;
		case 2:
			slSteering = (Slider)target;
			break;
		case 3:
			chkAttS = (CheckBox)target;
			break;
		case 4:
			lblVelocity = (Label)target;
			break;
		case 5:
			slVelocity = (Slider)target;
			break;
		case 6:
			chkAttV = (CheckBox)target;
			break;
		case 7:
			lblLift = (Label)target;
			break;
		case 8:
			slLift = (Slider)target;
			break;
		case 9:
			chkAttL = (CheckBox)target;
			break;
		case 10:
			chkDriverEnable = (CheckBox)target;
			break;
		case 11:
			chkBrake = (CheckBox)target;
			break;
		case 12:
			chkCharing = (CheckBox)target;
			break;
		case 13:
			chkShutdown = (CheckBox)target;
			break;
		case 14:
			chkTorqueOff = (CheckBox)target;
			break;
		case 15:
			chkLRR = (CheckBox)target;
			break;
		case 16:
			chkLRY = (CheckBox)target;
			break;
		case 17:
			chkLRG = (CheckBox)target;
			break;
		case 18:
			chkHorn = (CheckBox)target;
			break;
		case 19:
			chkLLR = (CheckBox)target;
			break;
		case 20:
			chkLLY = (CheckBox)target;
			break;
		case 21:
			chkLLG = (CheckBox)target;
			break;
		case 22:
			chkSpeaker = (CheckBox)target;
			break;
		case 23:
			chkCO1 = (CheckBox)target;
			break;
		case 24:
			chkCO2 = (CheckBox)target;
			break;
		case 25:
			chkLED = (CheckBox)target;
			break;
		case 26:
			chkLight = (CheckBox)target;
			break;
		case 27:
			chkFLO1 = (CheckBox)target;
			break;
		case 28:
			chkFLO2 = (CheckBox)target;
			break;
		case 29:
			chkFLO3 = (CheckBox)target;
			break;
		case 30:
			chkFLO4 = (CheckBox)target;
			break;
		case 31:
			chkBLO1 = (CheckBox)target;
			break;
		case 32:
			chkBLO2 = (CheckBox)target;
			break;
		case 33:
			chkBLO3 = (CheckBox)target;
			break;
		case 34:
			chkBLO4 = (CheckBox)target;
			break;
		case 35:
			chkLLO1 = (CheckBox)target;
			break;
		case 36:
			chkLLO2 = (CheckBox)target;
			break;
		case 37:
			chkLLO3 = (CheckBox)target;
			break;
		case 38:
			chkLLO4 = (CheckBox)target;
			break;
		case 39:
			chkRLO1 = (CheckBox)target;
			break;
		case 40:
			chkRLO2 = (CheckBox)target;
			break;
		case 41:
			chkRLO3 = (CheckBox)target;
			break;
		case 42:
			chkRLO4 = (CheckBox)target;
			break;
		case 43:
			chkParking = (CheckBox)target;
			break;
		case 44:
			chkDisableLaser = (CheckBox)target;
			break;
		case 45:
			chkDisalbeAutoRestart = (CheckBox)target;
			break;
		default:
			T3tYHYmA2S = true;
			break;
		}
	}
}
