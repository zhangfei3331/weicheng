using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Paths;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class LightControl : DeviceUtilityBase
{
	protected enum StateType
	{
		None,
		TurnLeft,
		TurnRight,
		MoveForward,
		MoveBackward,
		Breakdown,
		RatherLowPower,
		DisableLaser,
		LowPower,
		StandBy,
		Pause,
		Manual,
		Halt,
		LightReset,
		LightStart
	}

	private Dictionary<StateType, string> EyRPfnkjnB;

	protected string this[StateType state]
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return EyRPfnkjnB[state];
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (string.IsNullOrEmpty(value) || value.Length != 6)
			{
				throw new ArgumentException("value length must be 6");
			}
			EyRPfnkjnB[state] = value.ToUpper();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LightControl()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		EyRPfnkjnB = new Dictionary<StateType, string>();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		this[StateType.StandBy] = "CCOCCO";
		this[StateType.Breakdown] = "TCCTCC";
		this[StateType.TurnLeft] = "CTCCOC";
		this[StateType.TurnRight] = "COCCTC";
		this[StateType.MoveForward] = "COCCOC";
		this[StateType.MoveBackward] = "CTCCTC";
		this[StateType.DisableLaser] = "FCCFCC";
		this[StateType.LowPower] = "CCFCCF";
		this[StateType.RatherLowPower] = "TCCTCC";
		this[StateType.Pause] = "CCTCCT";
		this[StateType.Manual] = "CTOCCO";
		this[StateType.Halt] = "CCCCCC";
		this[StateType.LowPower] = "CCOCCO";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void kXoPwsTBTN()
	{
		dcgPnBLcHA(StateType.TurnLeft);
		ActuatorManager.Manager.MakeOutput(new OutputCode[1]
		{
			new OutputCode
			{
				OutputType = OutputType.LampForTurningLeft,
				IsEnabled = true
			}
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DFRP1HDZMr()
	{
		dcgPnBLcHA(StateType.TurnRight);
		ActuatorManager.Manager.MakeOutput(new OutputCode[1]
		{
			new OutputCode
			{
				OutputType = OutputType.LampForTurningRight,
				IsEnabled = true
			}
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void F7APh3fpJm()
	{
		dcgPnBLcHA(StateType.MoveForward);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void U91PAtkyDw()
	{
		dcgPnBLcHA(StateType.MoveBackward);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Breakdown()
	{
		dcgPnBLcHA(StateType.Breakdown);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ResetBreakdown()
	{
		yCOPuDRRtu(OutputType.LightReset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void LowPower()
	{
		dcgPnBLcHA(StateType.LowPower);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DisableLaser()
	{
		dcgPnBLcHA(StateType.DisableLaser);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RatherLowPower()
	{
		dcgPnBLcHA(StateType.RatherLowPower);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StandBy()
	{
		dcgPnBLcHA(StateType.StandBy);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Pause()
	{
		dcgPnBLcHA(StateType.Pause);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ResetPause()
	{
		yCOPuDRRtu(OutputType.LightStart);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Manual()
	{
		dcgPnBLcHA(StateType.Manual);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Halt()
	{
		dcgPnBLcHA(StateType.Halt);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void dcgPnBLcHA(StateType P_0)
	{
		string text = EyRPfnkjnB[P_0];
		OutputCode[] outputCodes = new OutputCode[6]
		{
			jfkPdKje6Z(OutputType.LightLeftR, OutputType.LightLiftTwinkleR, OutputType.LightLiftQuickR, text[0]),
			jfkPdKje6Z(OutputType.LightLeftG, OutputType.LightLiftTwinkleG, OutputType.LightLiftQuickG, text[1]),
			jfkPdKje6Z(OutputType.LightLeftY, OutputType.LightLiftTwinkleY, OutputType.LightLiftQuickY, text[2]),
			jfkPdKje6Z(OutputType.LightRightR, OutputType.LightRightTwinkleR, OutputType.LightRightQuickR, text[3]),
			jfkPdKje6Z(OutputType.LightRightG, OutputType.LightRightTwinkleG, OutputType.LightRightQuickG, text[4]),
			jfkPdKje6Z(OutputType.LightRightY, OutputType.LightRightTwinkleY, OutputType.LightRightQuickY, text[5])
		};
		ActuatorManager.Manager.MakeOutput(outputCodes);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void yCOPuDRRtu(OutputType P_0)
	{
		OutputCode[] outputCodes = new OutputCode[1]
		{
			new OutputCode
			{
				OutputType = P_0,
				IsEnabled = true
			}
		};
		ActuatorManager.Manager.MakeOutput(outputCodes);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private OutputCode jfkPdKje6Z(OutputType P_0, OutputType P_1, OutputType P_2, char P_3)
	{
		bool isEnabled = true;
		OutputType outputType;
		switch (P_3)
		{
		case 'T':
			outputType = P_1;
			break;
		case 'F':
			outputType = P_2;
			break;
		case 'O':
			outputType = P_0;
			break;
		default:
			outputType = P_0;
			isEnabled = false;
			break;
		}
		return new OutputCode
		{
			OutputType = outputType,
			IsEnabled = isEnabled
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetAutoStatus(IAGVParameter agv, Path path)
	{
		PathFinder pathFinder = new PathFinder();
		Posture posture = ((!path.Forward) ? agv.ArmPosture.Negative() : agv.ArmPosture);
		pathFinder.FindPosition(posture, 0.0, path).FirstOrDefault();
		if ((agv.SteeringAngle > 0.2 && path.Forward) || (agv.SteeringAngle < -0.2 && !path.Forward))
		{
			kXoPwsTBTN();
		}
		else if ((agv.SteeringAngle < -0.2 && path.Forward) || (agv.SteeringAngle > 0.2 && !path.Forward))
		{
			DFRP1HDZMr();
		}
		else if (path.Forward)
		{
			F7APh3fpJm();
		}
		else
		{
			U91PAtkyDw();
		}
	}
}
