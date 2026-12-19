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

public class CarryOutputDevice : UserControl, IOutputControl, IComponentConnector
{
	private IHandleSteering LNaYC7Hxfc;

	private IHandleMove N4SYwAAV3M;

	private SteeringDevice myWYDiNmhk;

	private MoveDevice K5JYohJR7B;

	private SwitchSencer LbqY78IWxB;

	internal Label lblSteering;

	internal Slider slSteering;

	internal CheckBox chkAttS;

	internal Label lblVelocity;

	internal Slider slVelocity;

	internal CheckBox chkAttV;

	internal CheckBox chkTorqueOff;

	internal CheckBox chkShutdown;

	internal CheckBox chkLED;

	internal CheckBox chkBrake;

	internal CheckBox chkLLR;

	internal CheckBox chkLLY;

	internal CheckBox chkLLG;

	internal CheckBox chkLRG;

	internal CheckBox chkLLO1;

	internal CheckBox chkLLO2;

	internal CheckBox chkLLO3;

	internal CheckBox chkLLO4;

	internal CheckBox chkCO1;

	internal CheckBox chkCO2;

	internal CheckBox chkArmDown;

	internal CheckBox chkArmUp;

	internal CheckBox chkGPIO;

	internal CheckBox chkCharging;

	internal CheckBox chkReset;

	private bool hCrY4Jvjle;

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

	public int VelocityContrl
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
			return myWYDiNmhk.MaxControl;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return myWYDiNmhk.MinControl;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return myWYDiNmhk.Middle;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return K5JYohJR7B.Still;
		}
	}

	public int LiftStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 0;
		}
	}

	public int LiftControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 0;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CarryOutputDevice()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
		LbqY78IWxB = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		LNaYC7Hxfc = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().First();
		N4SYwAAV3M = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleMove>().First();
		myWYDiNmhk = ActuatorManager.Manager.Devices.OfType<SteeringDevice>().First();
		K5JYohJR7B = ActuatorManager.Manager.Devices.OfType<MoveDevice>().First();
		((RangeBase)slSteering).Minimum = myWYDiNmhk.MinControl;
		((RangeBase)slSteering).Value = myWYDiNmhk.Middle;
		((RangeBase)slSteering).Maximum = myWYDiNmhk.MaxControl;
		((RangeBase)slVelocity).Minimum = K5JYohJR7B.MinControl;
		((RangeBase)slVelocity).Value = K5JYohJR7B.Still;
		((RangeBase)slVelocity).Maximum = K5JYohJR7B.MaxControl;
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
				Value = LNaYC7Hxfc.Radian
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
				Value = N4SYwAAV3M.Velocity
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
		list.Add(new OutputCode
		{
			OutputType = OutputType.TorqueOff,
			IsEnabled = ((ToggleButton)chkTorqueOff).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Shutdown,
			IsEnabled = ((ToggleButton)chkShutdown).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.CameraLedDown,
			IsEnabled = ((ToggleButton)chkLED).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Brake,
			IsEnabled = ((ToggleButton)chkBrake).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Charging,
			IsEnabled = ((ToggleButton)chkCharging).IsChecked.Value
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
			OutputType = OutputType.LiftUp,
			IsEnabled = ((ToggleButton)chkArmUp).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LiftDown,
			IsEnabled = ((ToggleButton)chkArmDown).IsChecked.Value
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
			OutputType = OutputType.TorqueOffGPIO,
			IsEnabled = ((ToggleButton)chkGPIO).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LowLayerStopReset,
			IsEnabled = ((ToggleButton)chkReset).IsChecked.Value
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
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!hCrY4Jvjle)
		{
			hCrY4Jvjle = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/legacy/carryoutputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected O, but got Unknown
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
			chkTorqueOff = (CheckBox)target;
			break;
		case 8:
			chkShutdown = (CheckBox)target;
			break;
		case 9:
			chkLED = (CheckBox)target;
			break;
		case 10:
			chkBrake = (CheckBox)target;
			break;
		case 11:
			chkLLR = (CheckBox)target;
			break;
		case 12:
			chkLLY = (CheckBox)target;
			break;
		case 13:
			chkLLG = (CheckBox)target;
			break;
		case 14:
			chkLRG = (CheckBox)target;
			break;
		case 15:
			chkLLO1 = (CheckBox)target;
			break;
		case 16:
			chkLLO2 = (CheckBox)target;
			break;
		case 17:
			chkLLO3 = (CheckBox)target;
			break;
		case 18:
			chkLLO4 = (CheckBox)target;
			break;
		case 19:
			chkCO1 = (CheckBox)target;
			break;
		case 20:
			chkCO2 = (CheckBox)target;
			break;
		case 21:
			chkArmDown = (CheckBox)target;
			break;
		case 22:
			chkArmUp = (CheckBox)target;
			break;
		case 23:
			chkGPIO = (CheckBox)target;
			break;
		case 24:
			chkCharging = (CheckBox)target;
			break;
		case 25:
			chkReset = (CheckBox)target;
			break;
		default:
			hCrY4Jvjle = true;
			break;
		}
	}
}
