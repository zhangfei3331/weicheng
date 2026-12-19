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

public class StorageOutputDevice : UserControl, IOutputControl, IComponentConnector
{
	private IHandleSteering hUutFU4uqt;

	private IHandleMove bgmtffoh9E;

	private HandleDevice mwZthJeYQ4;

	private ForkDevice RNQtCQHH4i;

	private SwitchSencer vVDtwsQ7UU;

	internal Label lblSteering;

	internal Slider slSteering;

	internal CheckBox chkAttS;

	internal Label lblVelocity;

	internal Slider slVelocity;

	internal CheckBox chkAttV;

	internal Label lblLift;

	internal Slider slLift;

	internal CheckBox chkAttL;

	internal CheckBox chkL1;

	internal CheckBox chkL2;

	internal CheckBox chkL3;

	internal CheckBox chkL4;

	internal CheckBox chkMoveEnable;

	internal CheckBox chkBrake;

	internal CheckBox chkLR;

	internal CheckBox chkLY;

	internal CheckBox chkLG;

	internal CheckBox chkHorn;

	private bool RG0tDHcZ2f;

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
			return 0;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 0;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 0;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 0;
		}
	}

	public int LiftStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return RNQtCQHH4i.Still;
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

	public int VelocityControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new NotImplementedException();
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new NotImplementedException();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StorageOutputDevice()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
		hUutFU4uqt = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().First();
		bgmtffoh9E = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleMove>().First();
		mwZthJeYQ4 = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		vVDtwsQ7UU = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		RNQtCQHH4i = ActuatorManager.Manager.Devices.OfType<ForkDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (ForkDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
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
				Value = hUutFU4uqt.Radian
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
				Value = bgmtffoh9E.Velocity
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
				Value = mwZthJeYQ4.Velocity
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
			OutputType = OutputType.LaserFront1,
			IsEnabled = ((ToggleButton)chkL1).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserFront2,
			IsEnabled = ((ToggleButton)chkL2).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserFront3,
			IsEnabled = ((ToggleButton)chkL3).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LaserFront4,
			IsEnabled = ((ToggleButton)chkL4).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightG,
			IsEnabled = ((ToggleButton)chkLG).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightY,
			IsEnabled = ((ToggleButton)chkLY).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.LightRightR,
			IsEnabled = ((ToggleButton)chkLR).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Horn,
			IsEnabled = ((ToggleButton)chkHorn).IsChecked.Value
		});
		list.Add(new OutputCode
		{
			OutputType = OutputType.Brake,
			IsEnabled = ((ToggleButton)chkBrake).IsChecked.Value
		});
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		((RangeBase)slSteering).Value = Middle;
		((RangeBase)slVelocity).Value = MoveStill;
		((RangeBase)slLift).Value = RNQtCQHH4i.Still;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!RG0tDHcZ2f)
		{
			RG0tDHcZ2f = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/legacy/storageoutputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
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
			chkL1 = (CheckBox)target;
			break;
		case 11:
			chkL2 = (CheckBox)target;
			break;
		case 12:
			chkL3 = (CheckBox)target;
			break;
		case 13:
			chkL4 = (CheckBox)target;
			break;
		case 14:
			chkMoveEnable = (CheckBox)target;
			break;
		case 15:
			chkBrake = (CheckBox)target;
			break;
		case 16:
			chkLR = (CheckBox)target;
			break;
		case 17:
			chkLY = (CheckBox)target;
			break;
		case 18:
			chkLG = (CheckBox)target;
			break;
		case 19:
			chkHorn = (CheckBox)target;
			break;
		default:
			RG0tDHcZ2f = true;
			break;
		}
	}
}
