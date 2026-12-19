using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion.Diagnoser;

public abstract class MotionDiagnoser
{
	public enum ControlType
	{
		Undefined,
		PositionControl,
		VelocityControl,
		AccelerationControl
	}

	public MotionAxis axis_;

	private VelocityCalculator W9nbAhV1Un;

	public ControlType control_type_;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool SJQbruGdY6(StructMovingReturn P_0, MotionAxis P_1, ControlType P_2, out double P_3)
	{
		P_3 = 0.0;
		if (P_1 == MotionAxis.Driving && P_2 == ControlType.VelocityControl)
		{
			P_3 = P_0.Velocity;
			return true;
		}
		if (P_1 == MotionAxis.Steering && P_2 == ControlType.PositionControl)
		{
			P_3 = P_0.SteeringAngle;
			return true;
		}
		if (P_1 == MotionAxis.LiftX && P_2 == ControlType.VelocityControl)
		{
			if (P_0.ForkChannel == ForkChannel.X)
			{
				P_3 = P_0.LiftVelocity;
			}
			return true;
		}
		if (P_1 == MotionAxis.LiftY && P_2 == ControlType.VelocityControl)
		{
			if (P_0.ForkChannel == ForkChannel.Y)
			{
				P_3 = P_0.LiftVelocity;
			}
			return true;
		}
		if (P_1 == MotionAxis.LiftZ && P_2 == ControlType.VelocityControl)
		{
			if (P_0.ForkChannel == ForkChannel.Z)
			{
				P_3 = P_0.LiftVelocity;
			}
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool rLfb5vPBU8(StructMovingParameters P_0, MotionAxis P_1, ControlType P_2, out double P_3)
	{
		P_3 = 0.0;
		if (P_1 == MotionAxis.Driving && P_2 == ControlType.VelocityControl)
		{
			P_3 = P_0.Velocity;
			return true;
		}
		if (P_1 == MotionAxis.Steering && P_2 == ControlType.PositionControl)
		{
			P_3 = P_0.SteeringAngle;
			return true;
		}
		if (P_1 == MotionAxis.LiftX && P_2 == ControlType.VelocityControl)
		{
			P_3 = W9nbAhV1Un.Calculate(P_0.LiftPositionForX);
			return true;
		}
		if (P_1 == MotionAxis.LiftY && P_2 == ControlType.VelocityControl)
		{
			P_3 = W9nbAhV1Un.Calculate(P_0.LiftPositionForY);
			return true;
		}
		if (P_1 == MotionAxis.LiftZ && P_2 == ControlType.VelocityControl)
		{
			P_3 = W9nbAhV1Un.Calculate(P_0.LiftPositionForZ);
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Diagnose(StructMovingParameters movingParameters, StructMovingReturn movingReturn)
	{
		if (!SJQbruGdY6(movingReturn, axis_, control_type_, out var cmd))
		{
			return 1;
		}
		if (!rLfb5vPBU8(movingParameters, axis_, control_type_, out var meaurement))
		{
			return 1;
		}
		return DiagnoseImpl(cmd, meaurement);
	}

	protected abstract int DiagnoseImpl(double cmd, double meaurement);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected MotionDiagnoser()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		axis_ = MotionAxis.Driving;
		W9nbAhV1Un = new VelocityCalculator();
		control_type_ = ControlType.VelocityControl;
		base._002Ector();
	}
}
