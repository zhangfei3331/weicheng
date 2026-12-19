using System;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class ManualMoving
{
	private double rXbJKDdWfE;

	private int YgqJ8lFdX1;

	private int RtrJh0V2vs;

	private StopMoving oTjJeigrkB;

	private PIDAngleController bQTJjUd5S9;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Init()
	{
		YgqJ8lFdX1 = 0;
		bQTJjUd5S9.IniController(MotionConfig.angle_pidve[0], MotionConfig.angle_pidve[1], MotionConfig.angle_pidve[2], 1.7, MotionConfig.angle_pidve[3], MotionConfig.angle_pidve[4]);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Moving(StructMovingParameters movingParameters, out StructMovingReturn movingReturn)
	{
		if (MotionConfig.AGVType == AGVType.Carry)
		{
			return r6sJG1rm4S(movingParameters, out movingReturn);
		}
		if (MotionConfig.AGVType == AGVType.Reach || MotionConfig.AGVType == AGVType.CounterBalanced || MotionConfig.AGVType == AGVType.Trailer)
		{
			return c7gJuS5X6i(movingParameters, out movingReturn);
		}
		StructMovingReturn structMovingReturn = default(StructMovingReturn);
		structMovingReturn.Brake = true;
		structMovingReturn.ForkChannel = ForkChannel.Undefined;
		structMovingReturn.LiftVelocity = 0.0;
		structMovingReturn.SteeringAngle = 0.0;
		structMovingReturn.Velocity = 0.0;
		movingReturn = structMovingReturn;
		Logger.LogAGVInformation("运动控制,错误,未知AGV种类", MotionConfig.AGVType);
		return MotionErrorCodeGenerator.GenerateErrorCode(ErrorCodeLevel.Alarm, MotionAxis.Others, MotorErrorType.InvalidConfig);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int r6sJG1rm4S(StructMovingParameters P_0, out StructMovingReturn P_1)
	{
		double acceleration = MotionConfig.Acceleration;
		double cycleTime = MotionConfig.CycleTime;
		if (P_0.HandleVelocity > 0.0 && !P_0.ArmTop)
		{
			P_1.ForkChannel = ForkChannel.Z;
			P_1.LiftVelocity = 0.1;
		}
		else if (P_0.HandleVelocity < 0.0 && !P_0.ArmButtom)
		{
			P_1.ForkChannel = ForkChannel.Z;
			P_1.LiftVelocity = -0.1;
		}
		else
		{
			P_1.ForkChannel = ForkChannel.Undefined;
			P_1.LiftVelocity = 0.0;
		}
		P_1.SteeringAngle = P_0.HandleAngle;
		bool brake_out;
		double velocity_out;
		if (P_0.VelocityMax < 0.0001 || P_0.Brake)
		{
			oTjJeigrkB.Stop(P_0.Brake, P_0.Velocity, P_0.SteeringAngle, out brake_out, out velocity_out);
			if (brake_out)
			{
				YgqJ8lFdX1 = 0;
			}
		}
		else
		{
			oTjJeigrkB.InitializeBrakeTime();
			oTjJeigrkB.InitializeVelocity(P_0.Velocity, 0.0);
			brake_out = false;
			if (YgqJ8lFdX1 < MotionConfig.open_break_loop)
			{
				YgqJ8lFdX1++;
				velocity_out = 0.0;
			}
			else
			{
				velocity_out = P_0.HandleVelocity;
				if (velocity_out * rXbJKDdWfE > 0.0 && Math.Abs(velocity_out) > Math.Abs(rXbJKDdWfE) + acceleration * cycleTime)
				{
					velocity_out = rXbJKDdWfE + (double)Math.Sign(velocity_out) * acceleration * cycleTime;
				}
				if (Math.Abs(velocity_out) > P_0.VelocityMax)
				{
					if (RtrJh0V2vs >= MotionConfig.min_break_loop)
					{
						velocity_out = (double)Math.Sign(velocity_out) * P_0.VelocityMax;
					}
					else
					{
						RtrJh0V2vs++;
					}
				}
				else
				{
					RtrJh0V2vs = 0;
				}
			}
			if (MotionConfig.AngleServoManual)
			{
				P_1.SteeringAngle = bQTJjUd5S9.GetValue(P_1.SteeringAngle, P_0.SteeringAngle, P_0, EnumAutoState.VelocityServo, 100.0);
			}
		}
		if (brake_out)
		{
			velocity_out = 0.0;
		}
		P_1.Brake = brake_out;
		P_1.Velocity = velocity_out;
		P_1.ForkChannel = ForkChannel.Undefined;
		P_1.LiftVelocity = 0.0;
		rXbJKDdWfE = P_1.Velocity;
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int c7gJuS5X6i(StructMovingParameters P_0, out StructMovingReturn P_1)
	{
		double acceleration = MotionConfig.Acceleration;
		double cycleTime = MotionConfig.CycleTime;
		ForkChannel forkChannel = ForkChannel.Undefined;
		double num = 0.0;
		forkChannel = P_0.HandleForkChannel;
		num = P_0.HandleLiftVelocity;
		P_1.SteeringAngle = P_0.HandleAngle;
		bool brake_out;
		double velocity_out;
		if (P_0.VelocityMax < 0.0001 || P_0.Brake)
		{
			oTjJeigrkB.Stop(P_0.Brake, P_0.Velocity, P_0.SteeringAngle, out brake_out, out velocity_out);
			if (brake_out)
			{
				YgqJ8lFdX1 = 0;
			}
		}
		else
		{
			oTjJeigrkB.InitializeBrakeTime();
			oTjJeigrkB.InitializeVelocity(P_0.Velocity, 0.0);
			brake_out = false;
			if (YgqJ8lFdX1 < MotionConfig.open_break_loop)
			{
				YgqJ8lFdX1++;
				velocity_out = 0.0;
			}
			else
			{
				velocity_out = P_0.HandleVelocity;
				if (velocity_out * rXbJKDdWfE > 0.0 && Math.Abs(velocity_out) > Math.Abs(rXbJKDdWfE) + acceleration * cycleTime)
				{
					velocity_out = rXbJKDdWfE + (double)Math.Sign(velocity_out) * acceleration * cycleTime;
				}
				if (Math.Abs(velocity_out) > P_0.VelocityMax)
				{
					if (RtrJh0V2vs >= MotionConfig.min_break_loop)
					{
						velocity_out = (double)Math.Sign(velocity_out) * P_0.VelocityMax;
					}
					else
					{
						RtrJh0V2vs++;
					}
				}
				else
				{
					RtrJh0V2vs = 0;
				}
				if (MotionConfig.AngleServoManual)
				{
					P_1.SteeringAngle = bQTJjUd5S9.GetValue(P_1.SteeringAngle, P_0.SteeringAngle, P_0, EnumAutoState.VelocityServo, 100.0);
				}
			}
		}
		if (brake_out)
		{
			velocity_out = 0.0;
		}
		rXbJKDdWfE = velocity_out;
		P_1.Velocity = velocity_out;
		P_1.ForkChannel = forkChannel;
		P_1.LiftVelocity = num;
		P_1.Brake = brake_out;
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ManualMoving()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		oTjJeigrkB = new StopMoving();
		bQTJjUd5S9 = new PIDAngleController();
		base._002Ector();
	}
}
