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

public class ReachOutputDevice : UserControl, IOutputControl, IComponentConnector
{
	private IHandleSteering DiRt35iy96;

	private IHandleMove eHItrE2wbX;

	private SteeringDevice Ifvtm97vHk;

	private MoveDevice hNQtNVDaCJ;

	private SwitchSencer ul5tELga5j;

	internal Label lblSteering;

	internal Slider slSteering;

	internal CheckBox chkAttS;

	internal Label lblVelocity;

	internal Slider slVelocity;

	internal CheckBox chkAttV;

	internal Label lblLed;

	internal Slider slPump;

	internal CheckBox chkAttP;

	internal Slider slLiftDownRatio;

	internal ComboBox cmbValveChannel;

	internal ComboBox cmbLeftLaser;

	internal ComboBox cmbRightLaser;

	internal ComboBox cmbFrontLaser;

	internal ComboBox cmbBackLaser;

	internal CheckBox chkDriversEnable;

	internal CheckBox chkHandleEnable;

	internal CheckBox chkHorn;

	internal CheckBox chkBrake;

	internal CheckBox chkL1R;

	internal CheckBox chkL1Y;

	internal CheckBox chkL1G;

	internal CheckBox chkL2R;

	internal CheckBox chkL2Y;

	internal CheckBox chkL2G;

	internal CheckBox chkDCM;

	internal CheckBox chkDCE;

	internal CheckBox chkLED;

	internal CheckBox chkGPIO;

