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

public class AGV7OutputDevice : UserControl, IOutputControl, IComponentConnector
{
	private IHandleSteering UK5YNATM92;

	private IHandleMove w6iYEwO7Ra;

	private SteeringDevice cOYYPhYgKn;

	private IMoveDevice swxYFV13FU;

	private SwitchSencer mu2YfYQ9Z7;

	internal Label lblSteering;

	internal Slider slSteering;

	internal CheckBox chkAttS;

	internal Label lblVelocity;

	internal Slider slVelocity;

	internal CheckBox chkAttV;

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

	internal CheckBox chkArmDown;

	internal CheckBox chkArmUp;

	internal CheckBox chkManuel;

	internal CheckBox chkManuelUp;

	internal CheckBox chkManuelDown;

	internal CheckBox chkLED;

	private bool mM6Yh6Mi7N;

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
			return cOYYPhYgKn.MaxControl;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return cOYYPhYgKn.MinControl;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return cOYYPhYgKn.Middle;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return swxYFV13FU.Still;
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
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGV7OutputDevice()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
		mu2YfYQ9Z7 = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		UK5YNATM92 = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().First();
		w6iYEwO7Ra = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleMove>().First();
		cOYYPhYgKn = ActuatorManager.Manager.Devices.OfType<SteeringDevice>().First();
		swxYFV13FU = ActuatorManager.Manager.Devices.OfType<IMoveDevice>().First();
		((RangeBase)slSteering).Minimum = cOYYPhYgKn.MinControl;
		((RangeBase)slSteering).Value = cOYYPhYgKn.Middle;
		((RangeBase)slSteering).Maximum = cOYYPhYgKn.MaxControl;
		((RangeBase)slVelocity).Minimum = Math.Min(swxYFV13FU.MaxControl, swxYFV13FU.MinControl);
		((RangeBase)slVelocity).Value = swxYFV13FU.Still;
		((RangeBase)slVelocity).Maximum = Math.Max(swxYFV13FU.MaxControl, swxYFV13FU.MinControl);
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
				Value = UK5YNATM92.Radian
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
				Value = w6iYEwO7Ra.Velocity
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
			OutputType = OutputType.CameraLedUp,
			IsEnabled = ((ToggleButton)chkLED).IsChecked.Value
		});
		if (((ToggleButton)chkManuel).IsChecked == true)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.CameraOutputDown,
				IsEnabled = ((ToggleButton)chkManuelDown).IsChecked.Value
			});
			list.Add(new OutputCode
			{
				OutputType = OutputType.CameraOutputUp,
				IsEnabled = ((ToggleButton)chkManuelUp).IsChecked.Value
			});
		}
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
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!mM6Yh6Mi7N)
		{
			mM6Yh6Mi7N = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/legacy/agv7outputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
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
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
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
			cmbLeftLaser = (ComboBox)target;
			break;
		case 8:
			cmbRightLaser = (ComboBox)target;
			break;
		case 9:
			cmbFrontLaser = (ComboBox)target;
			break;
		case 10:
			cmbBackLaser = (ComboBox)target;
			break;
		case 11:
			chkDriversEnable = (CheckBox)target;
			break;
		case 12:
			chkHandleEnable = (CheckBox)target;
			break;
		case 13:
			chkHorn = (CheckBox)target;
			break;
		case 14:
			chkBrake = (CheckBox)target;
			break;
		case 15:
			chkL1R = (CheckBox)target;
			break;
		case 16:
			chkL1Y = (CheckBox)target;
			break;
		case 17:
			chkL1G = (CheckBox)target;
			break;
		case 18:
			chkL2R = (CheckBox)target;
			break;
		case 19:
			chkL2Y = (CheckBox)target;
			break;
		case 20:
			chkL2G = (CheckBox)target;
			break;
		case 21:
			chkArmDown = (CheckBox)target;
			break;
		case 22:
			chkArmUp = (CheckBox)target;
			break;
		case 23:
			chkManuel = (CheckBox)target;
			break;
		case 24:
			chkManuelUp = (CheckBox)target;
			break;
		case 25:
			chkManuelDown = (CheckBox)target;
			break;
		case 26:
			chkLED = (CheckBox)target;
			break;
		default:
			mM6Yh6Mi7N = true;
			break;
		}
	}
}
