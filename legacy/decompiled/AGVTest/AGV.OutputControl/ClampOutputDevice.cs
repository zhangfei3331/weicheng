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

public class ClampOutputDevice : UserControl, IOutputControl, IComponentConnector
{
	private HandleDevice HFeYAAqE96;

	private SteeringDevice mMfYWqyYBF;

	private MoveDevice hYlYaQfTSn;

	private ForkDevice oBNYQ9VZXD;

	private ForkDevice GIhYLWQEEX;

	private ForkDevice EFNYi2yORA;

	private SwitchSencer OQHYUu952C;

	internal Label lblSteering;

	internal Slider slSteering;

	internal Label lblVelocity;

	internal Slider slVelocity;

	internal Label lblLiftZ;

	internal Slider slLiftZ;

	internal Label lblLiftC;

	internal Slider slLiftC;

	internal Label lblLiftY;

	internal Slider slLiftY;

	internal CheckBox chkTorqueOff;

	internal CheckBox chkShutdown;

	internal CheckBox chkGPIO;

	internal CheckBox chkBrake;

	internal CheckBox chkCharing;

	internal CheckBox chkLowLayerReset;

	internal CheckBox chkLLR;

	internal CheckBox chkLLY;

	internal CheckBox chkLLG;

	internal CheckBox chkLRG;

	internal CheckBox chkCOU;

	internal CheckBox chkCOD;

	internal CheckBox chkLED;

	internal CheckBox chkFloodlight;

	internal CheckBox chkFLO1;

	internal CheckBox chkFLO2;

	internal CheckBox chkFLO3;

	internal CheckBox chkFLO4;