	private bool ICctP5rvk0;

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
			return Ifvtm97vHk.MaxControl;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Ifvtm97vHk.MinControl;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Ifvtm97vHk.Middle;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return hNQtNVDaCJ.Still;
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
			if (((Selector)cmbValveChannel).SelectedIndex != 2)
			{
				return (int)((RangeBase)slPump).Value;
			}
			return (int)((RangeBase)slLiftDownRatio).Value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReachOutputDevice()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
		ul5tELga5j = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		DiRt35iy96 = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().First();
		eHItrE2wbX = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleMove>().First();
		Ifvtm97vHk = ActuatorManager.Manager.Devices.OfType<SteeringDevice>().First();
		hNQtNVDaCJ = ActuatorManager.Manager.Devices.OfType<MoveDevice>().First();
		((RangeBase)slSteering).Minimum = Ifvtm97vHk.MinControl;
		((RangeBase)slSteering).Value = Ifvtm97vHk.Middle;
		((RangeBase)slSteering).Maximum = Ifvtm97vHk.MaxControl;
		((RangeBase)slVelocity).Minimum = hNQtNVDaCJ.MinControl;
		((RangeBase)slVelocity).Value = hNQtNVDaCJ.Still;
		((RangeBase)slVelocity).Maximum = hNQtNVDaCJ.MaxControl;
		((Selector)cmbValveChannel).SelectedIndex = 0;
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
				Value = DiRt35iy96.Radian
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
				Value = eHItrE2wbX.Velocity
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
		if (((ToggleButton)chkAttP).IsChecked == true)
		{
			if (ul5tELga5j.HandleLiftUp)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.LiftMoveZ,
					Value = 0.2
				});
			}
			else if (ul5tELga5j.HandleLiftDown)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.LiftMoveZ,
					Value = -0.1
				});
			}
			else if (ul5tELga5j.HandleLiftLeft)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.LiftMoveX,
					Value = -0.02
				});
			}
			else if (ul5tELga5j.HandleLiftRight)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.LiftMoveX,
					Value = 0.02
				});
			}
			else if (ul5tELga5j.HandleLiftForward)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.LiftMoveY,
					Value = 0.1
				});
			}
			else if (ul5tELga5j.HandleLiftBackward)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.LiftMoveY,
					Value = -0.1
				});
			}
			else if (ul5tELga5j.HandleLiftForerake)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.LiftMoveT,
					Value = -0.1
				});
			}
			else if (ul5tELga5j.HandleLiftRetroversion)
			{
				list.Add(new OutputCode
				{
					OutputType = OutputType.LiftMoveT,
					Value = 0.1
				});
			}
		}
		else
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.PumpMotorDA,
				Value = ((RangeBase)slPump).Value
			});
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftDownRatioDA,
				Value = ((RangeBase)slLiftDownRatio).Value
			});
			list.Add(new OutputCode
			{
				OutputType = OutputType.ValveChannel,
				Value = ((Selector)cmbValveChannel).SelectedIndex
			});
		}
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserLeft,
			Value = ((Selector)cmbLeftLaser).SelectedIndex
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserRight,
			Value = ((Selector)cmbRightLaser).SelectedIndex
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserBack,
			Value = ((Selector)cmbBackLaser).SelectedIndex
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Horn,
			IsEnabled = ((ToggleButton)chkHorn).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.DriversEnable,
			IsEnabled = ((ToggleButton)chkDriversEnable).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Brake,
			IsEnabled = ((ToggleButton)chkBrake).IsChecked.Value
		});
		if (((ToggleButton)chkDCM).IsChecked == true)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.CameraOutputDown,
				IsEnabled = ((ToggleButton)chkDCE).IsChecked.Value
			});
		}
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightG,
			IsEnabled = ((ToggleButton)chkL1G).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightY,
			IsEnabled = ((ToggleButton)chkL1Y).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightR,
			IsEnabled = ((ToggleButton)chkL1R).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightLeftG,
			IsEnabled = ((ToggleButton)chkL2G).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightLeftY,
			IsEnabled = ((ToggleButton)chkL2Y).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightLeftR,
			IsEnabled = ((ToggleButton)chkL2R).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.CameraLedDown,
			IsEnabled = ((ToggleButton)chkLED).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.TorqueOffGPIO,
			IsEnabled = ((ToggleButton)chkLED).IsChecked.Value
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
		((RangeBase)slLiftDownRatio).Value = 0.0;
		((RangeBase)slPump).Value = 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!ICctP5rvk0)
		{
			ICctP5rvk0 = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/legacy/reachoutputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected O, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected O, but got Unknown
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected O, but got Unknown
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
			lblLed = (Label)target;
			break;
		case 8:
			slPump = (Slider)target;
			break;
		case 9:
			chkAttP = (CheckBox)target;
			break;
		case 10:
			slLiftDownRatio = (Slider)target;
			break;
		case 11:
			cmbValveChannel = (ComboBox)target;
			break;
		case 12:
			cmbLeftLaser = (ComboBox)target;
			break;
		case 13:
			cmbRightLaser = (ComboBox)target;
			break;
		case 14:
			cmbFrontLaser = (ComboBox)target;
			break;
		case 15:
			cmbBackLaser = (ComboBox)target;
			break;
		case 16:
			chkDriversEnable = (CheckBox)target;
			break;
		case 17:
			chkHandleEnable = (CheckBox)target;
			break;
		case 18:
			chkHorn = (CheckBox)target;
			break;
		case 19:
			chkBrake = (CheckBox)target;
			break;
		case 20:
			chkL1R = (CheckBox)target;
			break;
		case 21:
			chkL1Y = (CheckBox)target;
			break;
		case 22:
			chkL1G = (CheckBox)target;
			break;
		case 23:
			chkL2R = (CheckBox)target;
			break;
		case 24:
			chkL2Y = (CheckBox)target;
			break;
		case 25:
			chkL2G = (CheckBox)target;
			break;
		case 26:
			chkDCM = (CheckBox)target;
			break;
		case 27:
			chkDCE = (CheckBox)target;
			break;
		case 28:
			chkLED = (CheckBox)target;
			break;
		case 29:
			chkGPIO = (CheckBox)target;
			break;
		default:
			ICctP5rvk0 = true;
			break;
		}
	}
}
