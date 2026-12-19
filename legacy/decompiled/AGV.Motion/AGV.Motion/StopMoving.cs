using System;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class StopMoving
{
	private int GrdbFMbHqO;

	private double sShbwkNY99;

	private int xYpb76lXut;

	private VelocityServo Uw8bcIGpP1;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void InitializeBrakeTime()
	{
		xYpb76lXut = 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void InitializeVelocity(double velocity, double last_cmd)
	{
		double num = ((!(last_cmd * velocity < 0.0)) ? Math.Min(Math.Abs(velocity), Math.Abs(last_cmd)) : 0.0);
		GrdbFMbHqO = 0;
		sShbwkNY99 = (double)Math.Sign(velocity) * num;
		Uw8bcIGpP1.IniVelocityServo(velocity, last_cmd);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetImmediatelyStop()
	{
		if (GrdbFMbHqO < MotionConfig.min_break_loop + 1)
		{
			GrdbFMbHqO = MotionConfig.min_break_loop + 1;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StructMovingReturn Moving(StructMovingParameters movingParameters, StructMovingReturn oldSMR)
	{
		StructMovingReturn result = new StructMovingReturn
		{
			SteeringAngle = oldSMR.SteeringAngle,
			ForkChannel = ForkChannel.Undefined,
			LiftVelocity = 0.0
		};
		Stop(movingParameters.Brake, movingParameters.Velocity, movingParameters.SteeringAngle, out result.Brake, out result.Velocity);
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Stop(bool brake_in, double current_velocity, double steering_angle, out bool brake_out, out double velocity_out)
	{
		if (GrdbFMbHqO == 0)
		{
			Uw8bcIGpP1.IniVelocityServo(current_velocity, sShbwkNY99);
			GrdbFMbHqO++;
		}
		if (GrdbFMbHqO < MotionConfig.min_break_loop + 1)
		{
			double num = Math.Min(Math.Abs(sShbwkNY99), Math.Abs(current_velocity)) - MotionConfig.normal_deceleration * MotionConfig.CycleTime;
			if (num < 0.0)
			{
				num = 0.0;
			}
			velocity_out = (double)Math.Sign(current_velocity) * num;
			brake_out = false;
			GrdbFMbHqO++;
			xYpb76lXut = 0;
		}
		else if (brake_in)
		{
			if (Math.Abs(steering_angle) > 0.4)
			{
				RkQbWAN4W7(current_velocity, sShbwkNY99, MotionConfig.second_break_velocity, MotionConfig.turn_emergency_deceleration, out brake_out, out velocity_out);
			}
			else
			{
				RkQbWAN4W7(current_velocity, sShbwkNY99, MotionConfig.first_break_velocity, MotionConfig.emergency_deceleration, out brake_out, out velocity_out);
			}
			if (!brake_out)
			{
				xYpb76lXut = 0;
			}
			sShbwkNY99 = velocity_out;
			if (!brake_out)
			{
				velocity_out = Uw8bcIGpP1.GetValue(current_velocity, velocity_out);
			}
			GrdbFMbHqO++;
			if (GrdbFMbHqO > 200)
			{
				brake_out = true;
				velocity_out = 0.0;
			}
		}
		else
		{
			if (Math.Abs(steering_angle) > 0.4)
			{
				RkQbWAN4W7(current_velocity, sShbwkNY99, MotionConfig.third_break_velocity, MotionConfig.normal_deceleration, out brake_out, out velocity_out);
			}
			else
			{
				RkQbWAN4W7(current_velocity, sShbwkNY99, MotionConfig.second_break_velocity, MotionConfig.normal_deceleration, out brake_out, out velocity_out);
			}
			sShbwkNY99 = velocity_out;
			if (!brake_out)
			{
				velocity_out = Uw8bcIGpP1.GetValue(current_velocity, velocity_out);
			}
		}
		if (velocity_out * current_velocity >= 0.0 && Math.Abs(velocity_out) > Math.Abs(current_velocity) + 0.2)
		{
			brake_out = true;
			velocity_out = 0.0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RkQbWAN4W7(double P_0, double P_1, double P_2, double P_3, out bool P_4, out double P_5)
	{
		if (Math.Abs(P_0) < P_2)
		{
			P_4 = true;
			P_5 = 0.0;
			return;
		}
		double num = Math.Min(Math.Abs(P_1), Math.Abs(P_0)) - P_3 * MotionConfig.CycleTime;
		if (num < 0.0)
		{
			num = 0.0;
		}
		P_5 = (double)Math.Sign(P_0) * num;
		P_4 = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StopMoving()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		GrdbFMbHqO = MotionConfig.min_break_loop + 1;
		Uw8bcIGpP1 = new VelocityServo(MotionConfig.StopSpeedKp, MotionConfig.StopSpeedKi, MotionConfig.StopSpeedKd, MotionConfig.Acceleration, 100.0, 1.0);
		base._002Ector();
	}
}
