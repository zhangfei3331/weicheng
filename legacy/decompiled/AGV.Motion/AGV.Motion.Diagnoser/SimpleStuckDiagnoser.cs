using System;
using System.Linq;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion.Diagnoser;

public class SimpleStuckDiagnoser : AxisDiagnoser
{
	public double velocity_cmd_thres;

	public double distance_thres;

	public double loop_count;

	private double bDSbjQIdZS;

	private double GO8bH8IaAP;

	private SimpleOdometer GdGbSB2qB0;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SimpleStuckDiagnoser(MotionAxis axis)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		velocity_cmd_thres = 0.3;
		distance_thres = 0.1;
		loop_count = 200.0;
		GdGbSB2qB0 = new SimpleOdometer();
		base._002Ector(axis);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Init(double[] param)
	{
		if (param.Count() >= 3)
		{
			velocity_cmd_thres = param[0];
			distance_thres = param[1];
			loop_count = param[2];
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetVelocityCmd(StructMovingParameters movingParameters, StructMovingReturn movingReturn)
	{
		if (axis_ == MotionAxis.Driving)
		{
			if (MotionConfig.steering_velocity)
			{
				return movingReturn.Velocity;
			}
			double num = Math.Abs(Math.Cos(movingParameters.SteeringAngle));
			if (num < 0.1)
			{
				num = 0.1;
			}
			return movingReturn.Velocity * num;
		}
		if (axis_ == MotionAxis.Steering)
		{
			if (movingParameters.VelocityMax < 0.01)
			{
				return 0.0;
			}
			return movingReturn.SteeringAngle - movingParameters.SteeringAngle;
		}
		if (axis_ == MotionAxis.LiftX)
		{
			if (movingReturn.ForkChannel == ForkChannel.X)
			{
				return movingReturn.LiftVelocity;
			}
		}
		else if (axis_ == MotionAxis.LiftY)
		{
			if (movingReturn.ForkChannel == ForkChannel.Y)
			{
				return movingReturn.LiftVelocity;
			}
		}
		else if (axis_ == MotionAxis.LiftZ)
		{
			if (movingReturn.ForkChannel == ForkChannel.Z)
			{
				return movingReturn.LiftVelocity;
			}
		}
		else if (axis_ == MotionAxis.LiftTilt)
		{
			if (movingReturn.ForkChannel == ForkChannel.P)
			{
				return movingReturn.LiftVelocity;
			}
		}
		else if (axis_ == MotionAxis.LiftC && movingReturn.ForkChannel == ForkChannel.C)
		{
			return movingReturn.LiftVelocity;
		}
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetDist(StructMovingParameters movingParameters, StructMovingReturn movingReturn)
	{
		if (axis_ == MotionAxis.Driving)
		{
			return GdGbSB2qB0.AccumulateOdom(movingParameters.AGVPosture);
		}
		if (axis_ == MotionAxis.Steering)
		{
			if (movingParameters.Brake)
			{
				GO8bH8IaAP += 0.2;
				return GO8bH8IaAP;
			}
			GO8bH8IaAP = 0.0;
			return 0.0;
		}
		if (axis_ == MotionAxis.LiftX)
		{
			return GdGbSB2qB0.AccumulateOdom(movingParameters.LiftPositionForX);
		}
		if (axis_ == MotionAxis.LiftY)
		{
			return GdGbSB2qB0.AccumulateOdom(movingParameters.LiftPositionForY);
		}
		if (axis_ == MotionAxis.LiftZ)
		{
			return GdGbSB2qB0.AccumulateOdom(movingParameters.LiftPositionForZ);
		}
		if (axis_ == MotionAxis.LiftTilt)
		{
			return GdGbSB2qB0.AccumulateOdom(movingParameters.LiftPositionForTilt);
		}
		if (axis_ == MotionAxis.LiftC)
		{
			return GdGbSB2qB0.AccumulateOdom(movingParameters.LiftPositionForC);
		}
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Diagnose(StructMovingParameters movingParameters, StructMovingReturn movingReturn)
	{
		double dist = GetDist(movingParameters, movingReturn);
		if (Math.Abs(GetVelocityCmd(movingParameters, movingReturn)) >= velocity_cmd_thres)
		{
			bDSbjQIdZS += 1.0;
			if (dist > distance_thres)
			{
				GdGbSB2qB0.Reset();
				GO8bH8IaAP = 0.0;
				bDSbjQIdZS = 0.0;
			}
			if (bDSbjQIdZS > loop_count)
			{
				return MotionErrorCodeGenerator.GenerateErrorCode(ErrorCodeLevel.Warning, axis_, MotorErrorType.LowSpeed);
			}
		}
		else
		{
			GdGbSB2qB0.Reset();
			GO8bH8IaAP = 0.0;
			bDSbjQIdZS = 0.0;
		}
		return 1;
	}
}
