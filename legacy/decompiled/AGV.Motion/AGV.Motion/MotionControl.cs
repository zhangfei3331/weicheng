using System;
using System.Runtime.CompilerServices;
using AGV.Motion.Diagnoser;
using AGV.Paths;
using AGV.RunStatus;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

public class MotionControl : IMotionControl
{
	private ManualMoving FRslW7hdq2;

	private MovingFollowPath f9AlFcFne4;

	private ForkMoving rYnlwf8Dkk;

	private StopMoving amIl7tFHmU;

	private int vSblc52f9t;

	private AdaptivePickup Jo2lQfU2cK;

	private int qCJlnBAlZ4;

	private StructMovingReturn ALWlB348L0;

	private SimpleStuckDiagnoser IRDlC3qBya;

	private SimpleStuckDiagnoser HRrlp3GhMC;

	private SimpleStuckDiagnoser Gs4lacnkB4;

	private SimpleStuckDiagnoser uKEl2CGLbg;

	private SimpleStuckDiagnoser GXflRrSM4c;

	private SimpleStuckDiagnoser C18l6BGyhD;

	private SimpleStuckDiagnoser lLdlvoRjak;

	public double SteeringError
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return f9AlFcFne4.SteeringError;
		}
	}

	public double DirectionalError
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return f9AlFcFne4.DirectionalError;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MotionControl()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		FRslW7hdq2 = new ManualMoving();
		f9AlFcFne4 = new MovingFollowPath();
		rYnlwf8Dkk = new ForkMoving();
		amIl7tFHmU = new StopMoving();
		Jo2lQfU2cK = new AdaptivePickup();
		IRDlC3qBya = new SimpleStuckDiagnoser(MotionAxis.Driving);
		HRrlp3GhMC = new SimpleStuckDiagnoser(MotionAxis.Steering);
		Gs4lacnkB4 = new SimpleStuckDiagnoser(MotionAxis.LiftZ);
		uKEl2CGLbg = new SimpleStuckDiagnoser(MotionAxis.LiftX);
		GXflRrSM4c = new SimpleStuckDiagnoser(MotionAxis.LiftY);
		C18l6BGyhD = new SimpleStuckDiagnoser(MotionAxis.LiftTilt);
		lLdlvoRjak = new SimpleStuckDiagnoser(MotionAxis.LiftC);
		base._002Ector();
		Logger.LogAGVInformation("运动控制,最终指令,自动/手动,是否为自适应状态,最大速度,当前速度,舵角指令,当前舵角,刹车输出,刹车输入,货叉通道,货叉输出速度,定向轮位置,,,里程计");
		FRslW7hdq2.Init();
		ALWlB348L0.SteeringAngle = 0.0;
		uKEl2CGLbg.Init(MotionConfig.liftx_stuck_diagnose);
		GXflRrSM4c.Init(MotionConfig.lifty_stuck_diagnose);
		Gs4lacnkB4.Init(MotionConfig.liftz_stuck_diagnose);
		C18l6BGyhD.Init(MotionConfig.liftt_stuck_diagnose);
		lLdlvoRjak.Init(MotionConfig.liftc_stuck_diagnose);
		IRDlC3qBya.Init(MotionConfig.driving_stuck_diagnose);
		HRrlp3GhMC.Init(MotionConfig.steering_stuck_diagnose);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		f9AlFcFne4.Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int SetPath(StructMovingParameters movingParameters, Path path, bool is_high_accuracy)
	{
		try
		{
			Jo2lQfU2cK.SetAdaptiveDistanceToEnd();
			Jo2lQfU2cK.SetAdaptiveCompletedFalse(adaptiveCompleteToFalse: false);
			Jo2lQfU2cK.SetAccuracyCheck();
			Jo2lQfU2cK.SetVelocityIntegralToZero();
			Jo2lQfU2cK.SetAngleIntegralToZero();
			if (Jo2lQfU2cK.AdaptiveDelta_Bias_Distance >= Jo2lQfU2cK.AdaptiveForkLength)
			{
				Jo2lQfU2cK.SetFlag_RushIntoTray(rushintotray: false);
			}
			return f9AlFcFne4.InitializePath(movingParameters, path, is_high_accuracy);
		}
		catch (Exception ex)
		{
			Logger.LogAGVInformation("运动控制,错误", ex);
			return 104857860;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool SetCarryForkPosition(bool? ArmButtom)
	{
		rYnlwf8Dkk.ArmButtom = ArmButtom;
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetAdaptiveMechanicalParameters(double adaptiveforklength)
	{
		Jo2lQfU2cK.initAdaptiveMechnicalParameter(adaptiveforklength);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool SetReachForkPosition(ForkChannel channel, double position, double velocityMax)
	{
		return rYnlwf8Dkk.SetReachForkPosition(channel, position, velocityMax);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Moving(StructMovingParameters movingParameters, out StructMovingReturn movingReturn)
	{
		try
		{
			StructMovingReturn movingReturn2 = default(StructMovingReturn);
			int left_value = 1;
			if (vSblc52f9t < 10)
			{
				vSblc52f9t++;
			}
			if (movingParameters.RunStatus == RunStatusType.Manual)
			{
				left_value = FRslW7hdq2.Moving(movingParameters, out movingReturn2);
			}
			else if (movingParameters.RunStatus == RunStatusType.Auto)
			{
				FRslW7hdq2.Init();
				left_value = f9AlFcFne4.Moving(movingParameters, ALWlB348L0, out var movingReturn3);
				left_value = rYnlwf8Dkk.Moving(movingParameters, out var movingReturn4);
				if (!movingParameters.Brake && !rYnlwf8Dkk.IsCompleted && !MotionConfig.independent_brake)
				{
					movingReturn3.Brake = false;
				}
				movingReturn2 = movingReturn3;
				movingReturn2.ForkChannel = movingReturn4.ForkChannel;
				movingReturn2.LiftVelocity = movingReturn4.LiftVelocity;
			}
			else
			{
				FRslW7hdq2.Init();
				if (vSblc52f9t > 1)
				{
					amIl7tFHmU.InitializeVelocity(movingParameters.Velocity, ALWlB348L0.Velocity);
					amIl7tFHmU.SetImmediatelyStop();
				}
				vSblc52f9t = 0;
				movingReturn2 = amIl7tFHmU.Moving(movingParameters, ALWlB348L0);
			}
			movingReturn2 = (ALWlB348L0 = no5lbuXLjg(ALWlB348L0, movingReturn2));
			f9AlFcFne4.HistorySMR = movingReturn2;
			if (!(movingReturn2.SteeringAngle < 10.0) || !(movingReturn2.SteeringAngle > -10.0))
			{
				movingReturn2.SteeringAngle = 0.0;
			}
			if (MotionConfig.brake_only_for_safe && !movingParameters.Brake)
			{
				movingReturn2.Brake = false;
			}
			if (movingParameters.RunStatus == RunStatusType.Auto)
			{
				Logger.LogAGVInformation("运动控制,最终指令,自动", movingParameters.AdaptiveMode || movingParameters.RelativeAdaptiveMode, movingParameters.VelocityMax, movingReturn2.Velocity, movingReturn2.SteeringAngle, movingParameters.SteeringAngle, movingReturn2.Brake, movingParameters.Brake, movingReturn2.ForkChannel, movingReturn2.LiftVelocity, movingParameters.ArmPosture, movingParameters.OdoArmPosture);
			}
			else if (movingParameters.RunStatus == RunStatusType.Manual)
			{
				Logger.LogAGVInformation("运动控制,最终指令,手动", movingParameters.AdaptiveMode || movingParameters.RelativeAdaptiveMode, movingParameters.VelocityMax, movingReturn2.Velocity, movingReturn2.SteeringAngle, movingParameters.SteeringAngle, movingReturn2.Brake, movingParameters.Brake, movingReturn2.ForkChannel, movingReturn2.LiftVelocity, movingParameters.ArmPosture, movingParameters.OdoArmPosture);
			}
			if (movingReturn2.Brake)
			{
				qCJlnBAlZ4 = 0;
			}
			int num = 1;
			if (movingParameters.RunStatus == RunStatusType.Auto)
			{
				if (!f9AlFcFne4.IsCompleted)
				{
					num = IRDlC3qBya.Diagnose(movingParameters, movingReturn2);
					left_value = MotionErrorCodeGenerator.GetHigherLeverErrorCode(left_value, num);
					num = HRrlp3GhMC.Diagnose(movingParameters, movingReturn2);
					left_value = MotionErrorCodeGenerator.GetHigherLeverErrorCode(left_value, num);
				}
				if (!rYnlwf8Dkk.IsCompleted)
				{
					num = uKEl2CGLbg.Diagnose(movingParameters, movingReturn2);
					left_value = MotionErrorCodeGenerator.GetHigherLeverErrorCode(left_value, num);
					num = GXflRrSM4c.Diagnose(movingParameters, movingReturn2);
					left_value = MotionErrorCodeGenerator.GetHigherLeverErrorCode(left_value, num);
					num = Gs4lacnkB4.Diagnose(movingParameters, movingReturn2);
					left_value = MotionErrorCodeGenerator.GetHigherLeverErrorCode(left_value, num);
					num = C18l6BGyhD.Diagnose(movingParameters, movingReturn2);
					left_value = MotionErrorCodeGenerator.GetHigherLeverErrorCode(left_value, num);
					num = lLdlvoRjak.Diagnose(movingParameters, movingReturn2);
					left_value = MotionErrorCodeGenerator.GetHigherLeverErrorCode(left_value, num);
				}
			}
			num = f9AlFcFne4.GetError();
			left_value = MotionErrorCodeGenerator.GetHigherLeverErrorCode(left_value, num);
			movingReturn = movingReturn2;
			return left_value;
		}
		catch (Exception ex)
		{
			Logger.LogAGVInformation("运动控制,错误", ex);
			movingReturn = ALWlB348L0;
			movingReturn.Brake = true;
			movingReturn.ForkChannel = ForkChannel.Undefined;
			movingReturn.LiftVelocity = 0.0;
			movingReturn.Velocity = 0.0;
			return 104857860;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int cMTlle5F6k(StructMovingParameters P_0, StructMovingReturn P_1, out StructMovingReturn P_2)
	{
		f9AlFcFne4.FollowPathSetSetIntegralSumToZero();
		if (Jo2lQfU2cK.AdaptiveDelta_Bias_Distance >= Jo2lQfU2cK.AdaptiveForkLength * 4.0 / 3.0)
		{
			Jo2lQfU2cK.SetFlag_RushIntoTray(rushintotray: false);
		}
		if (qCJlnBAlZ4 < MotionConfig.open_break_loop)
		{
			qCJlnBAlZ4++;
			P_2.Velocity = 0.0;
			P_2.SteeringAngle = ALWlB348L0.SteeringAngle;
			P_2.Brake = false;
		}
		else
		{
			Jo2lQfU2cK.initAdaptivePickup(P_0.TargetPosture.X, P_0.TargetPosture.Y, P_0.TargetPosture.Theata, MotionConfig.AdaptivePickUpTargetTrayLength, MotionConfig.AdaptivePickUpKalpha, MotionConfig.AdaptivePickUpKbeta, MotionConfig.AdaptivePickUpKrho, MotionConfig.AdaptivePickUpKv);
			double[,] array = new double[2, 1];
			array = Jo2lQfU2cK.AdaptivePickup_Angle_Velocity(P_0);
			if (P_0.Brake || P_0.VelocityMax < 0.001)
			{
				if (vSblc52f9t > 1)
				{
					amIl7tFHmU.InitializeVelocity(P_0.Velocity, P_1.Velocity);
				}
				vSblc52f9t = 0;
				StructMovingReturn structMovingReturn = amIl7tFHmU.Moving(P_0, ALWlB348L0);
				if (Math.Abs(P_0.Velocity) < 0.05 || structMovingReturn.Brake)
				{
					P_2.SteeringAngle = structMovingReturn.SteeringAngle;
				}
				else
				{
					P_2.SteeringAngle = array[0, 0];
				}
				if (P_0.AdaptiveMode)
				{
					P_2.SteeringAngle = array[0, 0];
				}
				P_2.Velocity = structMovingReturn.Velocity;
				P_2.Brake = structMovingReturn.Brake;
			}
			else
			{
				if (Math.Abs(array[1, 0]) > P_0.VelocityMax)
				{
					P_2.Velocity = (double)Math.Sign(array[1, 0]) * P_0.VelocityMax;
				}
				else
				{
					P_2.Velocity = array[1, 0];
				}
				P_2.SteeringAngle = array[0, 0];
				P_2.Brake = false;
			}
		}
		P_2.ForkChannel = ForkChannel.Undefined;
		P_2.LiftVelocity = 0.0;
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private StructMovingReturn no5lbuXLjg(StructMovingReturn P_0, StructMovingReturn P_1)
	{
		double accLimit = MotionConfig.AccLimit;
		double angleSpeedLimit = MotionConfig.AngleSpeedLimit;
		double cycleTime = MotionConfig.CycleTime;
		StructMovingReturn structMovingReturn = default(StructMovingReturn);
		structMovingReturn = P_1;
		if (P_1.Velocity > P_0.Velocity + accLimit * cycleTime)
		{
			structMovingReturn.Velocity = P_0.Velocity + accLimit * cycleTime;
		}
		else if (P_1.Velocity < P_0.Velocity - accLimit * cycleTime)
		{
			structMovingReturn.Velocity = P_0.Velocity - accLimit * cycleTime;
		}
		else
		{
			structMovingReturn.Velocity = P_1.Velocity;
		}
		if (P_1.SteeringAngle > P_0.SteeringAngle + angleSpeedLimit * cycleTime)
		{
			structMovingReturn.SteeringAngle = P_0.SteeringAngle + angleSpeedLimit * cycleTime;
		}
		else if (P_1.SteeringAngle < P_0.SteeringAngle - angleSpeedLimit * cycleTime)
		{
			structMovingReturn.SteeringAngle = P_0.SteeringAngle - angleSpeedLimit * cycleTime;
		}
		else
		{
			structMovingReturn.SteeringAngle = P_1.SteeringAngle;
		}
		return structMovingReturn;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetDistanceToEnd()
	{
		return f9AlFcFne4.DistanceToEnd;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool GetHasComplatedPath()
	{
		if (!f9AlFcFne4.IsCompleted)
		{
			return Jo2lQfU2cK.IsAdaptiveCompleted;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool GetHasComplatedFork()
	{
		return rYnlwf8Dkk.IsCompleted;
	}
}
