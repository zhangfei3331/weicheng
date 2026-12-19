using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using AGV.Paths;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class MovingFollowPath
{
	private class MovingFollowPath_InitPath_nested
	{
		public StructMovingParameters LERbk6dMTi;

		public Path GFmbfnGr5Y;

		public bool wnDbO5Er5M;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public MovingFollowPath_InitPath_nested(StructMovingParameters P_0, Path P_1, bool P_2)
		{
			VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
			base._002Ector();
			LERbk6dMTi = P_0;
			GFmbfnGr5Y = P_1;
			wnDbO5Er5M = P_2;
		}
	}

	private int m3a33N6xcd;

	private bool GYJ3JX7IJi;

	private double d7u3dkIDrX;

	private bool CdF3EYpA3i;

	private double yjK3l5m450;

	private bool YxS3bNr6O0;

	private EnumAutoState I3i3WnNIWt;

	private bool ro63Fy6oos;

	private bool i7k3wGw2hX;

	private PathFinder LSe37X65w5;

	private MotionPathFinder rRj3caTehq;

	private AngleControlForSteeringWheel dPK3QUQNGB;

	private DeltaForLineSegment KMP3nHs9Ww;

	private DeltaForArcSegment Tia3BXcFNp;

	private StopMoving gOM3CxanXc;

	private int cPM3pokkpY;

	private IList<StructMovingReturn> X9t3aLtpgH;

	private IList<ISegment> Lrl329lBuL;

	private IList<ISegment> j803RsIPbu;

	private IList<double> VH336CO6MB;

	private VelocityServo fFt3vqt7NH;

	private VelocityServo FJO3ql8ZcZ;

	private PIDPositionController Vhk3MMQt7r;

	private PIDPositionController A783yLfvHx;

	private PIDAngleController R203NdqVmQ;

	private int Nox3IZBS1w;

	private double TOc3o7Jm98;

	private double gmd3rP3hvb;

	private bool qU235cxapp;

	private Path J3U3At8XB8;

	[CompilerGenerated]
	private double SYh3GSwu5R;

	[CompilerGenerated]
	private double PES3ufhw01;

	private double z7M3KaXS4w;

	private List<ISegment> E2F389sC0L;

	private bool HCr3hSh6K9;

	private ISegment tOB3ehWV4N;

	private Transform2D iKD3jA2gxy;

	public bool IsCompleted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ro63Fy6oos;
		}
	}

	public StructMovingReturn HistorySMR
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			while (X9t3aLtpgH.Count > 40)
			{
				X9t3aLtpgH.RemoveAt(0);
			}
			X9t3aLtpgH.Add(value);
		}
	}

	public double DistanceToEnd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return TOc3o7Jm98;
		}
	}

	public double SteeringError
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SYh3GSwu5R;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			SYh3GSwu5R = value;
		}
	}

	public double DirectionalError
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return PES3ufhw01;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			PES3ufhw01 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private ISegment FfxVNi2hF()
	{
		return Lrl329lBuL[cPM3pokkpY];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MovingFollowPath()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		m3a33N6xcd = 1;
		CdF3EYpA3i = true;
		I3i3WnNIWt = EnumAutoState.Completed;
		ro63Fy6oos = true;
		i7k3wGw2hX = true;
		LSe37X65w5 = new PathFinder(MotionConfig.derailment_dist, (Radian)MotionConfig.derailment_angle);
		rRj3caTehq = new MotionPathFinder(MotionConfig.derailment_dist, (Radian)MotionConfig.derailment_angle);
		dPK3QUQNGB = new AngleControlForSteeringWheel();
		KMP3nHs9Ww = new DeltaForLineSegment();
		Tia3BXcFNp = new DeltaForArcSegment();
		gOM3CxanXc = new StopMoving();
		X9t3aLtpgH = new List<StructMovingReturn>();
		fFt3vqt7NH = new VelocityServo(MotionConfig.SpeedKp, MotionConfig.SpeedKi, MotionConfig.SpeedKd, MotionConfig.Acceleration, MotionConfig.normal_deceleration, MotionConfig.MaxIntegral);
		FJO3ql8ZcZ = new VelocityServo(0.0, 0.0, 0.0, MotionConfig.Acceleration, MotionConfig.normal_deceleration, MotionConfig.MaxIntegral);
		Vhk3MMQt7r = new PIDPositionController();
		A783yLfvHx = new PIDPositionController();
		R203NdqVmQ = new PIDAngleController();
		E2F389sC0L = new List<ISegment>();
		base._002Ector();
		vYQkn1EV9();
		Logger.LogAGVInformation("运动控制,路径跟踪,曲线类型,最大速度,目标速度,速度指令,当前速度,舵角指令, 当前舵角, 抱闸输出, 舵轮位置误差,定向轮误差, 到路径段终点距离, 到路径终点距离,是否完成");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void vYQkn1EV9()
	{
		Vhk3MMQt7r.IniController(MotionConfig.PSDistanceKp, MotionConfig.PSADistanceKi, MotionConfig.PSADistanceKd, MotionConfig.PSMaxIntegral, 100.0, MotionConfig.ChangeSegmentsDistance);
		A783yLfvHx.IniController(MotionConfig.PSDistanceKp, MotionConfig.PSBDistanceKi, MotionConfig.PSBDistanceKd, MotionConfig.PSMaxIntegral, MotionConfig.PSCompleteVelocity, MotionConfig.PSReachDistance);
		R203NdqVmQ.IniController(MotionConfig.angle_pidve[0], MotionConfig.angle_pidve[1], MotionConfig.angle_pidve[2], 1.7, MotionConfig.angle_pidve[3], MotionConfig.angle_pidve[4]);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetError()
	{
		return m3a33N6xcd;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		m3a33N6xcd = 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void FollowPathSetSetIntegralSumToZero()
	{
		R203NdqVmQ.SetIntegralSumToZero();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Moving(StructMovingParameters movingParameters, StructMovingReturn oldSMR, out StructMovingReturn movingReturn)
	{
		if (MotionConfig.OdomType == OdomType.SteeringOdom)
		{
			Transform2D transform2D = new Transform2D(movingParameters.OdoArmPosture);
			Transform2D transform2D2 = new Transform2D(0.0 - movingParameters.Length, 0.0, 0.0);
			Transform2D transform2D3 = transform2D * transform2D2;
			movingParameters.OdoArmPosture = transform2D3.ToPosture();
		}
		return V3XOKm4XT(movingParameters, oldSMR, out movingReturn);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int J2eftMNxm(StructMovingParameters P_0, StructMovingReturn P_1, out StructMovingReturn P_2)
	{
		gOM3CxanXc.SetImmediatelyStop();
		gOM3CxanXc.Stop(brake_in: true, P_0.Velocity, P_0.SteeringAngle, out var brake_out, out var velocity_out);
		Nox3IZBS1w = 0;
		P_2 = P_1;
		P_2.Brake = brake_out;
		P_2.Velocity = velocity_out;
		P_2.ForkChannel = ForkChannel.Undefined;
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int V3XOKm4XT(StructMovingParameters P_0, StructMovingReturn P_1, out StructMovingReturn P_2)
	{
		StructMovingReturn structMovingReturn = default(StructMovingReturn);
		double num = 0.0;
		bool isCompleted = false;
		bool isCompleted2 = false;
		if (ro63Fy6oos)
		{
			Logger.LogAGVInformation("运动控制,信息,路径已完成");
			return J2eftMNxm(P_0, P_1, out P_2);
		}
		if (HCr3hSh6K9)
		{
			Logger.LogAGVInformation("运动控制,信息,正在设置路径");
			J2eftMNxm(P_0, P_1, out P_2);
			return 102760709;
		}
		if (cPM3pokkpY < 0)
		{
			I3i3WnNIWt = EnumAutoState.Completed;
			Logger.LogAGVInformation("运动控制,错误,不在路径上");
			J2eftMNxm(P_0, P_1, out P_2);
			return 103809282;
		}
		double steeringAngle = P_0.SteeringAngle;
		double num2;
		if (MotionConfig.steering_velocity)
		{
			num2 = P_0.Velocity;
		}
		else
		{
			double num3 = Math.Abs(Math.Cos(steeringAngle));
			if (num3 < 0.1)
			{
				num3 = 0.1;
			}
			num2 = P_0.Velocity / num3;
		}
		Posture posture = ((!P_0.RelativeAdaptiveMode) ? P_0.ArmPosture : P_0.OdoArmPosture);
		Posture posture2 = VtI0MLH8U(P_0, posture, steeringAngle);
		double num4 = aEEDuhs1b(posture2, Lrl329lBuL[cPM3pokkpY], j803RsIPbu[cPM3pokkpY], P_0.Length, YxS3bNr6O0, posture.Theata);
		double num5 = tyqTR8Uqb(posture2, Lrl329lBuL, j803RsIPbu, P_0.Length, YxS3bNr6O0, posture.Theata);
		double num6;
		if (Math.Abs(P_0.VelocityMax) <= 0.001 && Math.Abs(P_0.Velocity) < 0.1)
		{
			num6 = P_1.SteeringAngle;
		}
		else
		{
			if (I3i3WnNIWt == EnumAutoState.PositionServoB || I3i3WnNIWt == EnumAutoState.PositionServoA || I3i3WnNIWt == EnumAutoState.VelocityServo)
			{
				if (!YxS3bNr6O0)
				{
					bool flag = false;
					if (j803RsIPbu.Last() is LineSegment && j803RsIPbu.Last().Length > MotionConfig.AngleStageDist)
					{
						flag = true;
					}
					else if (j803RsIPbu.Count >= 2 && j803RsIPbu.Last() is LineSegment && j803RsIPbu[j803RsIPbu.Count - 2] is SplineSegment && Math.Abs((j803RsIPbu[j803RsIPbu.Count - 2] as SplineSegment)._equivalence_signed_radius) > 0.59)
					{
						flag = true;
					}
					num6 = ((!flag || !MotionConfig.AdjustTheta) ? dPK3QUQNGB.GetAngle(P_0, cPM3pokkpY, posture, posture2, MotionConfig.SeekLength, steeringAngle, num2, YxS3bNr6O0, j803RsIPbu[cPM3pokkpY], num5) : ((Math.Abs(num5) < 0.03) ? 0.0 : ((!(Math.Abs(num5) < MotionConfig.AngleStageDist)) ? dPK3QUQNGB.GetAngle(P_0, cPM3pokkpY, posture, posture2, MotionConfig.SeekLength, steeringAngle, num2, YxS3bNr6O0, j803RsIPbu[cPM3pokkpY], num5) : dPK3QUQNGB.GetAngle3(P_0, posture, num2, j803RsIPbu.Last().EndDirection, YxS3bNr6O0))));
				}
				else
				{
					num6 = dPK3QUQNGB.GetAngle(P_0, cPM3pokkpY, posture, posture2, MotionConfig.SeekLength, steeringAngle, num2, YxS3bNr6O0, j803RsIPbu[cPM3pokkpY], num5);
				}
			}
			else
			{
				num6 = dPK3QUQNGB.GetAngle(P_0, cPM3pokkpY, posture, posture2, MotionConfig.SeekLength, steeringAngle, num2, YxS3bNr6O0, j803RsIPbu[cPM3pokkpY], num5);
			}
			if (MotionConfig.AngleServo)
			{
				num6 = R203NdqVmQ.GetValue(num6, steeringAngle, P_0, I3i3WnNIWt, 100.0);
			}
		}
		int index = ((cPM3pokkpY >= Lrl329lBuL.Count - 1) ? cPM3pokkpY : (cPM3pokkpY + 1));
		int index2 = ((cPM3pokkpY != 0) ? (cPM3pokkpY - 1) : 0);
		double num7 = Math.Abs(new Point(posture2.X, posture2.Y).DistanceFrom(j803RsIPbu[cPM3pokkpY].Start));
		double num8 = BScsouCkM(P_0, num5, num7, num4, Lrl329lBuL[index2], Lrl329lBuL[cPM3pokkpY], Lrl329lBuL[index], num2);
		if (FfxVNi2hF() is LineSegment)
		{
			fFt3vqt7NH.SetAcceleration(MotionConfig.Acceleration);
			FJO3ql8ZcZ.SetAcceleration(MotionConfig.Acceleration);
		}
		else if (FfxVNi2hF() is ArcSegment)
		{
			fFt3vqt7NH.SetAcceleration(MotionConfig.AccelerationTurn);
			FJO3ql8ZcZ.SetAcceleration(MotionConfig.AccelerationTurn);
		}
		else
		{
			fFt3vqt7NH.SetAcceleration(MotionConfig.Acceleration);
			FJO3ql8ZcZ.SetAcceleration(MotionConfig.Acceleration);
		}
		bool brake_out;
		double velocity_out;
		if (P_0.Brake || Math.Abs(P_0.VelocityMax) <= 0.001)
		{
			gOM3CxanXc.Stop(P_0.Brake, P_0.Velocity, P_0.SteeringAngle, out brake_out, out velocity_out);
			fFt3vqt7NH.IniVelocityServo(num2, P_1.Velocity);
			if (brake_out)
			{
				Nox3IZBS1w = 0;
			}
		}
		else
		{
			brake_out = false;
			if (Nox3IZBS1w < MotionConfig.open_break_loop)
			{
				Nox3IZBS1w++;
				velocity_out = 0.0;
			}
			else
			{
				gOM3CxanXc.InitializeBrakeTime();
				gOM3CxanXc.InitializeVelocity(P_0.Velocity, P_1.Velocity);
				if (I3i3WnNIWt == EnumAutoState.VelocityServo)
				{
					if (!i7k3wGw2hX)
					{
						fFt3vqt7NH.IniVelocityServo(num2, P_1.Velocity);
						FJO3ql8ZcZ.IniVelocityServo(num2, P_1.Velocity);
					}
					num = num8 * (double)(YxS3bNr6O0 ? 1 : (-1));
					if (Math.Abs(P_0.SteeringAngle) > 0.5)
					{
						num = (1.0 + (Math.Abs(P_0.SteeringAngle) - 0.5) * MotionConfig.SteeringAngleCorrectionFactor) * num;
					}
					velocity_out = fFt3vqt7NH.GetValue(num2, num);
					num = FJO3ql8ZcZ.GetValue(num2, num);
					if ((velocity_out - num2) * (double)(YxS3bNr6O0 ? 1 : (-1)) > MotionConfig.MaxSpeedDiff)
					{
						velocity_out = num2 + MotionConfig.MaxSpeedDiff * (double)(YxS3bNr6O0 ? 1 : (-1));
					}
					i7k3wGw2hX = true;
				}
				else if (I3i3WnNIWt == EnumAutoState.PositionServoA)
				{
					double num9 = num4 + MotionConfig.PSAAdditionalDist;
					num = (VH336CO6MB[cPM3pokkpY].Equals(0.0) ? num9 : ((!(num9 < 0.0)) ? Math.Sqrt(2.0 * MotionConfig.end_point_deceleration * Math.Abs(num9) + VH336CO6MB[cPM3pokkpY] * VH336CO6MB[cPM3pokkpY]) : VH336CO6MB[cPM3pokkpY]));
					if ((num - num2) * (double)(YxS3bNr6O0 ? 1 : (-1)) > MotionConfig.MaxSpeedDiff)
					{
						num = num2 + MotionConfig.MaxSpeedDiff * (double)(YxS3bNr6O0 ? 1 : (-1));
					}
					if (MotionConfig.PSAdaptivePd)
					{
						if (num9 < 0.3 && Math.Abs(num2) < 0.3)
						{
							Vhk3MMQt7r.SetPd(0.0);
						}
						else
						{
							Vhk3MMQt7r.SetPd(Math.Abs(num2) * Math.Abs(num2) * MotionConfig.PSADistanceKd);
						}
					}
					velocity_out = Vhk3MMQt7r.GetValue(0.0, 0.0 - num, out isCompleted, 0.01, MotionConfig.PSClearVelocity, MotionConfig.ChangeSegmentsDistance) * (double)(YxS3bNr6O0 ? 1 : (-1));
					num = MotionConfig.PSDistanceKp * num * (double)(YxS3bNr6O0 ? 1 : (-1));
					if (MotionConfig.PSANoBack && velocity_out * (double)(YxS3bNr6O0 ? 1 : (-1)) < 0.0)
					{
						velocity_out = 0.0;
					}
					if (num4 < 0.0)
					{
						isCompleted = true;
					}
					if (Math.Abs(num2) > gmd3rP3hvb)
					{
						gmd3rP3hvb = Math.Abs(num2);
					}
					else if (Math.Abs(num2) < gmd3rP3hvb - MotionConfig.speed_servo_reinit_thres)
					{
						gmd3rP3hvb = Math.Abs(num2);
						fFt3vqt7NH.IniVelocityServo(num2, P_1.Velocity);
					}
					num8 = Math.Abs(FJO3ql8ZcZ.GetValue(num2, num8 * (double)(YxS3bNr6O0 ? 1 : (-1))));
					if (Math.Abs(velocity_out) > Math.Abs(num8) && (P_0.Velocity * velocity_out > 0.0 || Math.Abs(P_0.Velocity) < 0.05))
					{
						velocity_out = (double)Math.Sign(velocity_out) * Math.Abs(num8);
					}
					i7k3wGw2hX = false;
				}
				else if (I3i3WnNIWt == EnumAutoState.PositionServoB)
				{
					num = num4;
					if ((num - num2) * (double)(YxS3bNr6O0 ? 1 : (-1)) > MotionConfig.MaxSpeedDiff)
					{
						num = num2 + MotionConfig.MaxSpeedDiff * (double)(YxS3bNr6O0 ? 1 : (-1));
					}
					if (MotionConfig.PSAdaptivePd)
					{
						if (num4 < 0.3 && Math.Abs(num2) < 0.3)
						{
							Vhk3MMQt7r.SetPd(0.0);
						}
						else
						{
							Vhk3MMQt7r.SetPd(Math.Abs(num2) * Math.Abs(num2) * MotionConfig.PSADistanceKd);
						}
					}
					velocity_out = A783yLfvHx.GetValue(0.0, 0.0 - num, out isCompleted2, 0.01, MotionConfig.PSClearVelocity, MotionConfig.PSReachDistance) * (double)(YxS3bNr6O0 ? 1 : (-1));
					num = MotionConfig.PSDistanceKp * num * (double)(YxS3bNr6O0 ? 1 : (-1));
					if (Math.Abs(num2) > gmd3rP3hvb)
					{
						gmd3rP3hvb = Math.Abs(num2);
					}
					else if (Math.Abs(num2) < gmd3rP3hvb - MotionConfig.speed_servo_reinit_thres)
					{
						gmd3rP3hvb = Math.Abs(num2);
						fFt3vqt7NH.IniVelocityServo(num2, P_1.Velocity);
					}
					num8 = Math.Abs(FJO3ql8ZcZ.GetValue(num2, num8 * (double)(YxS3bNr6O0 ? 1 : (-1))));
					if (Math.Abs(velocity_out) > Math.Abs(num8) && (P_0.Velocity * velocity_out >= 0.0 || Math.Abs(P_0.Velocity) < 0.05))
					{
						velocity_out = (double)Math.Sign(velocity_out) * Math.Abs(num8);
					}
					i7k3wGw2hX = false;
				}
				else if (I3i3WnNIWt == EnumAutoState.AngleServo)
				{
					if (!i7k3wGw2hX)
					{
						fFt3vqt7NH.IniVelocityServo(num2, P_1.Velocity);
						FJO3ql8ZcZ.IniVelocityServo(num2, P_1.Velocity);
					}
					double num10 = (CdF3EYpA3i ? 0.0 : ((cPM3pokkpY > 0) ? VH336CO6MB[cPM3pokkpY - 1] : 0.0));
					num = num10;
					velocity_out = fFt3vqt7NH.GetValue(num2, Math.Min(num8, num10) * (double)(YxS3bNr6O0 ? 1 : (-1)));
					i7k3wGw2hX = true;
				}
				else
				{
					velocity_out = 0.0;
					i7k3wGw2hX = false;
				}
			}
		}
		string text = ((FfxVNi2hF() is LineSegment) ? "直线" : ((FfxVNi2hF() is ArcSegment) ? "圆弧" : ((!(FfxVNi2hF() is SplineSegment)) ? "未知" : "不停车转弯")));
		if (j803RsIPbu[cPM3pokkpY] is LineSegment)
		{
			DirectionalError = KMP3nHs9Ww.GetDistance(j803RsIPbu[cPM3pokkpY] as LineSegment, posture);
		}
		else if (j803RsIPbu[cPM3pokkpY] is ArcSegment)
		{
			DirectionalError = Tia3BXcFNp.GetDistance(j803RsIPbu[cPM3pokkpY] as ArcSegment, posture);
		}
		else
		{
			SplineSegment splineSegment = j803RsIPbu[cPM3pokkpY] as SplineSegment;
			DirectionalError = splineSegment.DistanceFrom(posture.GetPosition());
		}
		SteeringError = FfxVNi2hF().DistanceFrom(posture2.GetPosition());
		d7u3dkIDrX = ((Radian)num6 - steeringAngle).Value;
		VsS1Za9Gb(num4, num5, posture2, P_0, isCompleted, isCompleted2, P_1);
		Logger.LogAGVInformation("运动控制,路径跟踪", text, P_0.VelocityMax, num, velocity_out, num2, num6, P_0.SteeringAngle, brake_out, SteeringError, DirectionalError, num4, num5, ro63Fy6oos);
		structMovingReturn.Brake = brake_out;
		structMovingReturn.SteeringAngle = num6;
		if (!MotionConfig.steering_drive)
		{
			double num11 = Math.Abs(Math.Cos(steeringAngle));
			if (num11 < 0.1)
			{
				num11 = 0.1;
			}
			structMovingReturn.Velocity = velocity_out * num11;
		}
		else
		{
			structMovingReturn.Velocity = velocity_out;
		}
		P_2 = structMovingReturn;
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Posture VtI0MLH8U(StructMovingParameters P_0, Posture P_1, double P_2)
	{
		double theata;
		double y;
		if (YxS3bNr6O0)
		{
			theata = P_1.Theata + Math.Atan2(Math.Tan(P_2) * MotionConfig.SeekLength, P_0.Length);
			double x = P_1.X + MotionConfig.SeekLength * Math.Cos(P_1.Theata);
			y = P_1.Y + MotionConfig.SeekLength * Math.Sin(P_1.Theata);
			return new Posture(x, y, theata);
		}
		theata = P_1.Theata + Math.PI - Math.Atan2(Math.Tan(P_0.SteeringAngle) * P_0.Length, MotionConfig.SeekLength);
		double x2 = P_1.X + MotionConfig.SeekLength * Math.Cos(P_1.Theata + Math.PI);
		y = P_1.Y + MotionConfig.SeekLength * Math.Sin(P_1.Theata + Math.PI);
		return new Posture(x2, y, theata);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Posture xY5gWnw2C(StructMovingParameters P_0)
	{
		if (YxS3bNr6O0)
		{
			return P_0.ArmPosture;
		}
		return P_0.ArmPosture.Negative();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double tyqTR8Uqb(Posture P_0, IList<ISegment> P_1, IList<ISegment> P_2, double P_3, bool P_4, double P_5)
	{
		double num = aEEDuhs1b(P_0, P_1[cPM3pokkpY], P_2[cPM3pokkpY], P_3, P_4, P_5);
		for (int i = cPM3pokkpY + 1; i < P_1.Count; i++)
		{
			num = ((!(P_1[i] is ArcSegment) || !(P_2[i] is ArcSegment)) ? (num + P_1[i].Length) : (num + P_1[i].Length * Math.Pow((P_2[i] as ArcSegment).Radius * (P_2[i] as ArcSegment).Radius + P_3 * P_3, 0.5) / (P_1[i] as ArcSegment).Radius));
		}
		TOc3o7Jm98 = num;
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double Db5Ufd5Oq(Posture P_0, ISegment P_1, bool P_2, double P_3)
	{
		Point point = new Point(P_0.X, P_0.Y);
		if (P_1 is LineSegment)
		{
			LineSegment lineSegment = P_1 as LineSegment;
			double num = point.DistanceFrom(lineSegment.End);
			double d = Math.Abs(((P_1.End - point).Radian - lineSegment.EndDirection).Value);
			return num * Math.Cos(d);
		}
		if (P_1 is ArcSegment)
		{
			ArcSegment arcSegment = P_1 as ArcSegment;
			if (MotionConfig.turn_angle_first)
			{
				return P_3 * arcSegment.SignedRadius;
			}
			Radian radian = (P_0.GetPosition() - arcSegment.Center).Radian;
			return (arcSegment.EndDirection - Math.PI / 2.0 * (double)(arcSegment.Counterclockwise ? 1 : (-1)) - radian).Value * arcSegment.SignedRadius;
		}
		if (P_1 is SplineSegment)
		{
			return (P_1 as SplineSegment).DistanceToEnd(P_0.GetPosition());
		}
		return (P_1 as B_SplineSegments).DistanceToEnd(P_0.GetPosition());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double aEEDuhs1b(Posture P_0, ISegment P_1, ISegment P_2, double P_3, bool P_4, double P_5)
	{
		double num = 0.0;
		if (P_1 is ArcSegment && P_2 is ArcSegment)
		{
			bool counterclockwise = (P_2 as ArcSegment).Counterclockwise;
			Radian radian = (Radian)P_5 - Math.PI / 2.0 * (double)(counterclockwise ? 1 : (-1)) * (double)(P_4 ? 1 : (-1));
			num = (P_2.EndDirection - Math.PI / 2.0 * (double)(counterclockwise ? 1 : (-1)) - radian).Value;
			return Db5Ufd5Oq(P_0, P_1, P_4, num) * Math.Pow((P_2 as ArcSegment).Radius * (P_2 as ArcSegment).Radius + P_3 * P_3, 0.5) / (P_1 as ArcSegment).Radius;
		}
		return Db5Ufd5Oq(P_0, P_1, P_4, 0.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double BScsouCkM(StructMovingParameters P_0, double P_1, double P_2, double P_3, ISegment P_4, ISegment P_5, ISegment P_6, double P_7)
	{
		double num = P_0.VelocityMax;
		if (P_3 > MotionConfig.PSEnableDistance)
		{
			double num2 = 0.0;
			num2 = ((!VH336CO6MB[cPM3pokkpY].Equals(0.0)) ? Math.Sqrt(2.0 * MotionConfig.end_point_deceleration * Math.Abs(MotionConfig.PSEnableDistance) + VH336CO6MB[cPM3pokkpY] * VH336CO6MB[cPM3pokkpY]) : (MotionConfig.PSEnableDistance * MotionConfig.PSDistanceKp));
			double value = ((!(P_3 > MotionConfig.PSEnableDistance + Math.Abs(P_7) * MotionConfig.DelayTimeSpeed)) ? num2 : Math.Sqrt(num2 * num2 + 2.0 * MotionConfig.end_point_deceleration * (P_3 - MotionConfig.PSEnableDistance - Math.Abs(P_7) * MotionConfig.DelayTimeSpeed)));
			num = (double)Math.Sign(num) * Math.Min(Math.Abs(num), Math.Abs(value));
		}
		else if (!VH336CO6MB[cPM3pokkpY].Equals(0.0))
		{
			num = Math.Min(Math.Abs(num), Math.Sqrt(2.0 * MotionConfig.end_point_deceleration * Math.Abs(P_3) + VH336CO6MB[cPM3pokkpY] * VH336CO6MB[cPM3pokkpY]));
		}
		double num3 = ((!(P_4 is ArcSegment)) ? 100.0 : (P_4 as ArcSegment).Radius);
		double num4 = ((!(P_5 is ArcSegment)) ? 100.0 : (P_5 as ArcSegment).Radius);
		double num5 = ((!(P_6 is ArcSegment)) ? 100.0 : (P_6 as ArcSegment).Radius);
		if (num3 == 0.0)
		{
			num3 = 0.0001;
		}
		if (num4 == 0.0)
		{
			num4 = 0.0001;
		}
		if (num5 == 0.0)
		{
			num5 = 0.0001;
		}
		Math.Abs(Math.Asin(MotionConfig.SeekLength / num3) - Math.Asin(MotionConfig.SeekLength / num4));
		Math.Abs(Math.Asin(MotionConfig.SeekLength / num4) - Math.Asin(MotionConfig.SeekLength / num5));
		if (P_5 is ArcSegment)
		{
			num = Math.Min(num, 0.11 * Math.Abs(num4) + MotionConfig.MaxVelocityTurn);
		}
		else if (P_5 is SplineSegment)
		{
			double val = GKYtkv6Qq(P_5 as SplineSegment, P_3);
			num = Math.Min(num, val);
		}
		else if (P_5 is B_SplineSegments)
		{
			double val2 = ekbxXHQJB(P_5 as B_SplineSegments, P_3);
			num = Math.Min(num, val2);
		}
		if (P_0.AdaptiveMode || P_0.RelativeAdaptiveMode)
		{
			num = Math.Min(num, MotionConfig.AdaptiveSpeed);
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double ii4PipEHZ(ISegment P_0, ISegment P_1, double P_2)
	{
		double num = ((P_0 is ArcSegment) ? (P_0 as ArcSegment).SignedRadius : ((!(P_0 is SplineSegment)) ? 100.0 : 100.0));
		double num2 = ((P_1 is ArcSegment) ? (P_1 as ArcSegment).SignedRadius : ((!(P_1 is SplineSegment)) ? 100.0 : 100.0));
		if (num == 0.0)
		{
			num = 0.0001;
		}
		if (num2 == 0.0)
		{
			num2 = 0.0001;
		}
		double x = Math.Sqrt(num * num - MotionConfig.SeekLength * MotionConfig.SeekLength);
		double x2 = Math.Sqrt(num2 * num2 - MotionConfig.SeekLength * MotionConfig.SeekLength);
		return Math.Abs(Math.Atan2((double)Math.Sign(num) * P_2, x) - Math.Atan2((double)Math.Sign(num2) * P_2, x2));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VsS1Za9Gb(double P_0, double P_1, Posture P_2, StructMovingParameters P_3, bool P_4, bool P_5, StructMovingReturn P_6)
	{
		Logger.LogAGVInformation("运动控制,test,", I3i3WnNIWt, cPM3pokkpY, P_3.AdaptiveMode);
		double num = 0.0;
		if (MotionConfig.steering_velocity)
		{
			num = P_3.Velocity;
		}
		else
		{
			double num2 = Math.Abs(Math.Cos(P_3.SteeringAngle));
			if (num2 < 0.1)
			{
				num2 = 0.1;
			}
			num = P_3.Velocity / num2;
		}
		if (I3i3WnNIWt == EnumAutoState.VelocityServo)
		{
			if (cPM3pokkpY < Lrl329lBuL.Count - 1)
			{
				if (Math.Abs(ii4PipEHZ(Lrl329lBuL[cPM3pokkpY], Lrl329lBuL[cPM3pokkpY + 1], P_3.Length)) > MotionConfig.AngleSaltation * Math.PI / 180.0 || P_3.AdaptiveMode || P_3.RelativeAdaptiveMode)
				{
					if (P_0 < MotionConfig.PSEnableDistance)
					{
						I3i3WnNIWt = EnumAutoState.PositionServoA;
						fFt3vqt7NH.IniVelocityServo(num, P_6.Velocity);
						FJO3ql8ZcZ.IniVelocityServo(num, P_6.Velocity);
						gmd3rP3hvb = 100.0;
					}
				}
				else if (P_0 < MotionConfig.ChangeSegmentsDistance)
				{
					cPM3pokkpY++;
				}
			}
			else if (P_1 < MotionConfig.PSEnableDistance)
			{
				if (!GYJ3JX7IJi)
				{
					I3i3WnNIWt = EnumAutoState.PositionServoA;
					fFt3vqt7NH.IniVelocityServo(num, P_6.Velocity);
					FJO3ql8ZcZ.IniVelocityServo(num, P_6.Velocity);
					gmd3rP3hvb = 100.0;
				}
				else
				{
					I3i3WnNIWt = EnumAutoState.PositionServoB;
					fFt3vqt7NH.IniVelocityServo(num, P_6.Velocity);
					FJO3ql8ZcZ.IniVelocityServo(num, P_6.Velocity);
					gmd3rP3hvb = 100.0;
				}
			}
		}
		else if (I3i3WnNIWt == EnumAutoState.PositionServoA)
		{
			if (!P_4)
			{
				return;
			}
			if (cPM3pokkpY == Lrl329lBuL.Count - 1)
			{
				I3i3WnNIWt = EnumAutoState.Completed;
				ro63Fy6oos = true;
				return;
			}
			if (FfxVNi2hF() is ArcSegment || j803RsIPbu[cPM3pokkpY + 1] is ArcSegment || P_3.AdaptiveMode || P_3.RelativeAdaptiveMode)
			{
				I3i3WnNIWt = EnumAutoState.AngleServo;
			}
			else
			{
				I3i3WnNIWt = EnumAutoState.VelocityServo;
			}
			cPM3pokkpY++;
		}
		else if (I3i3WnNIWt == EnumAutoState.AngleServo)
		{
			if (Math.Abs(P_3.VelocityMax) > 0.001 || Math.Abs(num) >= 0.1)
			{
				Math.Abs((Lrl329lBuL[cPM3pokkpY].StartDirection - (Radian)P_2.Theata).Value);
				if (Math.Abs(d7u3dkIDrX) < MotionConfig.AngleSaltation * Math.PI / 180.0)
				{
					CdF3EYpA3i = false;
					I3i3WnNIWt = EnumAutoState.VelocityServo;
					fFt3vqt7NH.IniVelocityServo(num, P_6.Velocity);
					yjK3l5m450 = 0.0;
				}
				yjK3l5m450 += 1.0;
			}
		}
		else
		{
			if (I3i3WnNIWt != EnumAutoState.PositionServoB || !P_5)
			{
				return;
			}
			if (cPM3pokkpY == Lrl329lBuL.Count - 1)
			{
				I3i3WnNIWt = EnumAutoState.Completed;
				ro63Fy6oos = true;
				return;
			}
			if (FfxVNi2hF() is ArcSegment || j803RsIPbu[cPM3pokkpY + 1] is ArcSegment)
			{
				I3i3WnNIWt = EnumAutoState.AngleServo;
			}
			else
			{
				I3i3WnNIWt = EnumAutoState.VelocityServo;
			}
			cPM3pokkpY++;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double XDZYnhaw1(SplineSegment P_0)
	{
		double num = Math.Abs(P_0._equivalence_signed_radius);
		double num2 = Math.Sqrt(num * num - MotionConfig.SeekLength * MotionConfig.SeekLength);
		double val = MotionConfig.spline_velocity * Math.Min(P_0.k0, P_0.k1) / 4.0;
		double val2;
		if (MotionConfig.is_spline_high_speed)
		{
			double num3 = Math.Abs((P_0.EndDirection - P_0.StartDirection).Value);
			val2 = ((!(num3 > 1.4707963267948965) || !(num3 < 1.5907963267948966)) ? Math.Sqrt(MotionConfig.max_spline_acc * Math.Sqrt(num2 * num2 + MotionConfig.SeekLength * MotionConfig.SeekLength)) : 2.0);
		}
		else
		{
			val2 = Math.Sqrt(MotionConfig.max_spline_acc * Math.Sqrt(num2 * num2 + MotionConfig.SeekLength * MotionConfig.SeekLength));
		}
		return Math.Min(val, val2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double GKYtkv6Qq(SplineSegment P_0, double P_1)
	{
		double num = Math.Abs(P_0._equivalence_signed_radius);
		double num2 = Math.Sqrt(num * num - MotionConfig.SeekLength * MotionConfig.SeekLength);
		double num3 = MotionConfig.spline_velocity * P_0.k0 / 4.0;
		double num4 = MotionConfig.spline_velocity * P_0.k1 / 4.0;
		double num5 = P_1 / P_0.Length;
		double num6 = 1.0 - num5;
		double val = Math.Max(num5 * num3 + num6 * num4, 0.1);
		double val2;
		if (MotionConfig.is_spline_high_speed)
		{
			double num7 = Math.Abs((P_0.EndDirection - P_0.StartDirection).Value);
			val2 = ((!(num7 > 1.4707963267948965) || !(num7 < 1.5907963267948966)) ? Math.Sqrt(MotionConfig.max_spline_acc * Math.Sqrt(num2 * num2 + MotionConfig.SeekLength * MotionConfig.SeekLength)) : 2.0);
		}
		else
		{
			val2 = Math.Sqrt(MotionConfig.max_spline_acc * Math.Sqrt(num2 * num2 + MotionConfig.SeekLength * MotionConfig.SeekLength));
		}
		return Math.Min(val, val2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double ekbxXHQJB(B_SplineSegments P_0, double P_1)
	{
		int index = (int)(P_1 / P_0.Length) * P_0.bsplinecountnum;
		double b_SplineCurvature = P_0.GetB_SplineCurvature(index);
		double spline_velocity = MotionConfig.spline_velocity;
		double num = 0.8;
		double num2 = 0.5;
		double num3 = 9.8 * num * num2 / (spline_velocity * spline_velocity);
		if (Math.Abs(b_SplineCurvature) >= 0.0 && Math.Abs(b_SplineCurvature) < num3)
		{
			return spline_velocity;
		}
		return spline_velocity * Math.Sqrt(num3 / Math.Abs(b_SplineCurvature));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int InitializePath(StructMovingParameters movingParameters, Path path, bool is_high_accuracy)
	{
		if (path == null)
		{
			ro63Fy6oos = true;
			I3i3WnNIWt = EnumAutoState.Completed;
			Logger.LogAGVInformation("运动控制,信息,路径为空");
			return 1;
		}
		if (path.Segments.Count == 0)
		{
			Logger.LogAGVInformation("运动控制,错误,路径为空");
			ro63Fy6oos = true;
			I3i3WnNIWt = EnumAutoState.Completed;
			return 1;
		}
		tOB3ehWV4N = null;
		if (HCr3hSh6K9)
		{
			Logger.LogAGVInformation("运动控制,错误,路径还未完成设置");
			return 102760709;
		}
		if (!ro63Fy6oos)
		{
			Logger.LogAGVInformation("运动控制,错误,尚未行驶至路径终点，强制下发新路径");
		}
		if (movingParameters.AdaptiveMode || movingParameters.RelativeAdaptiveMode)
		{
			return i4W41OWkX(movingParameters, path, is_high_accuracy);
		}
		qU235cxapp = false;
		return XwNmNGeE2(movingParameters, path, is_high_accuracy);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void kd6iFVurQ(StructMovingParameters P_0, out Transform2D P_1, out Transform2D P_2)
	{
		P_1 = new Transform2D(P_0.OdoArmPosture);
		P_2 = new Transform2D(P_0.TargetPosture);
		if (MotionConfig.OdomType == OdomType.SteeringOdom)
		{
			Transform2D transform2D = new Transform2D(0.0 - P_0.Length, 0.0, 0.0);
			Transform2D transform2D2 = P_1;
			P_1 = transform2D2 * transform2D;
			P_2 = P_1 * transform2D2.Inverse() * P_2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int Pj29x93Tb(StructMovingParameters P_0, Path P_1, Transform2D P_2, out Transform2D P_3)
	{
		Point end = P_1.Segments.Last().End;
		Transform2D transform2D = new Transform2D(P_0.ArmPosture);
		Transform2D transform2D2 = new Transform2D(end.X, end.Y, P_1.Segments.Last().EndDirection.Value + Math.PI);
		Transform2D transform2D3 = transform2D.Inverse() * transform2D2;
		Transform2D transform2D4 = new Transform2D(transform2D3.x, transform2D3.y, transform2D3.theta);
		P_3 = new Transform2D(0.0, 0.0, 0.0);
		Logger.LogAGVInformation(",运动控制,当前位姿", P_0.ArmPosture);
		Logger.LogAGVInformation(",运动控制,路径终点", transform2D2);
		Logger.LogAGVInformation(",运动控制,相对路径终点", transform2D3);
		Logger.LogAGVInformation(",运动控制,感知路径终点", P_0.RelativeTargetPosture);
		Logger.LogAGVInformation(",运动控制,调整掩码", P_0.RelativeAdaptiveMask);
		if (P_0.RelativeAdaptiveMask.Contains("X"))
		{
			if (MotionConfig.RelativeAdaptiveXThres < P_0.RelativeTargetPosture.X - transform2D3.x)
			{
				return 104859908;
			}
			if (0.0 - MotionConfig.RelativeAdaptiveNegXThres > P_0.RelativeTargetPosture.X - transform2D3.x)
			{
				return 104859908;
			}
			transform2D4.x = P_0.RelativeTargetPosture.X;
		}
		if (P_0.RelativeAdaptiveMask.Contains("Y"))
		{
			if (MotionConfig.RelativeAdaptiveYThres < Math.Abs(P_0.RelativeTargetPosture.Y - transform2D3.y))
			{
				return 104859909;
			}
			transform2D4.y = P_0.RelativeTargetPosture.Y;
		}
		if (P_0.RelativeAdaptiveMask.Contains("T"))
		{
			if (MotionConfig.RelativeAdaptiveTThres < Math.Abs(P_0.RelativeTargetPosture.Theata - transform2D3.theta))
			{
				return 104859910;
			}
			transform2D4.theta = P_0.RelativeTargetPosture.Theata;
		}
		Transform2D transform2D5 = new Transform2D(MotionConfig.AutoAdjustForkLength, 0.0, 0.0);
		P_3 = P_2 * transform2D4 * transform2D5;
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int i4W41OWkX(StructMovingParameters P_0, Path P_1, bool P_2)
	{
		Transform2D transform2D = new Transform2D(P_0.ArmPosture);
		kd6iFVurQ(P_0, out var transform2D2, out var transform2D3);
		double adaptiveOffset = P_0.AdaptiveOffset;
		Point end = P_1.Segments.Last().End;
		Transform2D transform2D4 = new Transform2D(end.X, end.Y, P_1.Segments.Last().EndDirection.Value + Math.PI);
		if (!qU235cxapp)
		{
			if (P_0.RelativeAdaptiveMode)
			{
				ErrorCode errorCode = (ErrorCode)Pj29x93Tb(P_0, P_1, transform2D2, out transform2D3);
				if (errorCode != ErrorCode.Success)
				{
					return (int)errorCode;
				}
			}
			if (!(P_1.Segments.Last() is LineSegment))
			{
				Logger.LogAGVInformation("运动控制,错误,自适应不支持最后一段路径不为直线");
				ro63Fy6oos = true;
				I3i3WnNIWt = EnumAutoState.Completed;
				return 104859906;
			}
			if (P_1.Forward)
			{
				Logger.LogAGVInformation("运动控制,错误,自适应不支持前进");
				ro63Fy6oos = true;
				I3i3WnNIWt = EnumAutoState.Completed;
				return 104859906;
			}
			Logger.LogAGVInformation(",运动控制,自适应,目标1相对车辆位姿", transform2D2.Inverse() * transform2D3.Inverse());
			Transform2D transform2D5 = transform2D3.Inverse() * transform2D2;
			double num = transform2D5.ShiftLength();
			Logger.LogAGVInformation(",运动控制,自适应,调整距离", num);
			if (Math.Abs(transform2D5.y) > num * MotionConfig.MaxAdaptiveY + MotionConfig.AdaptiveAccuracy)
			{
				Logger.LogAGVInformation(",运动控制,错误,自适应偏移过大");
				return 104859907;
			}
			if (Math.Abs(transform2D5.theta) > MotionConfig.MaxAdaptiveY)
			{
				Logger.LogAGVInformation(",运动控制,错误,自适应角度偏移过大");
				return 104859910;
			}
			Posture pos = new Posture(0.0 - MotionConfig.AutoAdjustForkLength - adaptiveOffset, 0.0, 0.0);
			iKD3jA2gxy = transform2D3 * new Transform2D(pos);
			Transform2D transform2D6 = transform2D2.Inverse() * iKD3jA2gxy;
			_ = transform2D.Inverse() * transform2D4;
			Transform2D transform2D7 = transform2D6;
			Transform2D transform2D8 = transform2D2 * transform2D7;
			Transform2D transform2D9 = transform2D7.Inverse();
			Point start = transform2D8.Transform(new Point(transform2D9.x, 0.0));
			Point end2 = transform2D8.Transform(new Point(MotionConfig.AutoAdjustForkLength + adaptiveOffset, 0.0));
			Point start2 = iKD3jA2gxy.Transform(new Point(MotionConfig.AutoAdjustForkLength + adaptiveOffset, 0.0));
			IList<ISegment> list = new List<ISegment>();
			if (num < 0.4)
			{
				list.Insert(0, new LineSegment(iKD3jA2gxy.Transform(new Point(transform2D9.x, 0.0)), new Point(iKD3jA2gxy.x, iKD3jA2gxy.y)));
			}
			else
			{
				list.Insert(0, new LineSegment(start, end2));
				list.Insert(1, new LineSegment(start2, new Point(iKD3jA2gxy.x, iKD3jA2gxy.y)));
			}
			J3U3At8XB8 = new Path(forward: false, list);
			Point position = transform2D2.ToPosture().GetPosition();
			Transform2D transform2D10 = transform2D2 * transform2D.Inverse() * transform2D4;
			Point end3 = position + new Vector(transform2D6.ShiftLength() + MotionConfig.AutoAdjustForkLength + adaptiveOffset, new Radian(transform2D10.theta + Math.PI));
			tOB3ehWV4N = new LineSegment(position, end3);
			qU235cxapp = true;
		}
		else if (z7M3KaXS4w != P_0.AdaptiveOffset)
		{
			Transform2D transform2D11 = new Transform2D(z7M3KaXS4w - P_0.AdaptiveOffset, 0.0, 0.0);
			iKD3jA2gxy *= transform2D11;
			Logger.LogAGVInformation(",运动控制,目标位置2", iKD3jA2gxy);
			Transform2D transform2D12 = transform2D2.Inverse() * iKD3jA2gxy;
			Transform2D transform2D13 = transform2D12.Inverse();
			Point start3 = iKD3jA2gxy.Transform(new Point(transform2D13.x, 0.0));
			IList<ISegment> list2 = new List<ISegment>();
			list2.Insert(0, new LineSegment(start3, new Point(iKD3jA2gxy.x, iKD3jA2gxy.y)));
			J3U3At8XB8 = new Path(forward: false, list2);
			Point position2 = transform2D2.ToPosture().GetPosition();
			Transform2D transform2D14 = transform2D2 * transform2D.Inverse() * transform2D4;
			Point end4 = position2 + new Vector(transform2D12.ShiftLength() + MotionConfig.AutoAdjustForkLength + adaptiveOffset, new Radian(transform2D14.theta + Math.PI));
			tOB3ehWV4N = new LineSegment(position2, end4);
		}
		z7M3KaXS4w = P_0.AdaptiveOffset;
		if (MotionConfig.OdomType == OdomType.SteeringOdom)
		{
			P_0.OdoArmPosture = transform2D2.ToPosture();
		}
		P_0.ArmPosture = P_0.OdoArmPosture;
		return XwNmNGeE2(P_0, J3U3At8XB8, _0020: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int XwNmNGeE2(StructMovingParameters P_0, Path P_1, bool P_2)
	{
		if (P_0.AdaptiveMode || P_0.RelativeAdaptiveMode)
		{
			E2F389sC0L.Clear();
			for (int i = 0; i < P_1.Segments.Count; i++)
			{
				E2F389sC0L.Add(P_1.Segments[i]);
			}
		}
		else
		{
			E2F389sC0L.Clear();
			E2F389sC0L.Add(P_1.Segments[0]);
			int num = 0;
			for (int j = 1; j < P_1.Segments.Count; j++)
			{
				if (P_1.Segments[j].Length == 0.0)
				{
					continue;
				}
				if (E2F389sC0L[num] is LineSegment && P_1.Segments[j] is LineSegment)
				{
					if (E2F389sC0L[num].End.Equals(P_1.Segments[j].Start) && Math.Abs((E2F389sC0L[num].EndDirection - P_1.Segments[j].StartDirection).Value) < 0.001)
					{
						E2F389sC0L[num] = new LineSegment(E2F389sC0L[num].Start, P_1.Segments[j].End);
						continue;
					}
					if (Math.Abs((E2F389sC0L[num].EndDirection - P_1.Segments[j].StartDirection).Value) > Math.PI / 4.0)
					{
						Logger.LogAGVInformation("运动控制,错误,第", j, "段路径与前一段路径同为直线，但方向不同");
						return 103809283;
					}
				}
				E2F389sC0L.Add(P_1.Segments[j]);
				num++;
			}
		}
		HCr3hSh6K9 = true;
		ro63Fy6oos = false;
		return dwKZpp389(new MovingFollowPath_InitPath_nested(P_0, P_1, P_2));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int dwKZpp389(object P_0)
	{
		MovingFollowPath_InitPath_nested obj = P_0 as MovingFollowPath_InitPath_nested;
		bool wnDbO5Er5M = obj.wnDbO5Er5M;
		Path gFmbfnGr5Y = obj.GFmbfnGr5Y;
		StructMovingParameters lERbk6dMTi = obj.LERbk6dMTi;
		I3i3WnNIWt = EnumAutoState.AngleServo;
		TOc3o7Jm98 = 10000.0;
		GYJ3JX7IJi = wnDbO5Er5M;
		CdF3EYpA3i = true;
		Logger.LogAGVInformation("运动控制,路径命令", gFmbfnGr5Y);
		YxS3bNr6O0 = gFmbfnGr5Y.Forward;
		j803RsIPbu = new List<ISegment>();
		bool flag = false;
		for (int i = 0; i < E2F389sC0L.Count; i++)
		{
			if (flag)
			{
				flag = false;
				continue;
			}
			if (i == 0 && E2F389sC0L.Count >= 2 && E2F389sC0L[i] is ArcSegment && E2F389sC0L[i + 1] is LineSegment)
			{
				LineSegment lineSegment = E2F389sC0L[i + 1] as LineSegment;
				ArcSegment arcSegment = E2F389sC0L[i] as ArcSegment;
				double num = Math.Abs((arcSegment.EndDirection - arcSegment.StartDirection).Value);
				bool flag2 = arcSegment.Radius >= MotionConfig.min_spline_radius && arcSegment.Radius < 3.0 && num < 1.7278759594743864;
				bool num2 = YxS3bNr6O0 && lineSegment.Length > arcSegment.Radius * 1.2;
				bool flag3 = !YxS3bNr6O0 && lineSegment.Length > arcSegment.Radius * 1.2 + MotionConfig.spline_back_minimum_dist;
				if ((num2 || flag3) && flag2)
				{
					double num3 = (0.0 - arcSegment.Radius) * 1.2;
					Vector vector = new Vector(num3 * Math.Cos(arcSegment.StartDirection.Value), num3 * Math.Sin(arcSegment.StartDirection.Value));
					Point point = arcSegment.Start + vector;
					num3 = lineSegment.Length - arcSegment.Radius * 1.2;
					vector = new Vector(num3 * Math.Cos(lineSegment.EndDirection.Value), num3 * Math.Sin(lineSegment.EndDirection.Value));
					Point start = lineSegment.End - vector;
					Posture start_pos = new Posture(point.X, point.Y, arcSegment.StartDirection.Value);
					Posture end_pos = new Posture(start.X, start.Y, lineSegment.EndDirection.Value);
					SplineSegment splineSegment = new SplineSegment(start_pos, end_pos, arcSegment.Radius);
					if (splineSegment._is_valid)
					{
						j803RsIPbu.Add(splineSegment);
						j803RsIPbu.Add(new LineSegment(start, lineSegment.End));
						flag = true;
						continue;
					}
				}
			}
			if (i > 0 && i < E2F389sC0L.Count - 1 && E2F389sC0L[i - 1] is LineSegment && E2F389sC0L[i] is ArcSegment && E2F389sC0L[i + 1] is LineSegment)
			{
				ArcSegment arcSegment2 = E2F389sC0L[i] as ArcSegment;
				LineSegment lineSegment2 = E2F389sC0L[i - 1] as LineSegment;
				LineSegment lineSegment3 = E2F389sC0L[i + 1] as LineSegment;
				double num4 = Math.Abs((arcSegment2.EndDirection - arcSegment2.StartDirection).Value);
				bool flag4 = lineSegment2.Length > arcSegment2.Radius * 1.2 && arcSegment2.Radius >= MotionConfig.min_spline_radius && arcSegment2.Radius < 3.0 && num4 < 1.7278759594743864;
				bool num5 = YxS3bNr6O0 && lineSegment3.Length > arcSegment2.Radius * 1.2;
				bool flag5 = !YxS3bNr6O0 && lineSegment3.Length > arcSegment2.Radius * 1.2 + MotionConfig.spline_back_minimum_dist;
				if ((num5 || flag5) && flag4)
				{
					double num6 = lineSegment2.Length - arcSegment2.Radius * 1.2;
					Vector vector2 = new Vector(num6 * Math.Cos(lineSegment2.EndDirection.Value), num6 * Math.Sin(lineSegment2.EndDirection.Value));
					Point end = lineSegment2.Start + vector2;
					num6 = lineSegment3.Length - arcSegment2.Radius * 1.2;
					vector2 = new Vector(num6 * Math.Cos(lineSegment3.EndDirection.Value), num6 * Math.Sin(lineSegment3.EndDirection.Value));
					Point start2 = lineSegment3.End - vector2;
					Posture start_pos2 = new Posture(end.X, end.Y, lineSegment2.EndDirection.Value);
					Posture end_pos2 = new Posture(start2.X, start2.Y, lineSegment3.EndDirection.Value);
					SplineSegment splineSegment2 = new SplineSegment(start_pos2, end_pos2, arcSegment2.Radius);
					if (splineSegment2._is_valid)
					{
						if (j803RsIPbu.Count < 3)
						{
							j803RsIPbu.RemoveAt(i - 1);
							j803RsIPbu.Add(new LineSegment(lineSegment2.Start, end));
							j803RsIPbu.Add(splineSegment2);
							j803RsIPbu.Add(new LineSegment(start2, lineSegment3.End));
							flag = true;
							continue;
						}
						SplineSegment obj2 = splineSegment2.GetEquivalenceSegment(MotionConfig.SeekLength) as SplineSegment;
						Point start3 = j803RsIPbu.Last().Start;
						if (obj2.ReferenceSteeringAngle(SplineSegment.DirectionalToSteering(new Posture(start3.X, start3.Y, j803RsIPbu.Last().StartDirection.Value), MotionConfig.SeekLength).GetPosition()) < MotionConfig.AngleSaltation * Math.PI / 180.0)
						{
							j803RsIPbu.RemoveAt(i - 1);
							j803RsIPbu.Add(new LineSegment(lineSegment2.Start, end));
							j803RsIPbu.Add(splineSegment2);
							j803RsIPbu.Add(new LineSegment(start2, lineSegment3.End));
							flag = true;
							continue;
						}
					}
				}
			}
			if (i > 0 && i == E2F389sC0L.Count - 1 && MotionConfig.all_spline && E2F389sC0L[i - 1] is LineSegment && E2F389sC0L[i] is ArcSegment && YxS3bNr6O0)
			{
				ArcSegment arcSegment3 = E2F389sC0L[i] as ArcSegment;
				LineSegment lineSegment4 = E2F389sC0L[i - 1] as LineSegment;
				double num7 = Math.Abs((arcSegment3.EndDirection - arcSegment3.StartDirection).Value);
				if (lineSegment4.Length > arcSegment3.Radius * 1.2 && arcSegment3.Radius >= MotionConfig.min_spline_radius && arcSegment3.Radius < 1.6 && num7 < 1.7278759594743864)
				{
					double num8 = lineSegment4.Length - arcSegment3.Radius * 1.2;
					Vector vector3 = new Vector(num8 * Math.Cos(lineSegment4.EndDirection.Value), num8 * Math.Sin(lineSegment4.EndDirection.Value));
					Point point2 = lineSegment4.Start + vector3;
					Posture start_pos3 = new Posture(point2.X, point2.Y, lineSegment4.EndDirection.Value);
					Posture end_pos3 = new Posture(arcSegment3.End.X, arcSegment3.End.Y, arcSegment3.EndDirection.Value);
					SplineSegment splineSegment3 = new SplineSegment(start_pos3, end_pos3, arcSegment3.Radius);
					if (splineSegment3._is_valid)
					{
						if (j803RsIPbu.Count < 3)
						{
							j803RsIPbu.RemoveAt(i - 1);
							j803RsIPbu.Add(new LineSegment(lineSegment4.Start, point2));
							j803RsIPbu.Add(splineSegment3);
							flag = true;
							continue;
						}
						SplineSegment obj3 = splineSegment3.GetEquivalenceSegment(MotionConfig.SeekLength) as SplineSegment;
						Point start4 = j803RsIPbu.Last().Start;
						if (obj3.ReferenceSteeringAngle(SplineSegment.DirectionalToSteering(new Posture(start4.X, start4.Y, j803RsIPbu.Last().StartDirection.Value), MotionConfig.SeekLength).GetPosition()) < MotionConfig.AngleSaltation * Math.PI / 180.0)
						{
							j803RsIPbu.RemoveAt(i - 1);
							Vector vector4 = start4 - arcSegment3.Start;
							Vector vector5 = point2 - arcSegment3.Start;
							if (vector4.Length > vector5.Length)
							{
								j803RsIPbu.Add(new LineSegment(start4, point2));
							}
							j803RsIPbu.Add(splineSegment3);
							flag = true;
							continue;
						}
					}
				}
			}
			j803RsIPbu.Add(E2F389sC0L[i]);
		}
		Lrl329lBuL = j803RsIPbu.Select([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return item.GetEquivalenceSegment(MotionConfig.SeekLength);
		}).ToArray();
		VH336CO6MB = new double[j803RsIPbu.Count];
		VH336CO6MB[j803RsIPbu.Count - 1] = 0.0;
		double num9 = Lrl329lBuL.Last().Length;
		for (int num10 = j803RsIPbu.Count - 2; num10 >= 0; num10--)
		{
			double num11 = 100.0;
			double num12 = 100.0;
			if (VH336CO6MB[num10 + 1].Equals(0.0))
			{
				num11 = ((!(Lrl329lBuL[num10 + 1].Length < MotionConfig.PSEnableDistance)) ? Math.Sqrt(MotionConfig.PSDistanceKp * MotionConfig.PSEnableDistance * MotionConfig.PSDistanceKp * MotionConfig.PSEnableDistance + (Lrl329lBuL[num10 + 1].Length - MotionConfig.PSEnableDistance) * 2.0 * MotionConfig.end_point_deceleration) : (MotionConfig.PSDistanceKp * Lrl329lBuL[num10 + 1].Length));
				num9 = Lrl329lBuL[num10 + 1].Length;
			}
			else
			{
				num9 += Lrl329lBuL[num10 + 1].Length;
				num11 = ((!(num9 < MotionConfig.PSEnableDistance)) ? Math.Sqrt(MotionConfig.PSDistanceKp * MotionConfig.PSEnableDistance * MotionConfig.PSDistanceKp * MotionConfig.PSEnableDistance + (num9 - MotionConfig.PSEnableDistance) * 2.0 * MotionConfig.end_point_deceleration) : (MotionConfig.PSDistanceKp * num9));
			}
			if (Math.Abs(ii4PipEHZ(Lrl329lBuL[num10], Lrl329lBuL[num10 + 1], lERbk6dMTi.Length)) > MotionConfig.AngleSaltation * Math.PI / 180.0)
			{
				num12 = ((Lrl329lBuL[num10 + 1] is ArcSegment && Lrl329lBuL[num10] is LineSegment && Lrl329lBuL[num10 + 1].Length > 2.0) ? MotionConfig.arc_min_velocity : ((!(Lrl329lBuL[num10] is ArcSegment)) ? 0.0 : MotionConfig.line_min_velocity));
			}
			if (Lrl329lBuL[num10] is SplineSegment)
			{
				double val = GKYtkv6Qq(Lrl329lBuL[num10] as SplineSegment, 0.0);
				num12 = Math.Min(num12, val);
			}
			if (Lrl329lBuL[num10 + 1] is SplineSegment)
			{
				Posture posture = new Posture(Lrl329lBuL[num10].End.X, Lrl329lBuL[num10].End.Y, Lrl329lBuL[num10].EndDirection.Value);
				double num13 = aEEDuhs1b(posture, Lrl329lBuL[num10 + 1], j803RsIPbu[num10 + 1], lERbk6dMTi.Length, YxS3bNr6O0, 0.0);
				double val2 = GKYtkv6Qq(Lrl329lBuL[num10 + 1] as SplineSegment, num13);
				num12 = Math.Min(num12, val2);
			}
			if (Lrl329lBuL[num10] is B_SplineSegments)
			{
				double val3 = ekbxXHQJB(Lrl329lBuL[num10] as B_SplineSegments, 0.0);
				num12 = Math.Min(num12, val3);
			}
			VH336CO6MB[num10] = Math.Min(num11, num12);
			if (lERbk6dMTi.AdaptiveMode || lERbk6dMTi.RelativeAdaptiveMode)
			{
				VH336CO6MB[num10] = 0.0;
			}
		}
		fFt3vqt7NH.IniVelocityServo(lERbk6dMTi.Velocity, 0.0);
		dPK3QUQNGB.IniAngleControl(tOB3ehWV4N, Lrl329lBuL);
		gOM3CxanXc.InitializeBrakeTime();
		gOM3CxanXc.InitializeVelocity(lERbk6dMTi.Velocity, 0.0);
		Posture posture2 = xY5gWnw2C(lERbk6dMTi);
		ISegment segment = LSe37X65w5.FindPosition(posture2, 0.0, gFmbfnGr5Y).LastOrDefault();
		if (segment == null)
		{
			if (LSe37X65w5.CloseEnd(posture2, 0.0, gFmbfnGr5Y))
			{
				cPM3pokkpY = gFmbfnGr5Y.Segments.Count - 1;
			}
			else
			{
				cPM3pokkpY = -1;
			}
		}
		else
		{
			cPM3pokkpY = gFmbfnGr5Y.Segments.IndexOf(segment);
		}
		if (cPM3pokkpY != -1)
		{
			segment = rRj3caTehq.FindDirectionalPosition(posture2, j803RsIPbu).FirstOrDefault();
			if (segment == null)
			{
				cPM3pokkpY = j803RsIPbu.Count - 1;
			}
			else
			{
				cPM3pokkpY = j803RsIPbu.IndexOf(segment);
			}
			if (Math.Abs(Math.Abs((Lrl329lBuL[cPM3pokkpY].StartDirection - (Radian)posture2.Theata).Value)) < MotionConfig.AngleSaltation * Math.PI / 180.0)
			{
				i7k3wGw2hX = false;
				I3i3WnNIWt = EnumAutoState.VelocityServo;
			}
			else
			{
				I3i3WnNIWt = EnumAutoState.AngleServo;
			}
			HCr3hSh6K9 = false;
			return 1;
		}
		Logger.LogAGVInformation("运动控制,错误,不在路径上");
		I3i3WnNIWt = EnumAutoState.Completed;
		HCr3hSh6K9 = false;
		return 103809282;
	}
}
