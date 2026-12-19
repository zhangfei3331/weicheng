using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class SwitchActuator : ActuatorBase, IBitActuator, IBitDisplaySensor, ISwitchSensor
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__19 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputType _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		OutputType IEnumerator<OutputType>.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		public _003Cget_OutputTypes_003Ed__19(int _003C_003E1__state)
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Thread.CurrentThread.ManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightRightG;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightRightY;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightRightR;
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightLeftG;
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightLeftY;
				_003C_003E1__state = 5;
				return true;
			case 5:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightLeftR;
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LiftUp;
				_003C_003E1__state = 7;
				return true;
			case 7:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LiftDown;
				_003C_003E1__state = 8;
				return true;
			case 8:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkForward;
				_003C_003E1__state = 9;
				return true;
			case 9:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkForwardSlowly;
				_003C_003E1__state = 10;
				return true;
			case 10:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkBackward;
				_003C_003E1__state = 11;
				return true;
			case 11:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkBackwardSlowly;
				_003C_003E1__state = 12;
				return true;
			case 12:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkLeftwards;
				_003C_003E1__state = 13;
				return true;
			case 13:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkRightwards;
				_003C_003E1__state = 14;
				return true;
			case 14:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkPitchUpwards;
				_003C_003E1__state = 15;
				return true;
			case 15:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkPitchDownwards;
				_003C_003E1__state = 16;
				return true;
			case 16:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkRelease;
				_003C_003E1__state = 17;
				return true;
			case 17:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForkClamp;
				_003C_003E1__state = 18;
				return true;
			case 18:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.Horn;
				_003C_003E1__state = 19;
				return true;
			case 19:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.Brake;
				_003C_003E1__state = 20;
				return true;
			case 20:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.Speaker;
				_003C_003E1__state = 21;
				return true;
			case 21:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.MotorReset;
				_003C_003E1__state = 22;
				return true;
			case 22:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.StreeingCoderReset;
				_003C_003E1__state = 23;
				return true;
			case 23:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.HeightCoderReset;
				_003C_003E1__state = 24;
				return true;
			case 24:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.ForceMove;
				_003C_003E1__state = 25;
				return true;
			case 25:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.PumpEnable;
				_003C_003E1__state = 26;
				return true;
			case 26:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.DriversEnable;
				_003C_003E1__state = 27;
				return true;
			case 27:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.CameraOutputDown;
				_003C_003E1__state = 28;
				return true;
			case 28:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.CameraOutputUp;
				_003C_003E1__state = 29;
				return true;
			case 29:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.CameraLedUp;
				_003C_003E1__state = 30;
				return true;
			case 30:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.CameraLedDown;
				_003C_003E1__state = 31;
				return true;
			case 31:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserLeft1;
				_003C_003E1__state = 32;
				return true;
			case 32:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserLeft2;
				_003C_003E1__state = 33;
				return true;
			case 33:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserLeft3;
				_003C_003E1__state = 34;
				return true;
			case 34:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserLeft4;
				_003C_003E1__state = 35;
				return true;
			case 35:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserLeft5;
				_003C_003E1__state = 36;
				return true;
			case 36:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserRight1;
				_003C_003E1__state = 37;
				return true;
			case 37:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserRight2;
				_003C_003E1__state = 38;
				return true;
			case 38:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserRight3;
				_003C_003E1__state = 39;
				return true;
			case 39:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserRight4;
				_003C_003E1__state = 40;
				return true;
			case 40:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserRight5;
				_003C_003E1__state = 41;
				return true;
			case 41:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserBack1;
				_003C_003E1__state = 42;
				return true;
			case 42:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserBack2;
				_003C_003E1__state = 43;
				return true;
			case 43:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserBack3;
				_003C_003E1__state = 44;
				return true;
			case 44:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserBack4;
				_003C_003E1__state = 45;
				return true;
			case 45:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserBack5;
				_003C_003E1__state = 46;
				return true;
			case 46:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserFront1;
				_003C_003E1__state = 47;
				return true;
			case 47:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserFront2;
				_003C_003E1__state = 48;
				return true;
			case 48:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserFront3;
				_003C_003E1__state = 49;
				return true;
			case 49:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserFront4;
				_003C_003E1__state = 50;
				return true;
			case 50:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LaserFront5;
				_003C_003E1__state = 51;
				return true;
			case 51:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LowLayerStopReset;
				_003C_003E1__state = 52;
				return true;
			case 52:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.Charging;
				_003C_003E1__state = 53;
				return true;
			case 53:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.Floodlight;
				_003C_003E1__state = 54;
				return true;
			case 54:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.BatteryLightG;
				_003C_003E1__state = 55;
				return true;
			case 55:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.BatteryLightY;
				_003C_003E1__state = 56;
				return true;
			case 56:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.BatteryLightR;
				_003C_003E1__state = 57;
				return true;
			case 57:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LampForTurningLeft;
				_003C_003E1__state = 58;
				return true;
			case 58:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LampForTurningRight;
				_003C_003E1__state = 59;
				return true;
			case 59:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.Shutdown;
				_003C_003E1__state = 60;
				return true;
			case 60:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.TorqueOff;
				_003C_003E1__state = 61;
				return true;
			case 61:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.DisableAutoRestart;
				_003C_003E1__state = 62;
				return true;
			case 62:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.DisableLaser;
				_003C_003E1__state = 63;
				return true;
			case 63:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.Parking;
				_003C_003E1__state = 64;
				return true;
			case 64:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.MuteLoadError;
				_003C_003E1__state = 65;
				return true;
			case 65:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.PlaySound1;
				_003C_003E1__state = 66;
				return true;
			case 66:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.PlaySound2;
				_003C_003E1__state = 67;
				return true;
			case 67:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.PlaySound3;
				_003C_003E1__state = 68;
				return true;
			case 68:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.PlaySound4;
				_003C_003E1__state = 69;
				return true;
			case 69:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightReset;
				_003C_003E1__state = 70;
				return true;
			case 70:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.LightStart;
				_003C_003E1__state = 71;
				return true;
			case 71:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.PerceptionLED;
				_003C_003E1__state = 72;
				return true;
			case 72:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.HandleEnable;
				_003C_003E1__state = 73;
				return true;
			case 73:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.MuteForkEnd;
				_003C_003E1__state = 74;
				return true;
			case 74:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.RemoteStopDistrictA;
				_003C_003E1__state = 75;
				return true;
			case 75:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.RemoteStopDistrictB;
				_003C_003E1__state = 76;
				return true;
			case 76:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<OutputType> IEnumerable<OutputType>.GetEnumerator()
		{
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				return this;
			}
			return new _003Cget_OutputTypes_003Ed__19(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	private static readonly int WYSjGoG5up;

	[CompilerGenerated]
	private List<BitDisplay> hKLjztdPJZ;

	[CompilerGenerated]
	private OutputSwitchValue AuTZNA2kDp;

	[CompilerGenerated]
	private int EHNZJCptaq;

	[XmlIgnore]
	private byte[] PhqZ3N7jwq;

	IEnumerable<BitDisplay> IBitDisplaySensor.BitDisplays
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return BitDisplays;
		}
	}

	[XmlArray("BitDisplays")]
	[XmlArrayItem("BitDisplay")]
	public List<BitDisplay> BitDisplays
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return hKLjztdPJZ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			hKLjztdPJZ = value;
		}
	}

	[XmlElement]
	public OutputSwitchValue OutputSwitchValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return AuTZNA2kDp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			AuTZNA2kDp = value;
		}
	}

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return EHNZJCptaq;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			EHNZJCptaq = value;
		}
	}

	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__19(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SwitchActuator()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(WYSjGoG5up);
		Length = WYSjGoG5up;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(Length);
		PhqZ3N7jwq = new byte[Length];
		OutputSwitchValue.Check(base.DataLength);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		switch (outputCode.OutputType)
		{
		case OutputType.LightRightG:
			F6Fjx8LhSA(OutputSwitchValue.LightRightG, outputCode);
			break;
		case OutputType.LightRightY:
			F6Fjx8LhSA(OutputSwitchValue.LightRightY, outputCode);
			break;
		case OutputType.LightRightR:
			F6Fjx8LhSA(OutputSwitchValue.LightRightR, outputCode);
			break;
		case OutputType.LightLeftG:
			F6Fjx8LhSA(OutputSwitchValue.LightLeftG, outputCode);
			break;
		case OutputType.LightLeftY:
			F6Fjx8LhSA(OutputSwitchValue.LightLeftY, outputCode);
			break;
		case OutputType.LightLeftR:
			F6Fjx8LhSA(OutputSwitchValue.LightLeftR, outputCode);
			break;
		case OutputType.CameraOutputDown:
			F6Fjx8LhSA(OutputSwitchValue.CameraOutputDown, outputCode);
			break;
		case OutputType.CameraOutputUp:
			F6Fjx8LhSA(OutputSwitchValue.CameraOutputUp, outputCode);
			break;
		case OutputType.CameraLedUp:
			F6Fjx8LhSA(OutputSwitchValue.CameraLedUp, outputCode);
			break;
		case OutputType.CameraLedDown:
			F6Fjx8LhSA(OutputSwitchValue.CameraLedDown, outputCode);
			break;
		case OutputType.LiftUp:
			F6Fjx8LhSA(OutputSwitchValue.LiftUp, outputCode);
			break;
		case OutputType.LiftDown:
			F6Fjx8LhSA(OutputSwitchValue.LiftDown, outputCode);
			break;
		case OutputType.ForkForward:
			F6Fjx8LhSA(OutputSwitchValue.ForkForward, outputCode);
			break;
		case OutputType.ForkForwardSlowly:
			F6Fjx8LhSA(OutputSwitchValue.ForkForwardSlowly, outputCode);
			break;
		case OutputType.ForkBackward:
			F6Fjx8LhSA(OutputSwitchValue.ForkBackward, outputCode);
			break;
		case OutputType.ForkBackwardSlowly:
			F6Fjx8LhSA(OutputSwitchValue.ForkBackwardSlowly, outputCode);
			break;
		case OutputType.ForkLeftwards:
			F6Fjx8LhSA(OutputSwitchValue.ForkLeftwards, outputCode);
			break;
		case OutputType.ForkRightwards:
			F6Fjx8LhSA(OutputSwitchValue.ForkRightwards, outputCode);
			break;
		case OutputType.ForkPitchUpwards:
			F6Fjx8LhSA(OutputSwitchValue.ForkPitchUpwards, outputCode);
			break;
		case OutputType.ForkPitchDownwards:
			F6Fjx8LhSA(OutputSwitchValue.ForkPitchDownwards, outputCode);
			break;
		case OutputType.ForkRelease:
			F6Fjx8LhSA(OutputSwitchValue.ForkRelease, outputCode);
			break;
		case OutputType.ForkClamp:
			F6Fjx8LhSA(OutputSwitchValue.ForkClamp, outputCode);
			break;
		case OutputType.Brake:
			F6Fjx8LhSA(OutputSwitchValue.Brake, outputCode);
			break;
		case OutputType.BrakeLight:
			F6Fjx8LhSA(OutputSwitchValue.BrakeLight, outputCode);
			break;
		case OutputType.Speaker:
			F6Fjx8LhSA(OutputSwitchValue.Speaker, outputCode);
			break;
		case OutputType.Horn:
			F6Fjx8LhSA(OutputSwitchValue.Horn, outputCode);
			break;
		case OutputType.ForceMove:
			F6Fjx8LhSA(OutputSwitchValue.ForceMove, outputCode);
			break;
		case OutputType.PumpEnable:
			F6Fjx8LhSA(OutputSwitchValue.PumpEnable, outputCode);
			break;
		case OutputType.DriversEnable:
			F6Fjx8LhSA(OutputSwitchValue.DriversEnable, outputCode);
			break;
		case OutputType.LaserLeft1:
			F6Fjx8LhSA(OutputSwitchValue.LaserLeft1, outputCode);
			break;
		case OutputType.LaserLeft2:
			F6Fjx8LhSA(OutputSwitchValue.LaserLeft2, outputCode);
			break;
		case OutputType.LaserLeft3:
			F6Fjx8LhSA(OutputSwitchValue.LaserLeft3, outputCode);
			break;
		case OutputType.LaserLeft4:
			F6Fjx8LhSA(OutputSwitchValue.LaserLeft4, outputCode);
			break;
		case OutputType.LaserLeft5:
			F6Fjx8LhSA(OutputSwitchValue.LaserLeft5, outputCode);
			break;
		case OutputType.LaserRight1:
			F6Fjx8LhSA(OutputSwitchValue.LaserRight1, outputCode);
			break;
		case OutputType.LaserRight2:
			F6Fjx8LhSA(OutputSwitchValue.LaserRight2, outputCode);
			break;
		case OutputType.LaserRight3:
			F6Fjx8LhSA(OutputSwitchValue.LaserRight3, outputCode);
			break;
		case OutputType.LaserRight4:
			F6Fjx8LhSA(OutputSwitchValue.LaserRight4, outputCode);
			break;
		case OutputType.LaserRight5:
			F6Fjx8LhSA(OutputSwitchValue.LaserRight5, outputCode);
			break;
		case OutputType.LaserBack1:
			F6Fjx8LhSA(OutputSwitchValue.LaserBack1, outputCode);
			break;
		case OutputType.LaserBack2:
			F6Fjx8LhSA(OutputSwitchValue.LaserBack2, outputCode);
			break;
		case OutputType.LaserBack3:
			F6Fjx8LhSA(OutputSwitchValue.LaserBack3, outputCode);
			break;
		case OutputType.LaserBack4:
			F6Fjx8LhSA(OutputSwitchValue.LaserBack4, outputCode);
			break;
		case OutputType.LaserBack5:
			F6Fjx8LhSA(OutputSwitchValue.LaserBack5, outputCode);
			break;
		case OutputType.LaserFront1:
			F6Fjx8LhSA(OutputSwitchValue.LaserFront1, outputCode);
			break;
		case OutputType.LaserFront2:
			F6Fjx8LhSA(OutputSwitchValue.LaserFront2, outputCode);
			break;
		case OutputType.LaserFront3:
			F6Fjx8LhSA(OutputSwitchValue.LaserFront3, outputCode);
			break;
		case OutputType.LaserFront4:
			F6Fjx8LhSA(OutputSwitchValue.LaserFront4, outputCode);
			break;
		case OutputType.LaserFront5:
			F6Fjx8LhSA(OutputSwitchValue.LaserFront5, outputCode);
			break;
		case OutputType.HeightCoderReset:
			F6Fjx8LhSA(OutputSwitchValue.HeightCoderReset, outputCode);
			break;
		case OutputType.StreeingCoderReset:
			F6Fjx8LhSA(OutputSwitchValue.StreeingCoderReset, outputCode);
			break;
		case OutputType.MotorReset:
			F6Fjx8LhSA(OutputSwitchValue.MotorReset, outputCode);
			break;
		case OutputType.LowLayerStopReset:
			F6Fjx8LhSA(OutputSwitchValue.LowLayerStopReset, outputCode);
			break;
		case OutputType.Shutdown:
			F6Fjx8LhSA(OutputSwitchValue.Shutdown, outputCode);
			break;
		case OutputType.TorqueOff:
			F6Fjx8LhSA(OutputSwitchValue.TorqueOff, outputCode);
			break;
		case OutputType.Charging:
			F6Fjx8LhSA(OutputSwitchValue.Charging, outputCode);
			break;
		case OutputType.Floodlight:
			F6Fjx8LhSA(OutputSwitchValue.Floodlight, outputCode);
			break;
		case OutputType.BatteryLightG:
			F6Fjx8LhSA(OutputSwitchValue.BatteryLightG, outputCode);
			break;
		case OutputType.BatteryLightY:
			F6Fjx8LhSA(OutputSwitchValue.BatteryLightY, outputCode);
			break;
		case OutputType.BatteryLightR:
			F6Fjx8LhSA(OutputSwitchValue.BatteryLightR, outputCode);
			break;
		case OutputType.LampForTurningLeft:
			F6Fjx8LhSA(OutputSwitchValue.LampForTurningLeft, outputCode);
			break;
		case OutputType.LampForTurningRight:
			F6Fjx8LhSA(OutputSwitchValue.LampForTurningRight, outputCode);
			break;
		case OutputType.Parking:
			F6Fjx8LhSA(OutputSwitchValue.Parking, outputCode);
			break;
		case OutputType.MuteLoadError:
			F6Fjx8LhSA(OutputSwitchValue.MuteLoadError, outputCode);
			break;
		case OutputType.DisableLaser:
			F6Fjx8LhSA(OutputSwitchValue.DisableLaser, outputCode);
			break;
		case OutputType.DisableAutoRestart:
			F6Fjx8LhSA(OutputSwitchValue.DisableAutoRestart, outputCode);
			break;
		case OutputType.PlaySound1:
			F6Fjx8LhSA(OutputSwitchValue.PlaySound1, outputCode);
			break;
		case OutputType.PlaySound2:
			F6Fjx8LhSA(OutputSwitchValue.PlaySound2, outputCode);
			break;
		case OutputType.PlaySound3:
			F6Fjx8LhSA(OutputSwitchValue.PlaySound3, outputCode);
			break;
		case OutputType.PlaySound4:
			F6Fjx8LhSA(OutputSwitchValue.PlaySound4, outputCode);
			break;
		case OutputType.LightReset:
			F6Fjx8LhSA(OutputSwitchValue.LightReset, outputCode);
			break;
		case OutputType.LightStart:
			F6Fjx8LhSA(OutputSwitchValue.LightStart, outputCode);
			break;
		case OutputType.PerceptionLED:
			F6Fjx8LhSA(OutputSwitchValue.PerceptionLED, outputCode);
			break;
		case OutputType.HandleEnable:
			F6Fjx8LhSA(OutputSwitchValue.HandleEnable, outputCode);
			break;
		case OutputType.MuteForkEnd:
			F6Fjx8LhSA(OutputSwitchValue.MuteForkEnd, outputCode);
			break;
		case OutputType.RemoteStopDistrictA:
			F6Fjx8LhSA(OutputSwitchValue.RemoteStopDistrictA, outputCode);
			break;
		case OutputType.RemoteStopDistrictB:
			F6Fjx8LhSA(OutputSwitchValue.RemoteStopDistrictB, outputCode);
			break;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Apply(int bit, OutputCode code)
	{
		F6Fjx8LhSA(bit, code);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool E3qjL1j2O7(OutputCode P_0, int P_1)
	{
		return ((int)P_0.Value & P_1) == P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool Jn2jBeuiAR(int P_0)
	{
		int num = P_0 / 8;
		if (num >= Length)
		{
			return false;
		}
		return ((1 << P_0 % 8) & PhqZ3N7jwq[num]) != 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void JKGjeUwwFl(int P_0, bool P_1)
	{
		if (P_0 != -1)
		{
			int num = P_0 / 8;
			int num2 = 1 << P_0 % 8;
			if (P_1)
			{
				base.Data[num] |= (byte)num2;
			}
			else
			{
				base.Data[num] &= (byte)(~num2);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void F6Fjx8LhSA(int P_0, OutputCode P_1)
	{
		JKGjeUwwFl(P_0, P_1.IsEnabled);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int CopyTo(byte[] data, int offset)
	{
		Array.Copy(base.Data, 0, PhqZ3N7jwq, 0, Length);
		return base.CopyTo(data, offset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool OnOrOff(int index)
	{
		return Jn2jBeuiAR(index);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		base.Close();
		Clear();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SwitchActuator()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		WYSjGoG5up = 4;
	}
}
