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

public class LindeReachOutputDevice : UserControl, IOutputControl, IComponentConnector
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public ForkChannel functionOfFork;

		public Slider slider;

		public ForkDevice device;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass11_0()
		{
			K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CAttachSlider_003Eb__0(ForkDevice item)
		{
			return item.Function == functionOfFork;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CAttachSlider_003Eb__1()
		{
			((RangeBase)slider).Value = device.Still;
		}
	}

	private IHandleSteering tmKY9iqp5R;

	private IHandleMove tmGYOfRGqq;

	private SteeringDevice NY4YGsUSEt;

	private MoveDevice DSqY1XZOFj;

	private SwitchSencer kVfY0DAT71;

	private HandleDevice WA3Y6ZdBHN;

	private HandleDevice I93YqYYXuV;

	private HandleDevice e6pY5rmMVE;

	private HandleDevice tEmYV6HKPU;

	private Action pcwYSBvt5n;

	internal Slider slSteering;

	internal CheckBox chkAttS;

	internal Slider slVelocity;

	internal CheckBox chkAttV;

	internal Slider slZ;

	internal CheckBox chkAttZ;

	internal Slider slX;

	internal CheckBox chkAttX;

	internal Slider slY;

	internal CheckBox chkAttY;

	internal Slider slT;

	internal CheckBox chkAttT;

	internal CheckBox chkDriversEnable;

	internal CheckBox chkHorn;

	internal CheckBox chkBrake;

	internal CheckBox chkL1R;

	internal CheckBox chkL1Y;

	internal CheckBox chkL1G;

	internal CheckBox chkGPIO;

	internal CheckBox chkL2R;

	internal CheckBox chkL2Y;

	internal CheckBox chkL2G;

	internal CheckBox chkCOU;

	internal CheckBox chkCOD;

	internal CheckBox chkLED;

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

	private bool oNjYgGUJZf;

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
			return NY4YGsUSEt.MaxControl;
		}
	}

	public int Right
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return NY4YGsUSEt.MinControl;
		}
	}

	public int Middle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return NY4YGsUSEt.Middle;
		}
	}

	public int MoveStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return DSqY1XZOFj.Still;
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
	public LindeReachOutputDevice()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		((UserControl)this)._002Ector();
		InitializeComponent();
		kVfY0DAT71 = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		tmKY9iqp5R = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().First();
		tmGYOfRGqq = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleMove>().First();
		NY4YGsUSEt = ActuatorManager.Manager.Devices.OfType<SteeringDevice>().First();
		DSqY1XZOFj = ActuatorManager.Manager.Devices.OfType<MoveDevice>().First();
		WA3Y6ZdBHN = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.X;
		});
		I93YqYYXuV = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Y;
		});
		e6pY5rmMVE = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.Z;
		});
		tEmYV6HKPU = AGV.Sensor.SencerManager.Manager.Devices.OfType<HandleDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (HandleDevice item) =>
		{
			return item.Function == ForkChannel.P;
		});
		((RangeBase)slSteering).Minimum = NY4YGsUSEt.MinControl;
		((RangeBase)slSteering).Value = NY4YGsUSEt.Middle;
		((RangeBase)slSteering).Maximum = NY4YGsUSEt.MaxControl;
		((RangeBase)slVelocity).Minimum = DSqY1XZOFj.MinControl;
		((RangeBase)slVelocity).Value = DSqY1XZOFj.Still;
		((RangeBase)slVelocity).Maximum = DSqY1XZOFj.MaxControl;
		if (J6NYXY5BJY(slX, ForkChannel.X, out var b))
		{
			pcwYSBvt5n = (Action)Delegate.Combine(pcwYSBvt5n, b);
		}
		if (J6NYXY5BJY(slY, ForkChannel.Y, out b))
		{
			pcwYSBvt5n = (Action)Delegate.Combine(pcwYSBvt5n, b);
		}
		if (J6NYXY5BJY(slZ, ForkChannel.Z, out b))
		{
			pcwYSBvt5n = (Action)Delegate.Combine(pcwYSBvt5n, b);
		}
		if (J6NYXY5BJY(slT, ForkChannel.P, out b))
		{
			pcwYSBvt5n = (Action)Delegate.Combine(pcwYSBvt5n, b);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool J6NYXY5BJY(Slider P_0, ForkChannel P_1, out Action P_2)
	{
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals13 = new _003C_003Ec__DisplayClass11_0();
		CS_0024_003C_003E8__locals13.functionOfFork = P_1;
		CS_0024_003C_003E8__locals13.slider = P_0;
		CS_0024_003C_003E8__locals13.device = ActuatorManager.Manager.Devices.OfType<ForkDevice>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (ForkDevice item) =>
		{
			return item.Function == CS_0024_003C_003E8__locals13.functionOfFork;
		});
		if (CS_0024_003C_003E8__locals13.device != null)
		{
			((RangeBase)CS_0024_003C_003E8__locals13.slider).Maximum = CS_0024_003C_003E8__locals13.device.MaxControl;
			((RangeBase)CS_0024_003C_003E8__locals13.slider).Minimum = CS_0024_003C_003E8__locals13.device.MinControl;
			((RangeBase)CS_0024_003C_003E8__locals13.slider).Value = CS_0024_003C_003E8__locals13.device.Still;
			P_2 = [MethodImpl(MethodImplOptions.NoInlining)] () =>
			{
				((RangeBase)CS_0024_003C_003E8__locals13.slider).Value = CS_0024_003C_003E8__locals13.device.Still;
			};
			return true;
		}
		P_2 = null;
		return false;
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
				Value = tmKY9iqp5R.Radian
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
				Value = tmGYOfRGqq.Velocity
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
		if (((ToggleButton)chkAttX).IsChecked == true && WA3Y6ZdBHN != null)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveX,
				Value = WA3Y6ZdBHN.Velocity
			});
		}
		else
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveXDA,
				Value = ((RangeBase)slX).Value
			});
		}
		if (((ToggleButton)chkAttY).IsChecked == true && I93YqYYXuV != null)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveY,
				Value = I93YqYYXuV.Velocity
			});
		}
		else
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveYDA,
				Value = ((RangeBase)slY).Value
			});
		}
		if (((ToggleButton)chkAttZ).IsChecked == true && e6pY5rmMVE != null)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveZ,
				Value = e6pY5rmMVE.Velocity
			});
		}
		else
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveZDA,
				Value = ((RangeBase)slZ).Value
			});
		}
		if (((ToggleButton)chkAttT).IsChecked == true && tEmYV6HKPU != null)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveT,
				Value = tEmYV6HKPU.Velocity
			});
		}
		else
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LiftMoveTDA,
				Value = ((RangeBase)slT).Value
			});
		}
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
			OutputType = OutputType.TorqueOffGPIO,
			IsEnabled = ((ToggleButton)chkGPIO).IsChecked.Value
		});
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
		pcwYSBvt5n();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!oNjYgGUJZf)
		{
			oNjYgGUJZf = true;
			Uri uri = new Uri("/AGVTest;component/outputcontrol/legacy/lindereachoutputdevice.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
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
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected O, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected O, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected O, but got Unknown
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected O, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected O, but got Unknown
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected O, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected O, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			slSteering = (Slider)target;
			break;
		case 2:
			chkAttS = (CheckBox)target;
			break;
		case 3:
			slVelocity = (Slider)target;
			break;
		case 4:
			chkAttV = (CheckBox)target;
			break;
		case 5:
			slZ = (Slider)target;
			break;
		case 6:
			chkAttZ = (CheckBox)target;
			break;
		case 7:
			slX = (Slider)target;
			break;
		case 8:
			chkAttX = (CheckBox)target;
			break;
		case 9:
			slY = (Slider)target;
			break;
		case 10:
			chkAttY = (CheckBox)target;
			break;
		case 11:
			slT = (Slider)target;
			break;
		case 12:
			chkAttT = (CheckBox)target;
			break;
		case 13:
			chkDriversEnable = (CheckBox)target;
			break;
		case 14:
			chkHorn = (CheckBox)target;
			break;
		case 15:
			chkBrake = (CheckBox)target;
			break;
		case 16:
			chkL1R = (CheckBox)target;
			break;
		case 17:
			chkL1Y = (CheckBox)target;
			break;
		case 18:
			chkL1G = (CheckBox)target;
			break;
		case 19:
			chkGPIO = (CheckBox)target;
			break;
		case 20:
			chkL2R = (CheckBox)target;
			break;
		case 21:
			chkL2Y = (CheckBox)target;
			break;
		case 22:
			chkL2G = (CheckBox)target;
			break;
		case 23:
			chkCOU = (CheckBox)target;
			break;
		case 24:
			chkCOD = (CheckBox)target;
			break;
		case 25:
			chkLED = (CheckBox)target;
			break;
		case 26:
			chkFLO1 = (CheckBox)target;
			break;
		case 27:
			chkFLO2 = (CheckBox)target;
			break;
		case 28:
			chkFLO3 = (CheckBox)target;
			break;
		case 29:
			chkFLO4 = (CheckBox)target;
			break;
		case 30:
			chkBLO1 = (CheckBox)target;
			break;
		case 31:
			chkBLO2 = (CheckBox)target;
			break;
		case 32:
			chkBLO3 = (CheckBox)target;
			break;
		case 33:
			chkBLO4 = (CheckBox)target;
			break;
		case 34:
			chkLLO1 = (CheckBox)target;
			break;
		case 35:
			chkLLO2 = (CheckBox)target;
			break;
		case 36:
			chkLLO3 = (CheckBox)target;
			break;
		case 37:
			chkLLO4 = (CheckBox)target;
			break;
		case 38:
			chkRLO1 = (CheckBox)target;
			break;
		case 39:
			chkRLO2 = (CheckBox)target;
			break;
		case 40:
			chkRLO3 = (CheckBox)target;
			break;
		case 41:
			chkRLO4 = (CheckBox)target;
			break;
		default:
			oNjYgGUJZf = true;
			break;
		}
	}
}
