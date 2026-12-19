using System;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class AdaptivePickup
{
	private Posture JdT3rkuGC;

	private Posture M5HJAybmD;

	private bool B6PdDOCWi;

	private double rBsEttTa8;

	private double Q5plIZ3Xx;

	private double D0gbjlhd9;

	private double PTYW9HZkq;

	private double sE9Fb4i25;

	private int FSGwW8ZYQ;

	private bool No873sqHm;

	private bool gPvcfcCLa;

	private double eRsQFwwYV;

	private double Rn7nmWvUq;

	private double d6dBMPvjh;

	private AdaptiveVelocityServo KIgCElfv1;

	private PIDAngleController dQqphxAAx;

	private EnumAutoState ANRaykrJS;

	public double AdaptiveForkLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return sE9Fb4i25;
		}
	}

	public bool IsAdaptiveCompleted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return No873sqHm;
		}
	}

	public double AdaptiveDistanceToEnd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return eRsQFwwYV;
		}
	}

	public double AdaptiveDelta_Bias_Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Rn7nmWvUq;
		}
	}

	public double Target_Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return d6dBMPvjh;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetAdaptiveCompletedFalse(bool adaptiveCompleteToFalse)
	{
		No873sqHm = adaptiveCompleteToFalse;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetAdaptiveDistanceToEnd()
	{
		eRsQFwwYV = 10000000000.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetAccuracyCheck()
	{
		gPvcfcCLa = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetFlag_RushIntoTray(bool rushintotray)
	{
		B6PdDOCWi = rushintotray;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetVelocityIntegralToZero()
	{
		KIgCElfv1.GetValue(0.0, 0.0, integration_set_zero: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetAngleIntegralToZero()
	{
		dQqphxAAx.SetIntegralSumToZero();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void initAdaptiveMechnicalParameter(double adaptiveforklength)
	{
		sE9Fb4i25 = adaptiveforklength;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void initAdaptivePickup(double target_X, double target_Y, double target_Theta, double tray_Length, double Kalpha, double Kbeta, double Krho, double Kv)
	{
		JdT3rkuGC = new Posture(target_X, target_Y, target_Theta);
		double x = target_X - sE9Fb4i25 * Math.Cos(target_Theta);
		double y = target_Y - sE9Fb4i25 * Math.Sin(target_Theta);
		M5HJAybmD = new Posture(x, y, target_Theta);
		rBsEttTa8 = Kalpha;
		Q5plIZ3Xx = Kbeta;
		D0gbjlhd9 = Krho;
		PTYW9HZkq = Kv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[,] AdaptivePickup_Angle_Velocity(StructMovingParameters movingParameters)
	{
		No873sqHm = false;
		double[,] array = new double[2, 1];
		double num = JdT3rkuGC.Theata;
		if (Math.Abs(movingParameters.OdoArmPosture.Theata) > Math.PI / 2.0 && JdT3rkuGC.Theata > 0.0)
		{
			num = JdT3rkuGC.Theata - Math.PI * 2.0;
		}
		double num2 = 0.0 - M5HJAybmD.X + movingParameters.OdoArmPosture.X;
		double num3 = 0.0 - M5HJAybmD.Y + movingParameters.OdoArmPosture.Y;
		double num4 = (Rn7nmWvUq = Math.Sqrt(num2 * num2 + num3 * num3));
		double num5 = 0.0 - JdT3rkuGC.X + movingParameters.OdoArmPosture.X;
		double num6 = 0.0 - JdT3rkuGC.Y + movingParameters.OdoArmPosture.Y;
		Math.Atan2(num6, num5);
		double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
		eRsQFwwYV = num4;
		double num8 = 0.0 - Math.Atan2(num6, num5);
		if (Math.Abs(movingParameters.OdoArmPosture.Theata) > Math.PI / 2.0 && num8 < 0.0)
		{
			num8 += Math.PI * 2.0;
		}
		double num9 = movingParameters.OdoArmPosture.Theata;
		if (Math.Abs(movingParameters.OdoArmPosture.Theata) > Math.PI / 2.0 && movingParameters.OdoArmPosture.Theata > 0.0)
		{
			num9 = movingParameters.OdoArmPosture.Theata - Math.PI * 2.0;
		}
		double num10 = 0.0 - num9 - num8;
		if (Math.Abs(movingParameters.OdoArmPosture.Theata) > Math.PI / 2.0 && JdT3rkuGC.Theata > 0.0)
		{
			num = JdT3rkuGC.Theata - Math.PI * 2.0;
		}
		double num11 = Math.Atan2(num3, num2);
		if (Math.Abs(movingParameters.OdoArmPosture.Theata) > Math.PI / 2.0 && num11 > 0.0)
		{
			num11 -= Math.PI * 2.0;
		}
		double a = num11 - num;
		double num12 = num4 * Math.Sin(a);
		if (num10 > Math.PI / 2.0)
		{
			num10 = Math.PI / 2.0;
		}
		if (num10 < -Math.PI / 2.0)
		{
			num10 = -Math.PI / 2.0;
		}
		if (num7 < MotionConfig.AdaptiveAccuracy)
		{
			num7 = 0.0;
			array[0, 0] = 0.0;
			array[1, 0] = 0.0;
			B6PdDOCWi = true;
		}
		if (!B6PdDOCWi)
		{
			if (num4 < 0.05)
			{
				bool integration_set_zero = true;
				array[1, 0] = KIgCElfv1.GetValue(0.0, 0.0, integration_set_zero);
				array[0, 0] = 0.0;
				array[1, 0] = 0.0;
				d6dBMPvjh = array[1, 0];
				B6PdDOCWi = false;
				No873sqHm = true;
				dQqphxAAx.SetIntegralSumToZero();
				FSGwW8ZYQ = 0;
			}
			else
			{
				array[1, 0] = (0.0 - D0gbjlhd9) * num7 / Math.Cos(movingParameters.SteeringAngle);
				if (Math.Abs(array[1, 0]) > MotionConfig.AdaptiveMaxVelocity)
				{
					array[1, 0] = (double)Math.Sign(array[1, 0]) * MotionConfig.AdaptiveMaxVelocity;
					if (Math.Abs(array[1, 0]) > movingParameters.VelocityMax)
					{
						array[1, 0] = (double)Math.Sign(array[1, 0]) * movingParameters.VelocityMax;
					}
				}
				d6dBMPvjh = array[1, 0];
				double velocity = movingParameters.Velocity;
				bool integration_set_zero2 = false;
				array[1, 0] = KIgCElfv1.GetValue(velocity, array[1, 0], integration_set_zero2);
				if (Math.Abs(array[1, 0]) > 2.0)
				{
					array[1, 0] = Math.Sign(array[1, 0]) * 2;
				}
				array[0, 0] = (0.0 - (rBsEttTa8 * num10 + Q5plIZ3Xx * (num8 + num))) / Math.Abs(D0gbjlhd9 * num7);
				if (MotionConfig.AdaptiveAngleClosedLoop)
				{
					dQqphxAAx.IniController(MotionConfig.angle_pidve[0], MotionConfig.angle_pidve[1], MotionConfig.angle_pidve[2], 1.7, MotionConfig.angle_pidve[3], MotionConfig.angle_pidve[4]);
					double steeringAngle = movingParameters.SteeringAngle;
					array[0, 0] = dQqphxAAx.GetValue(array[0, 0], steeringAngle, movingParameters, ANRaykrJS, 100.0);
				}
				if (num7 < MotionConfig.AdaptiveAccuracy + 0.01)
				{
					gPvcfcCLa = true;
				}
				if (num7 > MotionConfig.AdaptiveAccuracy + 0.01 && gPvcfcCLa)
				{
					num7 = 0.0;
					array[0, 0] = 0.0;
					array[1, 0] = 0.0;
					d6dBMPvjh = array[1, 0];
					B6PdDOCWi = true;
				}
			}
		}
		else
		{
			if (FSGwW8ZYQ < MotionConfig.AdaptiveVelocitySetZeroCounts)
			{
				array[0, 0] = 0.0;
				array[1, 0] = 0.0;
				d6dBMPvjh = array[1, 0];
			}
			else
			{
				double num13 = num9;
				double num14 = (0.0 - MotionConfig.AdaptiveLineControlKd) * num12;
				double num15 = (0.0 - MotionConfig.AdaptiveLineControlKh) * (num - num13);
				array[0, 0] = num14 + num15;
				double steeringAngle2 = movingParameters.SteeringAngle;
				if (MotionConfig.AdaptiveAngleClosedLoop)
				{
					array[0, 0] = dQqphxAAx.GetValue(array[0, 0], steeringAngle2, movingParameters, ANRaykrJS, 100.0);
				}
				array[1, 0] = (0.0 - PTYW9HZkq) * num4;
				if (Math.Abs(array[1, 0]) > MotionConfig.AdaptiveMaxVelocityLine)
				{
					array[1, 0] = (double)Math.Sign(array[1, 0]) * MotionConfig.AdaptiveMaxVelocityLine;
					if (Math.Abs(array[1, 0]) > movingParameters.VelocityMax)
					{
						array[1, 0] = (double)Math.Sign(array[1, 0]) * movingParameters.VelocityMax;
					}
				}
				d6dBMPvjh = array[1, 0];
				double velocity2 = movingParameters.Velocity;
				bool integration_set_zero3 = false;
				array[1, 0] = KIgCElfv1.GetValue(velocity2, array[1, 0], integration_set_zero3);
				if (Math.Abs(array[1, 0]) > 2.0)
				{
					array[1, 0] = Math.Sign(array[1, 0]) * 2;
				}
			}
			if (num4 < 0.05)
			{
				if (movingParameters.Velocity >= 0.05)
				{
					array[1, 0] = 0.0;
				}
				else
				{
					bool integration_set_zero4 = true;
					array[1, 0] = KIgCElfv1.GetValue(0.0, 0.0, integration_set_zero4);
					array[0, 0] = 0.0;
					array[1, 0] = 0.0;
					d6dBMPvjh = array[1, 0];
					B6PdDOCWi = false;
					No873sqHm = true;
					dQqphxAAx.SetIntegralSumToZero();
					FSGwW8ZYQ = 0;
				}
			}
			FSGwW8ZYQ++;
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AdaptivePickup()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		sE9Fb4i25 = 1.0;
		eRsQFwwYV = 10.0;
		Rn7nmWvUq = 10.0;
		KIgCElfv1 = new AdaptiveVelocityServo(MotionConfig.AdaptiveSpeedKp, MotionConfig.AdaptiveSpeedKi, MotionConfig.AdaptiveSpeedKd, MotionConfig.Acceleration, MotionConfig.normal_deceleration, MotionConfig.MaxIntegral);
		dQqphxAAx = new PIDAngleController();
		ANRaykrJS = EnumAutoState.AngleServo;
		base._002Ector();
	}
}
