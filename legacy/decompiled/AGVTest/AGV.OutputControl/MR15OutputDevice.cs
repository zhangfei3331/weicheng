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

public class MR15OutputDevice : UserControl, IOutputControl, IComponentConnector
{
	private IHandleSteering ijZYk36Zu6;

	private IHandleMove tj6Yltf0rB;

	private HandleDevice PpYYZk0KlN;

	private SteeringDevice M1SYx9blk9;

	private MoveDevice MsJYcv5edr;

	private ForkDevice IK0Yscupeb;

	private SwitchSencer nUBYBMxtoB;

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

	internal CheckBox chkLForkBackward;

	internal CheckBox chkGPIO;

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

	private bool I5TYzoHpwX;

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
			return M1SYx9blk9.MaxControl;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return M1SYx9blk9.MinControl;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return M1SYx9blk9.Middle;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return MsJYcv5edr.Still;
		}
	}

	public int LiftStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return IK0Yscupeb.Still;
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
	public MR15OutputDevice()
	{
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
		nUBYBMxtoB = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		ijZYk36Zu6 = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().First();
		tj6Yltf0rB = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleMove>().First();
		PpYYZk0KlN = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		M1SYx9blk9 = ActuatorManager.Manager.Devices.OfType<SteeringDevice>().First();
		MsJYcv5edr = ActuatorManager.Manager.Devices.OfType<MoveDevice>().First();
		IK0Yscupeb = ActuatorManager.Manager.Devices.OfType<ForkDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (ForkDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		((RangeBase)slSteering).Minimum = M1SYx9blk9.MinControl;
		((RangeBase)slSteering).Value = M1SYx9blk9.Middle;
		((RangeBase)slSteering).Maximum = M1SYx9blk9.MaxControl;
		((RangeBase)slVelocity).Minimum = MsJYcv5edr.MinControl;
		((RangeBase)slVelocity).Value = MsJYcv5edr.Still;
		((RangeBase)slVelocity).Maximum = MsJYcv5edr.MaxControl;
		if (IK0Yscupeb == null)
		{
			MessageBox.Show("未正确配置货叉，请配置ForkDevice", "警告");
			return;
		}
		((RangeBase)slLift).Minimum = IK0Yscupeb.MinControl;
		((RangeBase)slLift).Value = IK0Yscupeb.Still;
		((RangeBase)slLift).Maximum = IK0Yscupeb.MaxControl;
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
				Value = ijZYk36Zu6.Radian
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
				Value = tj6Yltf0rB.Velocity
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
				Value = xM2YpqxivU()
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
			OutputType = OutputType.ForkBackward,
			IsEnabled = ((ToggleButton)chkLForkBackward).IsChecked.Value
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
		list.Add(new OutputCode
		{
			OutputType = OutputType.TorqueOffGPIO,
			IsEnabled = ((ToggleButton)chkGPIO).IsChecked.Value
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
	private double xM2YpqxivU()
	{
		if (PpYYZk0KlN != null)
		{
			return PpYYZk0KlN.Velocity;
		}
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		((RangeBase)slSteering).Value = Middle;
		((RangeBase)slVelocity).Value = MoveStill;
		((RangeBase)slLift).Value = IK0Yscupeb.Still;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!I5TYzoHpwX)
		{
			I5TYzoHpwX = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/legacy/mr15outputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected O, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected O, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected O, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected O, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected O, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected O, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected O, but got Unknown
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected O, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected O, but got Unknown
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected O, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Expected O, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected O, but got Unknown
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected O, but got Unknown
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected O, but got Unknown
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected O, but got Unknown
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected O, but got Unknown
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Expected O, but got Unknown
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Expected O, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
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
			chkLForkBackward = (CheckBox)target;
			break;
		case 16:
			chkGPIO = (CheckBox)target;
			break;
		case 17:
			chkLForkLeft = (CheckBox)target;
			break;
		case 18:
			chkLForkRight = (CheckBox)target;
			break;
		case 19:
			chkLForkPitchUp = (CheckBox)target;
			break;
		case 20:
			chkLForkPitchDown = (CheckBox)target;
			break;
		case 21:
			chkLRR = (CheckBox)target;
			break;
		case 22:
			chkLRY = (CheckBox)target;
			break;
		case 23:
			chkLRG = (CheckBox)target;
			break;
		case 24:
			chkHorn = (CheckBox)target;
			break;
		case 25:
			chkLLR = (CheckBox)target;
			break;
		case 26:
			chkLLY = (CheckBox)target;
			break;
		case 27:
			chkLLG = (CheckBox)target;
			break;
		case 28:
			chkSpeaker = (CheckBox)target;
			break;
		case 29:
			chkCOU = (CheckBox)target;
			break;
		case 30:
			chkCOD = (CheckBox)target;
			break;
		case 31:
			chkLED = (CheckBox)target;
			break;
		case 32:
			chkFloodlight = (CheckBox)target;
			break;
		case 33:
			chkFLO1 = (CheckBox)target;
			break;
		case 34:
			chkFLO2 = (CheckBox)target;
			break;
		case 35:
			chkFLO3 = (CheckBox)target;
			break;
		case 36:
			chkFLO4 = (CheckBox)target;
			break;
		case 37:
			chkBLO1 = (CheckBox)target;
			break;
		case 38:
			chkBLO2 = (CheckBox)target;
			break;
		case 39:
			chkBLO3 = (CheckBox)target;
			break;
		case 40:
			chkBLO4 = (CheckBox)target;
			break;
		case 41:
			chkLLO1 = (CheckBox)target;
			break;
		case 42:
			chkLLO2 = (CheckBox)target;
			break;
		case 43:
			chkLLO3 = (CheckBox)target;
			break;
		case 44:
			chkLLO4 = (CheckBox)target;
			break;
		case 45:
			chkRLO1 = (CheckBox)target;
			break;
		case 46:
			chkRLO2 = (CheckBox)target;
			break;
		case 47:
			chkRLO3 = (CheckBox)target;
			break;
		case 48:
			chkRLO4 = (CheckBox)target;
			break;
		default:
			I5TYzoHpwX = true;
			break;
		}
	}
}
