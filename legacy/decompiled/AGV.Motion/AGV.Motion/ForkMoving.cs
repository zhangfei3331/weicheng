using System;
using System.Runtime.CompilerServices;
using AGV.Motion.Filter;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class ForkMoving
{
	private bool? s43JENgO39;

	private bool gTtJlpvOb5;

	private ForkChannel ckGJblVKIk;

	private double CpSJWPJ8Pn;

	private double RfSJFopSJ3;

	private double EBvJwmliYn;

	private AverageFilter j8PJ7yH4Gi;

	private AverageFilter iYyJcAjMpr;

	private AverageFilter bgvJQTUYMN;

	private AverageFilter zXjJnNPkuJ;

	private PIDPositionController a4tJBumSiq;

	private PIDPositionController R5sJCxJGey;

	private PIDPositionController Rc1JpinIkm;

	private PIDPositionController OBMJa6jciu;

	private PIDPositionController klBJ2Clm6p;

	private PIDPositionController yjQJRtPbhM;

	private bool oO9J6OISlC;

	private int p1hJvhRH47;

	private bool rpmJqsVJek;

	private bool VJhJMeIxF1;

	private int NQpJy9Rk0m;

	public bool? ArmButtom
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (s43JENgO39 != value)
			{
				gTtJlpvOb5 = false;
			}
			s43JENgO39 = value;
		}
	}

	public bool IsCompleted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return gTtJlpvOb5;
		}
	}

	public ForkChannel Channel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			ckGJblVKIk = value;
		}
	}

	public double Position
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			CpSJWPJ8Pn = value;
		}
	}

	public double VelocityMax
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			RfSJFopSJ3 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ForkMoving()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		gTtJlpvOb5 = true;
		j8PJ7yH4Gi = new AverageFilter();
		iYyJcAjMpr = new AverageFilter();
		bgvJQTUYMN = new AverageFilter();
		zXjJnNPkuJ = new AverageFilter();
		a4tJBumSiq = new PIDPositionController();
		R5sJCxJGey = new PIDPositionController();
		Rc1JpinIkm = new PIDPositionController();
		OBMJa6jciu = new PIDPositionController();
		klBJ2Clm6p = new PIDPositionController();
		yjQJRtPbhM = new PIDPositionController();
		rpmJqsVJek = true;
		VJhJMeIxF1 = true;
		NQpJy9Rk0m = -MotionConfig.safe_additional_fork_stop;
		base._002Ector();
		GEuJ3EyBkq();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GEuJ3EyBkq()
	{
		bgvJQTUYMN.Enable(MotionConfig.enable_x_filter);
		iYyJcAjMpr.Enable(MotionConfig.enable_y_filter);
		j8PJ7yH4Gi.Enable(MotionConfig.enable_z_filter);
		zXjJnNPkuJ.Enable(MotionConfig.enable_c_filter);
		bgvJQTUYMN.filter_count_ = MotionConfig.x_filter_time;
		iYyJcAjMpr.filter_count_ = MotionConfig.y_filter_time;
		j8PJ7yH4Gi.filter_count_ = MotionConfig.z_filter_time;
		zXjJnNPkuJ.filter_count_ = MotionConfig.c_filter_time;
		double[] lift_up_pidve = MotionConfig.lift_up_pidve;
		double[] lift_down_pidve = MotionConfig.lift_down_pidve;
		double[] lift_frontback_pidve = MotionConfig.lift_frontback_pidve;
		double[] lift_leftright_pidve = MotionConfig.lift_leftright_pidve;
		double[] lift_tilt_pidve = MotionConfig.lift_tilt_pidve;
		double[] lift_clamp_pidve = MotionConfig.lift_clamp_pidve;
		a4tJBumSiq.IniController(lift_frontback_pidve[0], lift_frontback_pidve[1], lift_frontback_pidve[2], 1.0, lift_frontback_pidve[3], lift_frontback_pidve[4]);
		R5sJCxJGey.IniController(lift_leftright_pidve[0], lift_leftright_pidve[1], lift_leftright_pidve[2], 1.0, lift_leftright_pidve[3], lift_leftright_pidve[4]);
		Rc1JpinIkm.IniController(lift_up_pidve[0], lift_up_pidve[1], lift_up_pidve[2], 1.0, lift_up_pidve[3], lift_up_pidve[4]);
		OBMJa6jciu.IniController(lift_down_pidve[0], lift_down_pidve[1], lift_down_pidve[2], 1.0, lift_down_pidve[3], lift_down_pidve[4]);
		klBJ2Clm6p.IniController(lift_tilt_pidve[0], lift_tilt_pidve[1], lift_tilt_pidve[2], 1.0, lift_tilt_pidve[3], lift_tilt_pidve[4]);
		yjQJRtPbhM.IniController(lift_clamp_pidve[0], lift_clamp_pidve[1], lift_clamp_pidve[2], 1.0, lift_clamp_pidve[3], lift_clamp_pidve[4]);
		Rc1JpinIkm.SetFilterTime(MotionConfig.LiftUpSpeedFilter);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool SetReachForkPosition(ForkChannel channel, double position, double velocityMax)
	{
		if (ckGJblVKIk != channel || position != CpSJWPJ8Pn)
		{
			EBvJwmliYn = 0.0;
			NQpJy9Rk0m = 0;
		}
		ckGJblVKIk = channel;
		CpSJWPJ8Pn = position;
		RfSJFopSJ3 = velocityMax;
		if (channel != ForkChannel.Undefined)
		{
			gTtJlpvOb5 = false;
		}
		Logger.LogAGVInformation("运动控制", "货叉命令", ckGJblVKIk, "目标位置:", CpSJWPJ8Pn, "最大速度", RfSJFopSJ3);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Moving(StructMovingParameters movingParameters, out StructMovingReturn movingReturn)
	{
		if (MotionConfig.AGVType == AGVType.Carry)
		{
			return v5xJJQuFZc(movingParameters, out movingReturn);
		}
		if (MotionConfig.AGVType == AGVType.Reach || MotionConfig.AGVType == AGVType.CounterBalanced)
		{
			return JSSJdbOuQs(movingParameters, out movingReturn);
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
	private int v5xJJQuFZc(StructMovingParameters P_0, out StructMovingReturn P_1)
	{
		P_1 = default(StructMovingReturn);
		if (s43JENgO39 == true && P_0.ArmButtom)
		{
			gTtJlpvOb5 = true;
		}
		else if (s43JENgO39 == false && P_0.ArmTop)
		{
			gTtJlpvOb5 = true;
		}
		if (gTtJlpvOb5 || !s43JENgO39.HasValue || P_0.ForkStop)
		{
			P_1.ForkChannel = ForkChannel.Undefined;
			P_1.LiftVelocity = 0.0;
		}
		else
		{
			P_1.ForkChannel = ForkChannel.Z;
			if (s43JENgO39.Value)
			{
				P_1.LiftVelocity = -0.1;
			}
			else
			{
				P_1.LiftVelocity = 0.1;
			}
		}
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int JSSJdbOuQs(StructMovingParameters P_0, out StructMovingReturn P_1)
	{
		StructMovingReturn structMovingReturn = default(StructMovingReturn);
		double liftVelocity = 0.0;
		double num = 0.0;
		bgvJQTUYMN.Process(ref P_0.LiftPositionForX);
		iYyJcAjMpr.Process(ref P_0.LiftPositionForY);
		j8PJ7yH4Gi.Process(ref P_0.LiftPositionForZ);
		zXjJnNPkuJ.Process(ref P_0.LiftPositionForC);
		if (P_0.ForkStop)
		{
			NQpJy9Rk0m = -MotionConfig.safe_additional_fork_stop;
			structMovingReturn.LiftVelocity = liftVelocity;
			structMovingReturn.ForkChannel = ForkChannel.Undefined;
			P_1 = structMovingReturn;
			return 1;
		}
		if (Math.Abs(RfSJFopSJ3) < 0.001)
		{
			NQpJy9Rk0m = 0;
			structMovingReturn.LiftVelocity = liftVelocity;
			structMovingReturn.ForkChannel = ForkChannel.Undefined;
			P_1 = structMovingReturn;
			Logger.LogAGVInformation("运动控制,货叉运动2,速度受限");
			return 1;
		}
		if (NQpJy9Rk0m < MotionConfig.LiftChangeStopLoop)
		{
			NQpJy9Rk0m++;
			structMovingReturn.LiftVelocity = liftVelocity;
			structMovingReturn.ForkChannel = ForkChannel.Undefined;
			P_1 = structMovingReturn;
			Logger.LogAGVInformation("运动控制,货叉运动2,货叉切换", NQpJy9Rk0m);
			return 1;
		}
		bool isCompleted;
		if (ckGJblVKIk == ForkChannel.X)
		{
			liftVelocity = a4tJBumSiq.GetValue(CpSJWPJ8Pn, P_0.LiftPositionForX, out isCompleted, 100.0, MotionConfig.ForkClearVelocity);
			if (Math.Abs(liftVelocity) < MotionConfig.MinLiftSpeed)
			{
				liftVelocity = (double)Math.Sign(liftVelocity) * MotionConfig.MinLiftSpeed;
			}
			num = MotionConfig.MaxLiftAccX;
		}
		else if (ckGJblVKIk == ForkChannel.Y)
		{
			liftVelocity = R5sJCxJGey.GetValue(CpSJWPJ8Pn, P_0.LiftPositionForY, out isCompleted, 100.0, MotionConfig.ForkClearVelocity);
			if (Math.Abs(liftVelocity) < MotionConfig.MinLiftSpeed)
			{
				liftVelocity = (double)Math.Sign(liftVelocity) * MotionConfig.MinLiftSpeed;
			}
			num = MotionConfig.MaxLiftAccY;
		}
		else if (ckGJblVKIk == ForkChannel.Z)
		{
			if (rpmJqsVJek)
			{
				if (P_0.LiftPositionForZ > CpSJWPJ8Pn)
				{
					oO9J6OISlC = false;
				}
				else
				{
					oO9J6OISlC = true;
				}
				rpmJqsVJek = false;
			}
			if (oO9J6OISlC)
			{
				liftVelocity = Rc1JpinIkm.GetValue(CpSJWPJ8Pn, P_0.LiftPositionForZ, out isCompleted, 100.0, MotionConfig.ForkClearVelocity);
				if (Math.Abs(liftVelocity) < MotionConfig.MinLiftSpeed)
				{
					liftVelocity = (double)Math.Sign(liftVelocity) * MotionConfig.MinLiftSpeed;
				}
				liftVelocity = Math.Max(liftVelocity, 0.0);
			}
			else
			{
				liftVelocity = OBMJa6jciu.GetValue(CpSJWPJ8Pn, P_0.LiftPositionForZ, out isCompleted, 100.0, MotionConfig.ForkClearVelocity);
				if (Math.Abs(liftVelocity) < MotionConfig.MinLiftSpeed)
				{
					liftVelocity = (double)Math.Sign(liftVelocity) * MotionConfig.MinLiftSpeed;
				}
				liftVelocity = Math.Min(liftVelocity, 0.0);
			}
			num = MotionConfig.MaxLiftAccZ;
			if (liftVelocity == 0.0 && !gTtJlpvOb5)
			{
				p1hJvhRH47++;
			}
			else
			{
				p1hJvhRH47 = 0;
			}
			if (p1hJvhRH47 > 100)
			{
				p1hJvhRH47 = 0;
				oO9J6OISlC = !oO9J6OISlC;
			}
		}
		else if (ckGJblVKIk == ForkChannel.P)
		{
			liftVelocity = klBJ2Clm6p.GetValue(CpSJWPJ8Pn, P_0.LiftPositionForTilt, out isCompleted, 100.0, MotionConfig.ForkClearVelocity);
			num = MotionConfig.MaxLiftAccT;
		}
		else if (ckGJblVKIk == ForkChannel.C)
		{
			liftVelocity = yjQJRtPbhM.GetValue(CpSJWPJ8Pn, P_0.LiftPositionForC, out isCompleted, 100.0, MotionConfig.ForkClearVelocity);
			num = MotionConfig.MaxLiftAccC;
		}
		else
		{
			liftVelocity = 0.0;
			isCompleted = true;
		}
		if (isCompleted || ckGJblVKIk == ForkChannel.Undefined)
		{
			liftVelocity = 0.0;
			rpmJqsVJek = true;
			gTtJlpvOb5 = true;
			ckGJblVKIk = ForkChannel.Undefined;
		}
		liftVelocity = (double)Math.Sign(liftVelocity) * Math.Min(Math.Abs(liftVelocity), Math.Abs(RfSJFopSJ3));
		if (liftVelocity * EBvJwmliYn >= 0.0 && Math.Abs(liftVelocity) > Math.Abs(EBvJwmliYn) && (liftVelocity - EBvJwmliYn) * (double)Math.Sign(liftVelocity) > num * MotionConfig.CycleTime)
		{
			liftVelocity = EBvJwmliYn + num * MotionConfig.CycleTime * (double)Math.Sign(liftVelocity);
		}
		EBvJwmliYn = liftVelocity;
		structMovingReturn.LiftVelocity = liftVelocity;
		structMovingReturn.ForkChannel = ckGJblVKIk;
		if (VJhJMeIxF1)
		{
			Logger.LogAGVInformation("运动控制,货叉运动,通道,x方位置,y方向位置,z方向位置,输出速度,是否完成");
			VJhJMeIxF1 = false;
		}
		Logger.LogAGVInformation("运动控制", "货叉运动", ckGJblVKIk, P_0.LiftPositionForX, P_0.LiftPositionForY, P_0.LiftPositionForZ, liftVelocity, gTtJlpvOb5);
		P_1 = structMovingReturn;
		return 1;
	}
}
