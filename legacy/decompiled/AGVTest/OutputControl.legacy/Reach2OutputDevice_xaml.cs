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
using AGV;
using AGV.Actuator;
using AGV.OutputControl;
using AGV.Sensor;
using ExdH0YjEWlhtWMuY6m;

namespace OutputControl.legacy;

public class Reach2OutputDevice_xaml : UserControl, IOutputControl, IComponentConnector
{
	private IHandleSteering zjutM8TqEc;

	private IHandleMove in3tYoCiRZ;

	private HandleDevice vlitt80b5r;

	private SteeringDevice qMot2752nT;

	private MoveDevice NLNt87waLT;

	private ForkDevice tZYtymFPvD;

	private SwitchSencer MlRtIstnH0;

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

	internal CheckBox chkTorqueOff;

	internal CheckBox chkLForkForward;

	internal CheckBox chkLForkForwardSlowly;

	internal CheckBox chkLForkBackward;

	internal CheckBox chkLForkBackwardSlowly;

	internal CheckBox chkLForkLeft;

	internal CheckBox chkLForkRight;

	internal CheckBox chkLForkPitchUp;

	internal CheckBox chkLForkPitchDown;

	internal CheckBox chkLRR;

	internal CheckBox chkLRY;

	internal CheckBox chkLRG;

	internal CheckBox chkHorn;

	internal CheckBox chkLLR;

	internal CheckBox chkLLY;

	internal CheckBox chkLLG;

	internal CheckBox chkSpeaker;

	internal CheckBox chkCOU;

	internal CheckBox chkCOD;

	internal CheckBox chkLED;

	internal CheckBox chkFloodlight;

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