	private bool sgIYJQL2XK;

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
			return mMfYWqyYBF.MaxControl;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return mMfYWqyYBF.MinControl;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return mMfYWqyYBF.Middle;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return hYlYaQfTSn.Still;
		}
	}

	public int LiftStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return oBNYQ9VZXD.Still;
		}
	}

	public int LiftControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (int)((RangeBase)slLiftZ).Value;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((RangeBase)slLiftZ).Value = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ClampOutputDevice()
	{
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
		OQHYUu952C = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		HFeYAAqE96 = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		mMfYWqyYBF = ActuatorManager.Manager.Devices.OfType<SteeringDevice>().First();
		hYlYaQfTSn = ActuatorManager.Manager.Devices.OfType<MoveDevice>().First();
		oBNYQ9VZXD = ActuatorManager.Manager.Devices.OfType<ForkDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (ForkDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		EFNYi2yORA = ActuatorManager.Manager.Devices.OfType<ForkDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (ForkDevice item) =>
		{
			return item.Function == ForkChannel.Y;
		});
		GIhYLWQEEX = ActuatorManager.Manager.Devices.OfType<ForkDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (ForkDevice item) =>
		{
			return item.Function == ForkChannel.C;
		});
		((RangeBase)slSteering).Minimum = mMfYWqyYBF.MinControl;
		((RangeBase)slSteering).Value = mMfYWqyYBF.Middle;
		((RangeBase)slSteering).Maximum = mMfYWqyYBF.MaxControl;
		((RangeBase)slVelocity).Minimum = hYlYaQfTSn.MinControl;
		((RangeBase)slVelocity).Value = hYlYaQfTSn.Still;
		((RangeBase)slVelocity).Maximum = hYlYaQfTSn.MaxControl;
		if (oBNYQ9VZXD == null)
		{
			MessageBox.Show("未正确配置货叉升降，请配置ForkDevice", "警告");
		}
		else
		{
			((RangeBase)slLiftZ).Minimum = oBNYQ9VZXD.MinControl;
			((RangeBase)slLiftZ).Value = oBNYQ9VZXD.Still;
			((RangeBase)slLiftZ).Maximum = oBNYQ9VZXD.MaxControl;
		}
		if (EFNYi2yORA == null)
		{
			MessageBox.Show("未正确配置货叉夹抱，请配置ForkDevice", "警告");
		}
		else
		{
			((RangeBase)slLiftY).Minimum = EFNYi2yORA.MinControl;
			((RangeBase)slLiftY).Value = EFNYi2yORA.Still;
			((RangeBase)slLiftY).Maximum = EFNYi2yORA.MaxControl;
		}
		if (EFNYi2yORA == null)
		{
			MessageBox.Show("未正确配置货叉横移，请配置ForkDevice", "警告");
			return;
		}
		((RangeBase)slLiftC).Minimum = GIhYLWQEEX.MinControl;
		((RangeBase)slLiftC).Value = GIhYLWQEEX.Still;
		((RangeBase)slLiftC).Maximum = GIhYLWQEEX.MaxControl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<OutputCode> GetOutputCode()
	{
		List<OutputCode> list = new List<OutputCode>();
		list.Add(new OutputCode
		{
			OutputType = OutputType.SteeringDA,
			Value = ((RangeBase)slSteering).Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.VelocityDA,
			Value = ((RangeBase)slVelocity).Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LiftMoveZDA,
			Value = ((RangeBase)slLiftZ).Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LiftMoveCDA,
			Value = ((RangeBase)slLiftC).Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LiftMoveYDA,
			Value = ((RangeBase)slLiftY).Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.TorqueOffGPIO,
			IsEnabled = ((ToggleButton)chkGPIO).IsChecked.Value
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
			OutputType = OutputType.LowLayerStopReset,
			IsEnabled = ((ToggleButton)chkLowLayerReset).IsChecked.Value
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
	private double O05YTBexHG()
	{
		if (oBNYQ9VZXD != null)
		{
			return oBNYQ9VZXD.VelocityControl;
		}
		if (HFeYAAqE96 != null)
		{
			return HFeYAAqE96.Velocity;
		}
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		((RangeBase)slSteering).Value = Middle;
		((RangeBase)slVelocity).Value = MoveStill;
		((RangeBase)slLiftZ).Value = oBNYQ9VZXD.Still;
		((RangeBase)slLiftY).Value = EFNYi2yORA.Still;
		((RangeBase)slLiftC).Value = GIhYLWQEEX.Still;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!sgIYJQL2XK)
		{
			sgIYJQL2XK = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/legacy/clampoutputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			lblSteering = (Label)target;
			break;
		case 2:
			slSteering = (Slider)target;
			break;
		case 3:
			lblVelocity = (Label)target;
			break;
		case 4:
			slVelocity = (Slider)target;
			break;
		case 5:
			lblLiftZ = (Label)target;
			break;
		case 6:
			slLiftZ = (Slider)target;
			break;
		case 7:
			lblLiftC = (Label)target;
			break;
		case 8:
			slLiftC = (Slider)target;
			break;
		case 9:
			lblLiftY = (Label)target;
			break;
		case 10:
			slLiftY = (Slider)target;
			break;
		case 11:
			chkTorqueOff = (CheckBox)target;
			break;
		case 12:
			chkShutdown = (CheckBox)target;
			break;
		case 13:
			chkGPIO = (CheckBox)target;
			break;
		case 14:
			chkBrake = (CheckBox)target;
			break;
		case 15:
			chkCharing = (CheckBox)target;
			break;
		case 16:
			chkLowLayerReset = (CheckBox)target;
			break;
		case 17:
			chkLLR = (CheckBox)target;
			break;
		case 18:
			chkLLY = (CheckBox)target;
			break;
		case 19:
			chkLLG = (CheckBox)target;
			break;
		case 20:
			chkLRG = (CheckBox)target;
			break;
		case 21:
			chkCOU = (CheckBox)target;
			break;
		case 22:
			chkCOD = (CheckBox)target;
			break;
		case 23:
			chkLED = (CheckBox)target;
			break;
		case 24:
			chkFloodlight = (CheckBox)target;
			break;
		case 25:
			chkFLO1 = (CheckBox)target;
			break;
		case 26:
			chkFLO2 = (CheckBox)target;
			break;
		case 27:
			chkFLO3 = (CheckBox)target;
			break;
		case 28:
			chkFLO4 = (CheckBox)target;
			break;
		default:
			sgIYJQL2XK = true;
			break;
		}
	}
}
