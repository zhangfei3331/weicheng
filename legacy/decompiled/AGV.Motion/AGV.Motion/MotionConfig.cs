using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Data;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal static class MotionConfig
{
	private class MotionConfig_nested : Configurable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public override void LoadConfig(IDictionary<string, string> P_0)
		{
			base.LoadConfig(P_0);
			AGVType = (AGVType)Enum.Parse(typeof(AGVType), P_0["AGVType"]);
			if (AGVType == AGVType.Undefined)
			{
				throw new Exception("Undefined AGVType");
			}
			iKmJHwaros();
			if (P_0.ContainsKey("OdomType"))
			{
				OdomType = (OdomType)Enum.Parse(typeof(OdomType), P_0["OdomType"]);
			}
			SeekLength = double.Parse(P_0["SeekLength"]);
			if (P_0.ContainsKey("SteeringDrive"))
			{
				steering_drive = bool.Parse(P_0["SteeringDrive"]);
			}
			if (P_0.ContainsKey("SteeringVelocity"))
			{
				steering_velocity = bool.Parse(P_0["SteeringVelocity"]);
			}
			if (P_0.ContainsKey("CycleTime"))
			{
				CycleTime = double.Parse(P_0["CycleTime"]);
			}
			if (P_0.ContainsKey("MaxSteeringAngle"))
			{
				max_steering_angle = double.Parse(P_0["MaxSteeringAngle"]);
			}
			if (P_0.ContainsKey("AccLimit"))
			{
				AccLimit = double.Parse(P_0["AccLimit"]);
			}
			if (P_0.ContainsKey("AngleSpeedLimit"))
			{
				AngleSpeedLimit = double.Parse(P_0["AngleSpeedLimit"]);
			}
			if (P_0.ContainsKey("IndependentBrake"))
			{
				independent_brake = bool.Parse(P_0["IndependentBrake"]);
			}
			if (P_0.ContainsKey("AdjustTheta"))
			{
				AdjustTheta = bool.Parse(P_0["AdjustTheta"]);
			}
			if (P_0.ContainsKey("AngleSaltation"))
			{
				AngleSaltation = double.Parse(P_0["AngleSaltation"]);
			}
			if (P_0.ContainsKey("TurnAngleFirst"))
			{
				turn_angle_first = bool.Parse(P_0["TurnAngleFirst"]);
			}
			if (P_0.ContainsKey("OpenBrakeLoop"))
			{
				open_break_loop = int.Parse(P_0["OpenBrakeLoop"]);
			}
			if (P_0.ContainsKey("AllSpline"))
			{
				all_spline = bool.Parse(P_0["AllSpline"]);
			}
			if (P_0.ContainsKey("DerailmentDist"))
			{
				derailment_dist = double.Parse(P_0["DerailmentDist"]);
			}
			if (P_0.ContainsKey("DerailmentAngle"))
			{
				derailment_angle = double.Parse(P_0["DerailmentAngle"]);
			}
			if (P_0.ContainsKey("ChangeSegmentsDistance"))
			{
				ChangeSegmentsDistance = double.Parse(P_0["ChangeSegmentsDistance"]);
			}
			if (P_0.ContainsKey("Acceleration"))
			{
				Acceleration = double.Parse(P_0["Acceleration"]);
			}
			if (P_0.ContainsKey("AccelerationTurn"))
			{
				AccelerationTurn = double.Parse(P_0["AccelerationTurn"]);
			}
			if (P_0.ContainsKey("SpeedServoReinitThres"))
			{
				speed_servo_reinit_thres = double.Parse(P_0["SpeedServoReinitThres"]);
			}
			if (P_0.ContainsKey("MaxSpeedDiff"))
			{
				MaxSpeedDiff = double.Parse(P_0["MaxSpeedDiff"]);
			}
			if (P_0.ContainsKey("MinSplineRadius"))
			{
				min_spline_radius = double.Parse(P_0["MinSplineRadius"]);
			}
			if (P_0.ContainsKey("AdaptivePickUpTargetTrayLength"))
			{
				AdaptivePickUpTargetTrayLength = double.Parse(P_0["AdaptivePickUpTargetTrayLength"]);
			}
			if (P_0.ContainsKey("AdaptivePickUpKalpha"))
			{
				AdaptivePickUpKalpha = double.Parse(P_0["AdaptivePickUpKalpha"]);
			}
			if (P_0.ContainsKey("AdaptivePickUpKbeta"))
			{
				AdaptivePickUpKbeta = double.Parse(P_0["AdaptivePickUpKbeta"]);
			}
			if (P_0.ContainsKey("AdaptivePickUpKrho"))
			{
				AdaptivePickUpKrho = double.Parse(P_0["AdaptivePickUpKrho"]);
			}
			if (P_0.ContainsKey("AdaptivePickUpKv"))
			{
				AdaptivePickUpKv = double.Parse(P_0["AdaptivePickUpKv"]);
			}
			if (P_0.ContainsKey("AdaptiveMaxVelocity"))
			{
				AdaptiveMaxVelocity = double.Parse(P_0["AdaptiveMaxVelocity"]);
			}
			if (P_0.ContainsKey("AdaptiveMaxVelocityLine"))
			{
				AdaptiveMaxVelocityLine = double.Parse(P_0["AdaptiveMaxVelocityLine"]);
			}
			if (P_0.ContainsKey("AdaptiveSpeedKp"))
			{
				AdaptiveSpeedKp = double.Parse(P_0["AdaptiveSpeedKp"]);
			}
			if (P_0.ContainsKey("AdaptiveSpeedKi"))
			{
				AdaptiveSpeedKi = double.Parse(P_0["AdaptiveSpeedKi"]);
			}
			if (P_0.ContainsKey("AdaptiveSpeedKd"))
			{
				AdaptiveSpeedKd = double.Parse(P_0["AdaptiveSpeedKd"]);
			}
			if (P_0.ContainsKey("AdaptiveVelocitySetZeroCounts"))
			{
				AdaptiveVelocitySetZeroCounts = int.Parse(P_0["AdaptiveVelocitySetZeroCounts"]);
			}
			if (P_0.ContainsKey("AdaptiveLineControlKd"))
			{
				AdaptiveLineControlKd = double.Parse(P_0["AdaptiveLineControlKd"]);
			}
			if (P_0.ContainsKey("AdaptiveLineControlKh"))
			{
				AdaptiveLineControlKh = double.Parse(P_0["AdaptiveLineControlKh"]);
			}
			if (P_0.ContainsKey("AdaptiveAccuracy"))
			{
				AdaptiveAccuracy = double.Parse(P_0["AdaptiveAccuracy"]);
			}
			if (P_0.ContainsKey("AdaptiveAngleClosedLoop"))
			{
				AdaptiveAngleClosedLoop = bool.Parse(P_0["AdaptiveAngleClosedLoop"]);
			}
			if (P_0.ContainsKey("MaxIntegral"))
			{
				MaxIntegral = double.Parse(P_0["MaxIntegral"]);
			}
			SpeedKp = double.Parse(P_0["SpeedKp"]);
			if (P_0.ContainsKey("SpeedKi"))
			{
				SpeedKi = double.Parse(P_0["SpeedKi"]);
			}
			if (P_0.ContainsKey("SpeedKd"))
			{
				SpeedKd = double.Parse(P_0["SpeedKd"]);
			}
			if (P_0.ContainsKey("EmergencyDeceleration"))
			{
				emergency_deceleration = double.Parse(P_0["EmergencyDeceleration"]);
			}
			if (P_0.ContainsKey("TurnEmergencyDeceleration"))
			{
				turn_emergency_deceleration = double.Parse(P_0["TurnEmergencyDeceleration"]);
			}
			if (P_0.ContainsKey("NormalDeceleration"))
			{
				normal_deceleration = double.Parse(P_0["NormalDeceleration"]);
			}
			if (P_0.ContainsKey("MinBreakLoop"))
			{
				min_break_loop = int.Parse(P_0["MinBreakLoop"]);
			}
			if (P_0.ContainsKey("FirstBreakVelocity"))
			{
				first_break_velocity = double.Parse(P_0["FirstBreakVelocity"]);
			}
			if (P_0.ContainsKey("SecondBreakVelocity"))
			{
				second_break_velocity = double.Parse(P_0["SecondBreakVelocity"]);
			}
			if (P_0.ContainsKey("ThirdBreakVelocity"))
			{
				third_break_velocity = double.Parse(P_0["ThirdBreakVelocity"]);
			}
			if (P_0.ContainsKey("StopSpeedKp"))
			{
				StopSpeedKp = double.Parse(P_0["StopSpeedKp"]);
			}
			if (P_0.ContainsKey("StopSpeedKi"))
			{
				StopSpeedKi = double.Parse(P_0["StopSpeedKi"]);
			}
			if (P_0.ContainsKey("StopSpeedKd"))
			{
				StopSpeedKd = double.Parse(P_0["StopSpeedKd"]);
			}
			PSEnableDistance = double.Parse(P_0["PSEnableDistance"]);
			if (P_0.ContainsKey("PSReachDistance"))
			{
				PSReachDistance = double.Parse(P_0["PSReachDistance"]);
			}
			if (P_0.ContainsKey("PSCompleteVelocity"))
			{
				PSCompleteVelocity = double.Parse(P_0["PSCompleteVelocity"]);
			}
			PSDistanceKp = double.Parse(P_0["PSDistanceKp"]);
			if (P_0.ContainsKey("PSADistanceKi"))
			{
				PSADistanceKi = double.Parse(P_0["PSADistanceKi"]);
			}
			if (P_0.ContainsKey("PSBDistanceKi"))
			{
				PSBDistanceKi = double.Parse(P_0["PSBDistanceKi"]);
			}
			if (P_0.ContainsKey("PSAAdditionalDist"))
			{
				PSAAdditionalDist = double.Parse(P_0["PSAAdditionalDist"]);
			}
			PSADistanceKd = double.Parse(P_0["PSADistanceKd"]);
			PSBDistanceKd = double.Parse(P_0["PSBDistanceKd"]);
			if (P_0.ContainsKey("PSMaxIntegral"))
			{
				PSMaxIntegral = double.Parse(P_0["PSMaxIntegral"]);
			}
			if (P_0.ContainsKey("EndPointDeceleration"))
			{
				end_point_deceleration = double.Parse(P_0["EndPointDeceleration"]);
			}
			if (P_0.ContainsKey("PSANoBack"))
			{
				PSANoBack = bool.Parse(P_0["PSANoBack"]);
			}
			if (P_0.ContainsKey("PSAdaptivePd"))
			{
				PSAdaptivePd = bool.Parse(P_0["PSAdaptivePd"]);
			}
			if (P_0.ContainsKey("PSClearVelocity"))
			{
				PSClearVelocity = double.Parse(P_0["PSClearVelocity"]);
			}
			if (P_0.ContainsKey("MaxVelocityTurn"))
			{
				MaxVelocityTurn = double.Parse(P_0["MaxVelocityTurn"]);
			}
			if (P_0.ContainsKey("LineMinVelocity"))
			{
				line_min_velocity = double.Parse(P_0["LineMinVelocity"]);
			}
			if (P_0.ContainsKey("ArcMinVelocity"))
			{
				arc_min_velocity = double.Parse(P_0["ArcMinVelocity"]);
			}
			if (P_0.ContainsKey("SplineVelocity"))
			{
				spline_velocity = double.Parse(P_0["SplineVelocity"]);
			}
			if (P_0.ContainsKey("MaxSplineAcc"))
			{
				max_spline_acc = double.Parse(P_0["MaxSplineAcc"]);
			}
			spline_delay_loop = double.Parse(P_0["SplineDelayLoop"]);
			if (P_0.ContainsKey("SplineHighSpeed"))
			{
				is_spline_high_speed = bool.Parse(P_0["SplineHighSpeed"]);
			}
			if (P_0.ContainsKey("SplineBackMinDist"))
			{
				spline_back_minimum_dist = double.Parse(P_0["SplineBackMinDist"]);
			}
			ACBackwardK = double.Parse(P_0["ACBackwardK"]);
			ACDistanceKp = double.Parse(P_0["ACDistanceKp"]);
			if (P_0.ContainsKey("ACDistanceKi"))
			{
				ACDistanceKi = double.Parse(P_0["ACDistanceKi"]);
			}
			if (P_0.ContainsKey("ACDistanceKd"))
			{
				ACDistanceKd = double.Parse(P_0["ACDistanceKd"]);
			}
			if (P_0.ContainsKey("ACDistanceMaxIntegral"))
			{
				ACDistanceMaxIntegral = double.Parse(P_0["ACDistanceMaxIntegral"]);
			}
			if (P_0.ContainsKey("ACDirectionalKp"))
			{
				ACDirectionalKp = double.Parse(P_0["ACDirectionalKp"]);
			}
			if (P_0.ContainsKey("ACAngleKp"))
			{
				ACAngleKp = double.Parse(P_0["ACAngleKp"]);
			}
			if (P_0.ContainsKey("AngleStageDist"))
			{
				AngleStageDist = double.Parse(P_0["AngleStageDist"]);
			}
			if (P_0.ContainsKey("AngleKp"))
			{
				AngleStageKp = double.Parse(P_0["AngleKp"]);
			}
			if (P_0.ContainsKey("AngleKd"))
			{
				AngleStageKd = double.Parse(P_0["AngleKd"]);
			}
			if (P_0.ContainsKey("DirectionalAccurateDist"))
			{
				directional_accurate_dist = double.Parse(P_0["DirectionalAccurateDist"]);
			}
			if (P_0.ContainsKey("BackDirectionalShift"))
			{
				back_directional_shift = double.Parse(P_0["BackDirectionalShift"]);
			}
			if (P_0.ContainsKey("AngleVelocityFactor"))
			{
				angle_velocity_factor = double.Parse(P_0["AngleVelocityFactor"]);
			}
			angle_pidve = Y1YJSHuBRD(P_0, "AnglePIDVE", new double[5] { 1.0, 0.0, 0.0, 10.0, 10.0 });
			if (P_0.ContainsKey("AngleServoManual"))
			{
				AngleServoManual = bool.Parse(P_0["AngleServoManual"]);
			}
			if (P_0.ContainsKey("AngleServo"))
			{
				AngleServo = bool.Parse(P_0["AngleServo"]);
			}
			lift_up_pidve = Y1YJSHuBRD(P_0, "LiftUpPIDVE", new double[5] { 2.0, 0.05, 0.0, 0.03, 0.003 });
			lift_down_pidve = Y1YJSHuBRD(P_0, "LiftDownPIDVE", new double[5] { 2.0, 0.05, 0.0, 0.03, 0.003 });
			lift_leftright_pidve = Y1YJSHuBRD(P_0, "LiftLeftRightPIDVE", new double[5] { 2.0, 0.05, 0.0, 0.03, 0.003 });
			lift_frontback_pidve = Y1YJSHuBRD(P_0, "LiftFrontBackPIDVE", new double[5] { 2.0, 0.05, 0.0, 0.03, 0.003 });
			lift_clamp_pidve = Y1YJSHuBRD(P_0, "LiftClampPIDVE", new double[5] { 2.0, 0.05, 0.0, 0.03, 0.003 });
			lift_tilt_pidve = Y1YJSHuBRD(P_0, "LiftTiltPIDVE", new double[5] { 2.0, 0.05, 0.0, 0.03, 0.003 });
			if (P_0.ContainsKey("MaxLiftAccX"))
			{
				MaxLiftAccX = double.Parse(P_0["MaxLiftAccX"]);
			}
			if (P_0.ContainsKey("MaxLiftAccY"))
			{
				MaxLiftAccY = double.Parse(P_0["MaxLiftAccY"]);
			}
			if (P_0.ContainsKey("MaxLiftAccZ"))
			{
				MaxLiftAccZ = double.Parse(P_0["MaxLiftAccZ"]);
			}
			if (P_0.ContainsKey("MaxLiftAccT"))
			{
				MaxLiftAccT = double.Parse(P_0["MaxLiftAccT"]);
			}
			if (P_0.ContainsKey("MaxLiftAccC"))
			{
				MaxLiftAccT = double.Parse(P_0["MaxLiftAccC"]);
			}
			if (P_0.ContainsKey("MinLiftSpeed"))
			{
				MinLiftSpeed = double.Parse(P_0["MinLiftSpeed"]);
			}
			if (P_0.ContainsKey("LiftEnableZFilter"))
			{
				enable_z_filter = bool.Parse(P_0["LiftEnableZFilter"]);
			}
			if (P_0.ContainsKey("ZFilterTime"))
			{
				z_filter_time = int.Parse(P_0["ZFilterTime"]);
			}
			if (P_0.ContainsKey("LiftEnableXFilter"))
			{
				enable_x_filter = bool.Parse(P_0["LiftEnableXFilter"]);
			}
			if (P_0.ContainsKey("XFilterTime"))
			{
				x_filter_time = int.Parse(P_0["XFilterTime"]);
			}
			if (P_0.ContainsKey("LiftEnableYFilter"))
			{
				enable_y_filter = bool.Parse(P_0["LiftEnableYFilter"]);
			}
			if (P_0.ContainsKey("YFilterTime"))
			{
				y_filter_time = int.Parse(P_0["YFilterTime"]);
			}
			if (P_0.ContainsKey("LiftEnableCFilter"))
			{
				enable_c_filter = bool.Parse(P_0["LiftEnableCFilter"]);
			}
			if (P_0.ContainsKey("CFilterTime"))
			{
				c_filter_time = int.Parse(P_0["CFilterTime"]);
			}
			if (P_0.ContainsKey("LiftUpSpeedFilter"))
			{
				LiftUpSpeedFilter = int.Parse(P_0["LiftUpSpeedFilter"]);
			}
			if (P_0.ContainsKey("ForkClearVelocity"))
			{
				ForkClearVelocity = double.Parse(P_0["ForkClearVelocity"]);
			}
			driving_stuck_diagnose = Y1YJSHuBRD(P_0, "DrivingStuckDiagnoseVDT", new double[3] { 0.3, 0.1, 200.0 });
			steering_stuck_diagnose = Y1YJSHuBRD(P_0, "SteeringStuckDiagnoseVDT", new double[3]
			{
				AngleSaltation / 180.0 * Math.PI,
				1.0,
				500.0
			});
			liftx_stuck_diagnose = Y1YJSHuBRD(P_0, "LiftXStuckDiagnoseVDT", new double[3] { 0.1, 0.05, 200.0 });
			lifty_stuck_diagnose = Y1YJSHuBRD(P_0, "LiftYStuckDiagnoseVDT", new double[3] { 0.02, 0.05, 1000.0 });
			liftz_stuck_diagnose = Y1YJSHuBRD(P_0, "LiftZStuckDiagnoseVDT", new double[3] { 0.1, 0.05, 200.0 });
			liftt_stuck_diagnose = Y1YJSHuBRD(P_0, "LiftTStuckDiagnoseVDT", new double[3] { 0.02, 0.05, 1000.0 });
			liftc_stuck_diagnose = Y1YJSHuBRD(P_0, "LiftCStuckDiagnoseVDT", new double[3] { 0.02, 0.05, 1000.0 });
			if (P_0.ContainsKey("AutoAdjustDistFactor"))
			{
				AutoAdjustDistFactor = double.Parse(P_0["AutoAdjustDistFactor"]);
			}
			if (P_0.ContainsKey("AutoAdjustForkLength"))
			{
				AutoAdjustForkLength = double.Parse(P_0["AutoAdjustForkLength"]);
			}
			if (P_0.ContainsKey("AdaptiveKrho"))
			{
				AdaptiveKrho = double.Parse(P_0["AdaptiveKrho"]);
			}
			if (P_0.ContainsKey("AdaptiveKalpha"))
			{
				AdaptiveKalpha = double.Parse(P_0["AdaptiveKalpha"]);
			}
			if (P_0.ContainsKey("AdaptiveKbeta"))
			{
				AdaptiveKbeta = double.Parse(P_0["AdaptiveKbeta"]);
			}
			if (P_0.ContainsKey("AdaptiveKangle"))
			{
				AdaptiveKangle = double.Parse(P_0["AdaptiveKangle"]);
			}
			if (P_0.ContainsKey("AdaptiveSpeed"))
			{
				AdaptiveSpeed = double.Parse(P_0["AdaptiveSpeed"]);
			}
			if (P_0.ContainsKey("AdaptiveXThres"))
			{
				AdaptiveXThres = double.Parse(P_0["AdaptiveXThres"]);
			}
			if (P_0.ContainsKey("AdaptiveNegXThres"))
			{
				AdaptiveNegXThres = double.Parse(P_0["AdaptiveNegXThres"]);
			}
			if (P_0.ContainsKey("RelativeAdaptiveNegXThres"))
			{
				RelativeAdaptiveNegXThres = double.Parse(P_0["RelativeAdaptiveNegXThres"]);
			}
			if (P_0.ContainsKey("RelativeAdaptiveXThres"))
			{
				RelativeAdaptiveXThres = double.Parse(P_0["RelativeAdaptiveXThres"]);
			}
			if (P_0.ContainsKey("RelativeAdaptiveYThres"))
			{
				RelativeAdaptiveYThres = double.Parse(P_0["RelativeAdaptiveYThres"]);
			}
			if (P_0.ContainsKey("RelativeAdaptiveTThres"))
			{
				RelativeAdaptiveTThres = double.Parse(P_0["RelativeAdaptiveTThres"]);
			}
			if (P_0.ContainsKey("SteeringAngleCorrectionFactor"))
			{
				SteeringAngleCorrectionFactor = double.Parse(P_0["SteeringAngleCorrectionFactor"]);
			}
			if (P_0.ContainsKey("AdaptivePreservedDistance"))
			{
				AdaptivePreservedDistance = double.Parse(P_0["AdaptivePreservedDistance"]);
			}
			if (P_0.ContainsKey("RudderShiftY"))
			{
				RudderShiftY = double.Parse(P_0["RudderShiftY"]);
			}
			if (P_0.ContainsKey("DelayTimeSpeed"))
			{
				DelayTimeSpeed = double.Parse(P_0["DelayTimeSpeed"]);
			}
			if (P_0.ContainsKey("AutoAdjustForkToArm"))
			{
				AutoAdjustForkToArm = double.Parse(P_0["AutoAdjustForkToArm"]);
			}
			if (P_0.ContainsKey("BrakeOnlyForSafe"))
			{
				brake_only_for_safe = bool.Parse(P_0["BrakeOnlyForSafe"]);
			}
			if (P_0.ContainsKey("SafeAdditionalForkStop"))
			{
				safe_additional_fork_stop = int.Parse(P_0["SafeAdditionalForkStop"]);
			}
			if (P_0.ContainsKey("LiftChangeStopLoop"))
			{
				LiftChangeStopLoop = int.Parse(P_0["LiftChangeStopLoop"]);
			}
			if (P_0.ContainsKey("AdaptiveAngleLimitationK"))
			{
				AdaptiveAngleLimitationK = int.Parse(P_0["AdaptiveAngleLimitationK"]);
			}
			if (P_0.ContainsKey("MaxAdaptiveY"))
			{
				MaxAdaptiveY = double.Parse(P_0["MaxAdaptiveY"]);
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public MotionConfig_nested()
		{
			VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private static AGVType gDBJf4PNSr;

	[CompilerGenerated]
	private static OdomType El7JOM27EU;

	[CompilerGenerated]
	private static double jfGJ0q2Gqj;

	[CompilerGenerated]
	private static bool J59JgUUCIq;

	[CompilerGenerated]
	private static bool gslJTx4xMu;

	[CompilerGenerated]
	private static bool xMaJUP9FHY;

	[CompilerGenerated]
	private static double MbyJDyWI19;

	[CompilerGenerated]
	private static double dk7JsSNJXp;

	[CompilerGenerated]
	private static double CWbJPxfJts;

	[CompilerGenerated]
	private static double LTVJ158w6y;

	[CompilerGenerated]
	private static double JbmJY8kl28;

	[CompilerGenerated]
	private static double peSJt3sS6S;

	[CompilerGenerated]
	private static double mlsJxR3q9v;

	[CompilerGenerated]
	private static double THmJiYLWrr;

	[CompilerGenerated]
	private static double OTEJ926Ta5;

	[CompilerGenerated]
	private static double agLJ4TCXKb;

	[CompilerGenerated]
	private static double JPDJmtbkcO;

	[CompilerGenerated]
	private static double fT5JZwY9wi;

	[CompilerGenerated]
	private static double o8CJVcRZIq;

	[CompilerGenerated]
	private static double WxqJLn6yEg;

	[CompilerGenerated]
	private static double QN9JznvBtN;

	[CompilerGenerated]
	private static double WoidXfIo5K;

	[CompilerGenerated]
	private static int PLrd342iU3;

	[CompilerGenerated]
	private static double oo3dJknjgO;

	[CompilerGenerated]
	private static double htadd0XOJr;

	[CompilerGenerated]
	private static double lhsdEX9M2X;

	[CompilerGenerated]
	private static bool gxsdl83rp9;

	[CompilerGenerated]
	private static double BtedbedBoy;

	[CompilerGenerated]
	private static double y1CdWMLFtW;

	[CompilerGenerated]
	private static double lOAdF6Qce3;

	[CompilerGenerated]
	private static double rvWdwI7Yce;

	[CompilerGenerated]
	private static double BM9d7CQhlG;

	[CompilerGenerated]
	private static double bN2dc7HcOy;

	[CompilerGenerated]
	private static double DLpdQNTrTy;

	[CompilerGenerated]
	private static double a13dnGgHdr;

	[CompilerGenerated]
	private static double k1udB9M1mJ;

	[CompilerGenerated]
	private static double ifFdCwUws2;

	[CompilerGenerated]
	private static double JN6dpuMBpN;

	[CompilerGenerated]
	private static double k0Pday5A44;

	[CompilerGenerated]
	private static double zkGd2w6tjJ;

	[CompilerGenerated]
	private static double saIdRYlPxx;

	[CompilerGenerated]
	private static bool iind6k7w73;

	[CompilerGenerated]
	private static bool wdsdvSXeox;

	[CompilerGenerated]
	private static double rPbdqwvT87;

	[CompilerGenerated]
	private static double WLqdMuHXGW;

	[CompilerGenerated]
	private static double vKUdyYWsZH;

	[CompilerGenerated]
	private static double waTdNwVlmk;

	[CompilerGenerated]
	private static double T54dInQRQu;

	[CompilerGenerated]
	private static double re5doRr8SR;

	[CompilerGenerated]
	private static double UO7drHWcZR;

	[CompilerGenerated]
	private static double v89d54dXBC;

	[CompilerGenerated]
	private static double zbjdAc3GoZ;

	[CompilerGenerated]
	private static bool V3wdGf76TF;

	[CompilerGenerated]
	private static bool mohdurtv4K;

	[CompilerGenerated]
	private static double S9NdKAQoNo;

	[CompilerGenerated]
	private static double HR0d88Oh1L;

	[CompilerGenerated]
	private static double H8Bdh4RLnF;

	[CompilerGenerated]
	private static double UbTdeF2xaX;

	[CompilerGenerated]
	private static double WwxdjZpYTd;

	[CompilerGenerated]
	private static double FZEdHQjoG7;

	[CompilerGenerated]
	private static double Tc1dSAnrSn;

	[CompilerGenerated]
	private static double I5SdkCAh8W;

	[CompilerGenerated]
	private static double jCMdfm0UjO;

	[CompilerGenerated]
	private static double TkydODD5CY;

	[CompilerGenerated]
	private static bool y9ud063i9X;

	[CompilerGenerated]
	private static double L88dghN2SJ;

	[CompilerGenerated]
	private static double UvvdTIB3KO;

	[CompilerGenerated]
	private static double GradUS4UMS;

	[CompilerGenerated]
	private static double[] TJ3dDUNpSi;

	[CompilerGenerated]
	private static double[] wgedsJ7ZE9;

	[CompilerGenerated]
	private static double[] LUidPpPUNC;

	[CompilerGenerated]
	private static double[] qrKd1vp6Dp;

	[CompilerGenerated]
	private static double[] F3KdYMUOsR;

	[CompilerGenerated]
	private static double[] FqVdt88kVa;

	[CompilerGenerated]
	private static double[] TvJdx8xLjb;

	[CompilerGenerated]
	private static double FwLdiWcTn0;

	[CompilerGenerated]
	private static bool Uv1d9X7HFr;

	[CompilerGenerated]
	private static int J0td4fTpCB;

	[CompilerGenerated]
	private static bool A4BdmELbHO;

	[CompilerGenerated]
	private static int TM1dZYvCXP;

	[CompilerGenerated]
	private static bool tgOdVR13OH;

	[CompilerGenerated]
	private static int MsMdLnGk1h;

	[CompilerGenerated]
	private static bool VNPdz488RJ;

	[CompilerGenerated]
	private static int ssdEXLsPT1;

	[CompilerGenerated]
	private static double bNTE3xuEuP;

	[CompilerGenerated]
	private static double xoWEJpqV5e;

	[CompilerGenerated]
	private static int MuEEdMaqKy;

	[CompilerGenerated]
	private static bool RdXEEcWgUg;

	[CompilerGenerated]
	private static double Kw8ElwQtFu;

	[CompilerGenerated]
	private static double xJSEb5Zekp;

	[CompilerGenerated]
	private static double HjMEWh4nco;

	[CompilerGenerated]
	private static int J3QEFRdti5;

	[CompilerGenerated]
	private static double Ju2EwW0d2t;

	[CompilerGenerated]
	private static double An1E753aFB;

	[CompilerGenerated]
	private static double E1yEcDVchb;

	[CompilerGenerated]
	private static double QuSEQQHniA;

	[CompilerGenerated]
	private static double GtFEn0VGBj;

	[CompilerGenerated]
	private static double l1CEBmGU7Q;

	[CompilerGenerated]
	private static double o60ECRXfAS;

	[CompilerGenerated]
	private static double gpFEpxiaTo;

	[CompilerGenerated]
	private static double Wh2EauIQNF;

	[CompilerGenerated]
	private static double DsAE2Yrj8B;

	[CompilerGenerated]
	private static double ibeER88A0H;

	[CompilerGenerated]
	private static double eKIE6bvZqs;

	[CompilerGenerated]
	private static double q1uEvDrPAV;

	[CompilerGenerated]
	private static double VqDEqOMby9;

	[CompilerGenerated]
	private static double cb7EMaMXYa;

	[CompilerGenerated]
	private static double y5WEyI3kgb;

	[CompilerGenerated]
	private static bool tlrENMvy6r;

	[CompilerGenerated]
	private static double SW5EIXvLpl;

	[CompilerGenerated]
	private static int ydREo6LPaG;

	[CompilerGenerated]
	private static bool VtUErdBG1C;

	[CompilerGenerated]
	private static double KdNE5G6WFR;

	[CompilerGenerated]
	private static double[] odWEA0ymPA;

	[CompilerGenerated]
	private static double[] RuGEG1XvST;

	[CompilerGenerated]
	private static double[] hGZEu8K9Uo;

	[CompilerGenerated]
	private static double[] TV1EKDvMBQ;

	[CompilerGenerated]
	private static double[] jtfE8SqMpJ;

	[CompilerGenerated]
	private static double[] SYWEhxn8lB;

	[CompilerGenerated]
	private static double[] tcEEevg8mc;

	[CompilerGenerated]
	private static double DD7Ejp5Tw2;

	[CompilerGenerated]
	private static double ERTEHFAUD4;

	[CompilerGenerated]
	private static double qLuESpIZUS;

	[CompilerGenerated]
	private static double QdsEkGYUvZ;

	[CompilerGenerated]
	private static double eAeEfRTMxl;

	[CompilerGenerated]
	private static double NX2EONG7VO;

	[CompilerGenerated]
	private static double HmKE0coX7v;

	[CompilerGenerated]
	private static double ftgEgGIZtC;

	[CompilerGenerated]
	private static double cC8ETfJaDu;

	[CompilerGenerated]
	private static double eFKEUO9TY2;

	[CompilerGenerated]
	private static double neNEDDu6KP;

	[CompilerGenerated]
	private static double XatEsitlvU;

	[CompilerGenerated]
	private static double moBEPquQuG;

	[CompilerGenerated]
	private static double B3lE1vUEgv;

	[CompilerGenerated]
	private static double FRyEY4hs0v;

	[CompilerGenerated]
	private static double ytkEtOaHhT;

	[CompilerGenerated]
	private static double aFMExCDlBi;

	[CompilerGenerated]
	private static double mwMEiCauVI;

	[CompilerGenerated]
	private static double MRlE93lr3e;

	public static bool brake_only_for_safe;

	public static int safe_additional_fork_stop;

	public static int LiftChangeStopLoop;

	public static double AdaptiveAngleLimitationK;

	public static double MaxAdaptiveY;

	public static AGVType AGVType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gDBJf4PNSr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gDBJf4PNSr = value;
		}
	}

	public static OdomType OdomType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return El7JOM27EU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			El7JOM27EU = value;
		}
	}

	public static double CycleTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return jfGJ0q2Gqj;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			jfGJ0q2Gqj = value;
		}
	}

	public static bool steering_drive
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return J59JgUUCIq;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			J59JgUUCIq = value;
		}
	}

	public static bool steering_velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gslJTx4xMu;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gslJTx4xMu = value;
		}
	}

	public static bool independent_brake
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xMaJUP9FHY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xMaJUP9FHY = value;
		}
	}

	public static double ChangeSegmentsDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return MbyJDyWI19;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			MbyJDyWI19 = value;
		}
	}

	public static double SeekLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dk7JsSNJXp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			dk7JsSNJXp = value;
		}
	}

	public static double Acceleration
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return CWbJPxfJts;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			CWbJPxfJts = value;
		}
	}

	public static double AccelerationTurn
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LTVJ158w6y;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			LTVJ158w6y = value;
		}
	}

	public static double AccLimit
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JbmJY8kl28;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JbmJY8kl28 = value;
		}
	}

	public static double AngleSpeedLimit
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return peSJt3sS6S;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			peSJt3sS6S = value;
		}
	}

	public static double AdaptivePickUpTargetTrayLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mlsJxR3q9v;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			mlsJxR3q9v = value;
		}
	}

	public static double AdaptivePickUpKalpha
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return THmJiYLWrr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			THmJiYLWrr = value;
		}
	}

	public static double AdaptivePickUpKbeta
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OTEJ926Ta5;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			OTEJ926Ta5 = value;
		}
	}

	public static double AdaptivePickUpKrho
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return agLJ4TCXKb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			agLJ4TCXKb = value;
		}
	}

	public static double AdaptivePickUpKv
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JPDJmtbkcO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JPDJmtbkcO = value;
		}
	}

	public static double AdaptiveMaxVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return fT5JZwY9wi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			fT5JZwY9wi = value;
		}
	}

	public static double AdaptiveMaxVelocityLine
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return o8CJVcRZIq;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			o8CJVcRZIq = value;
		}
	}

	public static double AdaptiveSpeedKp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WxqJLn6yEg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			WxqJLn6yEg = value;
		}
	}

	public static double AdaptiveSpeedKi
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return QN9JznvBtN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			QN9JznvBtN = value;
		}
	}

	public static double AdaptiveSpeedKd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WoidXfIo5K;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			WoidXfIo5K = value;
		}
	}

	public static int AdaptiveVelocitySetZeroCounts
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return PLrd342iU3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			PLrd342iU3 = value;
		}
	}

	public static double AdaptiveLineControlKd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return oo3dJknjgO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			oo3dJknjgO = value;
		}
	}

	public static double AdaptiveLineControlKh
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return htadd0XOJr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			htadd0XOJr = value;
		}
	}

	public static double AdaptiveAccuracy
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return lhsdEX9M2X;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			lhsdEX9M2X = value;
		}
	}

	public static bool AdaptiveAngleClosedLoop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gxsdl83rp9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gxsdl83rp9 = value;
		}
	}

	public static double MaxIntegral
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return BtedbedBoy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			BtedbedBoy = value;
		}
	}

	public static double SpeedKp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return y1CdWMLFtW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			y1CdWMLFtW = value;
		}
	}

	public static double SpeedKi
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return lOAdF6Qce3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			lOAdF6Qce3 = value;
		}
	}

	public static double SpeedKd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rvWdwI7Yce;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			rvWdwI7Yce = value;
		}
	}

	public static double PSEnableDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return BM9d7CQhlG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			BM9d7CQhlG = value;
		}
	}

	public static double PSReachDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bN2dc7HcOy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			bN2dc7HcOy = value;
		}
	}

	public static double PSCompleteVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DLpdQNTrTy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DLpdQNTrTy = value;
		}
	}

	public static double PSDistanceKp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return a13dnGgHdr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			a13dnGgHdr = value;
		}
	}

	public static double PSAAdditionalDist
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return k1udB9M1mJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			k1udB9M1mJ = value;
		}
	}

	public static double PSADistanceKi
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ifFdCwUws2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ifFdCwUws2 = value;
		}
	}

	public static double PSBDistanceKi
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JN6dpuMBpN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JN6dpuMBpN = value;
		}
	}

	public static double PSADistanceKd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return k0Pday5A44;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			k0Pday5A44 = value;
		}
	}

	public static double PSBDistanceKd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zkGd2w6tjJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zkGd2w6tjJ = value;
		}
	}

	public static double PSMaxIntegral
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return saIdRYlPxx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			saIdRYlPxx = value;
		}
	}

	public static bool PSANoBack
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iind6k7w73;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			iind6k7w73 = value;
		}
	}

	public static bool PSAdaptivePd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wdsdvSXeox;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wdsdvSXeox = value;
		}
	}

	public static double ACDistanceKp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rPbdqwvT87;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			rPbdqwvT87 = value;
		}
	}

	public static double ACBackwardK
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WLqdMuHXGW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			WLqdMuHXGW = value;
		}
	}

	public static double ACDistanceKi
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return vKUdyYWsZH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			vKUdyYWsZH = value;
		}
	}

	public static double ACDistanceKd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return waTdNwVlmk;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			waTdNwVlmk = value;
		}
	}

	public static double ACAngleKp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return T54dInQRQu;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			T54dInQRQu = value;
		}
	}

	public static double AngleStageDist
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return re5doRr8SR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			re5doRr8SR = value;
		}
	}

	public static double AngleStageKp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return UO7drHWcZR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			UO7drHWcZR = value;
		}
	}

	public static double AngleStageKd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return v89d54dXBC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			v89d54dXBC = value;
		}
	}

	public static double ACDistanceMaxIntegral
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zbjdAc3GoZ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zbjdAc3GoZ = value;
		}
	}

	public static bool AngleServoManual
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return V3wdGf76TF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			V3wdGf76TF = value;
		}
	}

	public static bool AngleServo
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mohdurtv4K;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			mohdurtv4K = value;
		}
	}

	public static double AngleSaltation
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return S9NdKAQoNo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			S9NdKAQoNo = value;
		}
	}

	public static double MaxTimeAngleSaltation
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return HR0d88Oh1L;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			HR0d88Oh1L = value;
		}
	}

	public static double MaxVelocityTurn
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return H8Bdh4RLnF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			H8Bdh4RLnF = value;
		}
	}

	public static double line_min_velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return UbTdeF2xaX;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			UbTdeF2xaX = value;
		}
	}

	public static double arc_min_velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WwxdjZpYTd;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			WwxdjZpYTd = value;
		}
	}

	public static double spline_velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FZEdHQjoG7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FZEdHQjoG7 = value;
		}
	}

	public static double angle_velocity_factor
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Tc1dSAnrSn;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Tc1dSAnrSn = value;
		}
	}

	public static double spline_delay_loop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return I5SdkCAh8W;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			I5SdkCAh8W = value;
		}
	}

	public static double max_spline_acc
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return jCMdfm0UjO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			jCMdfm0UjO = value;
		}
	}

	public static double ACDirectionalKp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TkydODD5CY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TkydODD5CY = value;
		}
	}

	public static bool is_spline_high_speed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return y9ud063i9X;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			y9ud063i9X = value;
		}
	}

	public static double spline_back_minimum_dist
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return L88dghN2SJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			L88dghN2SJ = value;
		}
	}

	public static double derailment_dist
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return UvvdTIB3KO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			UvvdTIB3KO = value;
		}
	}

	public static double derailment_angle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GradUS4UMS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GradUS4UMS = value;
		}
	}

	public static double[] lift_up_pidve
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TJ3dDUNpSi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TJ3dDUNpSi = value;
		}
	}

	public static double[] lift_down_pidve
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wgedsJ7ZE9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wgedsJ7ZE9 = value;
		}
	}

	public static double[] lift_frontback_pidve
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LUidPpPUNC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			LUidPpPUNC = value;
		}
	}

	public static double[] lift_leftright_pidve
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qrKd1vp6Dp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			qrKd1vp6Dp = value;
		}
	}

	public static double[] lift_tilt_pidve
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return F3KdYMUOsR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			F3KdYMUOsR = value;
		}
	}

	public static double[] lift_clamp_pidve
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FqVdt88kVa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FqVdt88kVa = value;
		}
	}

	public static double[] angle_pidve
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TvJdx8xLjb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TvJdx8xLjb = value;
		}
	}

	public static double max_steering_angle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FwLdiWcTn0;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FwLdiWcTn0 = value;
		}
	}

	public static bool enable_c_filter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Uv1d9X7HFr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Uv1d9X7HFr = value;
		}
	}

	public static int c_filter_time
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return J0td4fTpCB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			J0td4fTpCB = value;
		}
	}

	public static bool enable_z_filter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return A4BdmELbHO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			A4BdmELbHO = value;
		}
	}

	public static int z_filter_time
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TM1dZYvCXP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TM1dZYvCXP = value;
		}
	}

	public static bool enable_x_filter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tgOdVR13OH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tgOdVR13OH = value;
		}
	}

	public static int x_filter_time
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return MsMdLnGk1h;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			MsMdLnGk1h = value;
		}
	}

	public static bool enable_y_filter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VNPdz488RJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			VNPdz488RJ = value;
		}
	}

	public static int y_filter_time
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ssdEXLsPT1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ssdEXLsPT1 = value;
		}
	}

	public static double end_point_deceleration
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bNTE3xuEuP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			bNTE3xuEuP = value;
		}
	}

	public static double speed_servo_reinit_thres
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xoWEJpqV5e;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xoWEJpqV5e = value;
		}
	}

	public static int open_break_loop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return MuEEdMaqKy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			MuEEdMaqKy = value;
		}
	}

	public static bool turn_angle_first
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return RdXEEcWgUg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			RdXEEcWgUg = value;
		}
	}

	public static double emergency_deceleration
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Kw8ElwQtFu;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Kw8ElwQtFu = value;
		}
	}

	public static double turn_emergency_deceleration
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xJSEb5Zekp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xJSEb5Zekp = value;
		}
	}

	public static double normal_deceleration
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return HjMEWh4nco;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			HjMEWh4nco = value;
		}
	}

	public static int min_break_loop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return J3QEFRdti5;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			J3QEFRdti5 = value;
		}
	}

	public static double first_break_velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Ju2EwW0d2t;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Ju2EwW0d2t = value;
		}
	}

	public static double second_break_velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return An1E753aFB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			An1E753aFB = value;
		}
	}

	public static double third_break_velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return E1yEcDVchb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			E1yEcDVchb = value;
		}
	}

	public static double StopSpeedKp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return QuSEQQHniA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			QuSEQQHniA = value;
		}
	}

	public static double StopSpeedKi
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GtFEn0VGBj;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GtFEn0VGBj = value;
		}
	}

	public static double StopSpeedKd
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return l1CEBmGU7Q;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			l1CEBmGU7Q = value;
		}
	}

	public static double MaxSpeedDiff
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return o60ECRXfAS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			o60ECRXfAS = value;
		}
	}

	public static double directional_accurate_dist
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gpFEpxiaTo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gpFEpxiaTo = value;
		}
	}

	public static double back_directional_shift
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Wh2EauIQNF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Wh2EauIQNF = value;
		}
	}

	public static double PSClearVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DsAE2Yrj8B;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DsAE2Yrj8B = value;
		}
	}

	public static double ForkClearVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ibeER88A0H;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ibeER88A0H = value;
		}
	}

	public static double MaxLiftAccX
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eKIE6bvZqs;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eKIE6bvZqs = value;
		}
	}

	public static double MaxLiftAccY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return q1uEvDrPAV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			q1uEvDrPAV = value;
		}
	}

	public static double MaxLiftAccZ
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VqDEqOMby9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			VqDEqOMby9 = value;
		}
	}

	public static double MaxLiftAccT
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return cb7EMaMXYa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			cb7EMaMXYa = value;
		}
	}

	public static double MaxLiftAccC
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return y5WEyI3kgb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			y5WEyI3kgb = value;
		}
	}

	public static bool all_spline
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tlrENMvy6r;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tlrENMvy6r = value;
		}
	}

	public static double MinLiftSpeed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SW5EIXvLpl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SW5EIXvLpl = value;
		}
	}

	public static int LiftUpSpeedFilter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ydREo6LPaG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ydREo6LPaG = value;
		}
	}

	public static bool AdjustTheta
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VtUErdBG1C;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			VtUErdBG1C = value;
		}
	}

	public static double min_spline_radius
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KdNE5G6WFR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			KdNE5G6WFR = value;
		}
	}

	public static double[] driving_stuck_diagnose
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return odWEA0ymPA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			odWEA0ymPA = value;
		}
	}

	public static double[] liftx_stuck_diagnose
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return RuGEG1XvST;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			RuGEG1XvST = value;
		}
	}

	public static double[] lifty_stuck_diagnose
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return hGZEu8K9Uo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			hGZEu8K9Uo = value;
		}
	}

	public static double[] liftz_stuck_diagnose
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TV1EKDvMBQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TV1EKDvMBQ = value;
		}
	}

	public static double[] liftt_stuck_diagnose
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return jtfE8SqMpJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			jtfE8SqMpJ = value;
		}
	}

	public static double[] liftc_stuck_diagnose
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SYWEhxn8lB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SYWEhxn8lB = value;
		}
	}

	public static double[] steering_stuck_diagnose
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tcEEevg8mc;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tcEEevg8mc = value;
		}
	}

	public static double AdaptiveXThres
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DD7Ejp5Tw2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DD7Ejp5Tw2 = value;
		}
	}

	public static double AdaptiveNegXThres
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ERTEHFAUD4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ERTEHFAUD4 = value;
		}
	}

	public static double AutoAdjustDistFactor
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qLuESpIZUS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			qLuESpIZUS = value;
		}
	}

	public static double AutoAdjustForkLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return QdsEkGYUvZ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			QdsEkGYUvZ = value;
		}
	}

	public static double AutoAdjustForkToArm
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eAeEfRTMxl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eAeEfRTMxl = value;
		}
	}

	public static double AdaptiveKrho
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return NX2EONG7VO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			NX2EONG7VO = value;
		}
	}

	public static double AdaptiveKalpha
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return HmKE0coX7v;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			HmKE0coX7v = value;
		}
	}

	public static double AdaptiveKbeta
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ftgEgGIZtC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ftgEgGIZtC = value;
		}
	}

	public static double AdaptiveKangle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return cC8ETfJaDu;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			cC8ETfJaDu = value;
		}
	}

	public static double AdaptiveSpeed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eFKEUO9TY2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eFKEUO9TY2 = value;
		}
	}

	public static double AdaptiveTorlerance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return neNEDDu6KP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			neNEDDu6KP = value;
		}
	}

	public static double SteeringAngleCorrectionFactor
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return XatEsitlvU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			XatEsitlvU = value;
		}
	}

	public static double AdaptivePreservedDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return moBEPquQuG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			moBEPquQuG = value;
		}
	}

	public static double RudderShiftY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return B3lE1vUEgv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			B3lE1vUEgv = value;
		}
	}

	public static double RelativeAdaptiveXThres
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FRyEY4hs0v;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FRyEY4hs0v = value;
		}
	}

	public static double RelativeAdaptiveNegXThres
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ytkEtOaHhT;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ytkEtOaHhT = value;
		}
	}

	public static double RelativeAdaptiveYThres
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return aFMExCDlBi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			aFMExCDlBi = value;
		}
	}

	public static double RelativeAdaptiveTThres
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mwMEiCauVI;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			mwMEiCauVI = value;
		}
	}

	public static double DelayTimeSpeed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return MRlE93lr3e;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			MRlE93lr3e = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MotionConfig()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		new MotionConfig_nested().LoadConfigFile("Motion.config");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void iKmJHwaros()
	{
		AdaptiveXThres = 0.5;
		AdaptiveNegXThres = 0.5;
		RelativeAdaptiveNegXThres = 0.1;
		RelativeAdaptiveXThres = 0.1;
		RelativeAdaptiveYThres = 0.1;
		RelativeAdaptiveTThres = 0.1;
		AutoAdjustDistFactor = 0.35;
		AutoAdjustForkLength = 1.0;
		AutoAdjustForkToArm = 1.3;
		SteeringAngleCorrectionFactor = 0.0;
		AdaptiveKrho = 3.0;
		AdaptiveKalpha = 8.0;
		AdaptiveKbeta = -1.5;
		AdaptiveKangle = 3.0;
		AdaptiveSpeed = 0.2;
		AdaptiveTorlerance = 0.03;
		CycleTime = 0.01;
		max_steering_angle = Math.PI / 2.0;
		MinLiftSpeed = 0.0;
		AccLimit = 100.0;
		AngleSpeedLimit = 100.0;
		derailment_dist = 0.5;
		derailment_angle = 0.5;
		ChangeSegmentsDistance = 0.02;
		AngleSaltation = 10.0;
		turn_angle_first = true;
		open_break_loop = 0;
		AngleStageDist = 0.3;
		AngleStageKp = 3.5;
		AngleStageKd = 100.0;
		AdjustTheta = true;
		Acceleration = 0.3;
		AccelerationTurn = 0.3;
		angle_velocity_factor = 0.1;
		emergency_deceleration = 100.0;
		turn_emergency_deceleration = 4.0;
		normal_deceleration = 1.5;
		min_break_loop = 5;
		first_break_velocity = 0.3;
		second_break_velocity = 0.1;
		third_break_velocity = 0.1;
		StopSpeedKp = 1.0;
		StopSpeedKi = 0.0;
		StopSpeedKd = 0.0;
		MaxIntegral = 0.5;
		SpeedKp = 1.0;
		SpeedKi = 0.0;
		SpeedKd = 0.0;
		speed_servo_reinit_thres = 0.2;
		MaxSpeedDiff = 10.0;
		PSEnableDistance = 0.3;
		PSReachDistance = 0.01;
		PSCompleteVelocity = 0.01;
		PSAAdditionalDist = 0.02;
		PSADistanceKi = 0.01;
		PSBDistanceKi = 0.005;
		PSMaxIntegral = 1.0;
		end_point_deceleration = 0.5;
		MaxVelocityTurn = 0.6;
		line_min_velocity = 0.0;
		arc_min_velocity = 0.0;
		spline_velocity = 0.6;
		max_spline_acc = 0.5;
		is_spline_high_speed = false;
		spline_back_minimum_dist = 1.0;
		ACDistanceKi = 0.0;
		ACDistanceKd = 0.0;
		ACDistanceMaxIntegral = 1.0;
		ACDirectionalKp = 0.5;
		ACAngleKp = 0.5;
		directional_accurate_dist = 3.0;
		back_directional_shift = 0.0;
		enable_z_filter = false;
		z_filter_time = 10;
		enable_x_filter = false;
		x_filter_time = 10;
		enable_y_filter = false;
		y_filter_time = 10;
		enable_c_filter = false;
		c_filter_time = 10;
		PSANoBack = true;
		all_spline = false;
		steering_drive = true;
		PSAdaptivePd = false;
		independent_brake = true;
		steering_velocity = true;
		PSClearVelocity = 0.05;
		LiftUpSpeedFilter = 10;
		MaxLiftAccX = 0.3;
		MaxLiftAccY = 0.3;
		MaxLiftAccZ = 0.3;
		MaxLiftAccT = 0.3;
		MaxLiftAccC = 0.3;
		ForkClearVelocity = 0.03;
		min_spline_radius = 0.6;
		AngleServoManual = false;
		AdaptivePickUpTargetTrayLength = 1.0;
		AdaptivePickUpKalpha = 2.2;
		AdaptivePickUpKbeta = -2.9;
		AdaptivePickUpKrho = 0.1;
		AdaptivePickUpKv = 0.25;
		AdaptiveMaxVelocity = 0.05;
		AdaptiveMaxVelocityLine = 0.5;
		AdaptiveSpeedKp = 0.1;
		AdaptiveSpeedKi = 0.01;
		AdaptiveSpeedKd = 0.0;
		AdaptiveVelocitySetZeroCounts = 50;
		AdaptiveLineControlKd = 0.2;
		AdaptiveLineControlKh = 1.0;
		AdaptiveAccuracy = 0.03;
		AdaptiveAngleClosedLoop = true;
		AngleServo = false;
		AdaptivePreservedDistance = 0.1;
		RudderShiftY = 0.0;
		brake_only_for_safe = true;
		safe_additional_fork_stop = 100;
		LiftChangeStopLoop = 50;
		MaxAdaptiveY = 0.15;
		AdaptiveAngleLimitationK = 5.0;
		DelayTimeSpeed = 0.5;
		if (AGVType == AGVType.Carry)
		{
			AngleServo = true;
			emergency_deceleration = 6.0;
			StopSpeedKp = 0.0;
			SpeedKd = 0.0;
			PSCompleteVelocity = 0.03;
			speed_servo_reinit_thres = 0.1;
			turn_angle_first = false;
			OdomType = OdomType.SteeringOdom;
		}
		else if (AGVType != AGVType.Storage)
		{
			if (AGVType == AGVType.Reach)
			{
				OdomType = OdomType.DirectionalOdom;
				steering_velocity = false;
			}
			else if (AGVType == AGVType.CounterBalanced)
			{
				OdomType = OdomType.DirectionalOdom;
				enable_z_filter = true;
				open_break_loop = 50;
				steering_velocity = false;
				independent_brake = false;
			}
			else if (AGVType == AGVType.Trailer)
			{
				OdomType = OdomType.DirectionalOdom;
				max_steering_angle = Math.PI / 3.0;
				turn_emergency_deceleration = 100.0;
				steering_drive = false;
				steering_velocity = false;
				PSAdaptivePd = true;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static double[] Y1YJSHuBRD(IDictionary<string, string> P_0, string P_1, double[] P_2)
	{
		double[] result = P_2;
		if (P_0.ContainsKey(P_1))
		{
			result = OmMJkDhUJ2(P_0, P_1);
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static double[] OmMJkDhUJ2(IDictionary<string, string> P_0, string P_1)
	{
		string text = P_0[P_1];
		List<double> list = new List<double>();
		string[] array = text.Split(new char[1] { ',' });
		foreach (string s in array)
		{
			list.Add(double.Parse(s));
		}
		return list.ToArray();
	}
}