	private bool mLvtvl4i4G;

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
			return qMot2752nT.MaxControl;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return qMot2752nT.MinControl;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return qMot2752nT.Middle;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return NLNt87waLT.Still;
		}
	}

	public int LiftStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return tZYtymFPvD.Still;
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
	public Reach2OutputDevice_xaml()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
		MlRtIstnH0 = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		zjutM8TqEc = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().First();
		in3tYoCiRZ = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleMove>().First();
		vlitt80b5r = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		qMot2752nT = ActuatorManager.Manager.Devices.OfType<SteeringDevice>().First();
		NLNt87waLT = ActuatorManager.Manager.Devices.OfType<MoveDevice>().First();
		tZYtymFPvD = ActuatorManager.Manager.Devices.OfType<ForkDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (ForkDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		((RangeBase)slSteering).Minimum = qMot2752nT.MinControl;
		((RangeBase)slSteering).Value = qMot2752nT.Middle;
		((RangeBase)slSteering).Maximum = qMot2752nT.MaxControl;
		((RangeBase)slVelocity).Minimum = NLNt87waLT.MinControl;
		((RangeBase)slVelocity).Value = NLNt87waLT.Still;
		((RangeBase)slVelocity).Maximum = NLNt87waLT.MaxControl;
		((RangeBase)slLift).Minimum = tZYtymFPvD.MinControl;
		((RangeBase)slLift).Value = tZYtymFPvD.Still;
		((RangeBase)slLift).Maximum = tZYtymFPvD.MaxControl;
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
				Value = zjutM8TqEc.Radian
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
				Value = in3tYoCiRZ.Velocity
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
				Value = bGqtKeFoYZ()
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
			IsEnabled = ((ToggleButton)chkCOD).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.CameraOutputUp,
			IsEnabled = ((ToggleButton)chkCOU).IsChecked.Value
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
			OutputType = OutputType.Floodlight,
			IsEnabled = ((ToggleButton)chkFloodlight).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.TorqueOff,
			IsEnabled = ((ToggleButton)chkTorqueOff).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.ForkPitchUpwards,
			IsEnabled = ((ToggleButton)chkLForkPitchUp).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.ForkPitchDownwards,
			IsEnabled = ((ToggleButton)chkLForkPitchDown).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.ForkForward,
			IsEnabled = ((ToggleButton)chkLForkForward).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.ForkForwardSlowly,
			IsEnabled = ((ToggleButton)chkLForkForwardSlowly).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.ForkBackward,
			IsEnabled = ((ToggleButton)chkLForkBackward).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.ForkBackwardSlowly,
			IsEnabled = ((ToggleButton)chkLForkBackwardSlowly).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.ForkLeftwards,
			IsEnabled = ((ToggleButton)chkLForkLeft).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.ForkRightwards,
			IsEnabled = ((ToggleButton)chkLForkRight).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightG,
			IsEnabled = ((ToggleButton)chkLRG).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightY,
			IsEnabled = ((ToggleButton)chkLRY).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightR,
			IsEnabled = ((ToggleButton)chkLRR).IsChecked.Value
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
	private double bGqtKeFoYZ()
	{
		if (vlitt80b5r != null)
		{
			return vlitt80b5r.Velocity;
		}
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		((RangeBase)slSteering).Value = Middle;
		((RangeBase)slVelocity).Value = MoveStill;
		((RangeBase)slLift).Value = tZYtymFPvD.Still;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!mLvtvl4i4G)
		{
			mLvtvl4i4G = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/legacy/reach2outputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected O, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected O, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected O, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected O, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected O, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected O, but got Unknown
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected O, but got Unknown
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected O, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected O, but got Unknown
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected O, but got Unknown
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected O, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected O, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected O, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Expected O, but got Unknown
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Expected O, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected O, but got Unknown
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected O, but got Unknown
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected O, but got Unknown
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Expected O, but got Unknown
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Expected O, but got Unknown
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Expected O, but got Unknown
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
			chkTorqueOff = (CheckBox)target;
			break;
		case 14:
			chkLForkForward = (CheckBox)target;
			break;
		case 15:
			chkLForkForwardSlowly = (CheckBox)target;
			break;
		case 16:
			chkLForkBackward = (CheckBox)target;
			break;
		case 17:
			chkLForkBackwardSlowly = (CheckBox)target;
			break;
		case 18:
			chkLForkLeft = (CheckBox)target;
			break;
		case 19:
			chkLForkRight = (CheckBox)target;
			break;
		case 20:
			chkLForkPitchUp = (CheckBox)target;
			break;
		case 21:
			chkLForkPitchDown = (CheckBox)target;
			break;
		case 22:
			chkLRR = (CheckBox)target;
			break;
		case 23:
			chkLRY = (CheckBox)target;
			break;
		case 24:
			chkLRG = (CheckBox)target;
			break;
		case 25:
			chkHorn = (CheckBox)target;
			break;
		case 26:
			chkLLR = (CheckBox)target;
			break;
		case 27:
			chkLLY = (CheckBox)target;
			break;
		case 28:
			chkLLG = (CheckBox)target;
			break;
		case 29:
			chkSpeaker = (CheckBox)target;
			break;
		case 30:
			chkCOU = (CheckBox)target;
			break;
		case 31:
			chkCOD = (CheckBox)target;
			break;
		case 32:
			chkLED = (CheckBox)target;
			break;
		case 33:
			chkFloodlight = (CheckBox)target;
			break;
		case 34:
			chkFLO1 = (CheckBox)target;
			break;
		case 35:
			chkFLO2 = (CheckBox)target;
			break;
		case 36:
			chkFLO3 = (CheckBox)target;
			break;
		case 37:
			chkFLO4 = (CheckBox)target;
			break;
		case 38:
			chkBLO1 = (CheckBox)target;
			break;
		case 39:
			chkBLO2 = (CheckBox)target;
			break;
		case 40:
			chkBLO3 = (CheckBox)target;
			break;
		case 41:
			chkBLO4 = (CheckBox)target;
			break;
		case 42:
			chkLLO1 = (CheckBox)target;
			break;
		case 43:
			chkLLO2 = (CheckBox)target;
			break;
		case 44:
			chkLLO3 = (CheckBox)target;
			break;
		case 45:
			chkLLO4 = (CheckBox)target;
			break;
		case 46:
			chkRLO1 = (CheckBox)target;
			break;
		case 47:
			chkRLO2 = (CheckBox)target;
			break;
		case 48:
			chkRLO3 = (CheckBox)target;
			break;
		case 49:
			chkRLO4 = (CheckBox)target;
			break;
		default:
			mLvtvl4i4G = true;
			break;
		}
	}
}
