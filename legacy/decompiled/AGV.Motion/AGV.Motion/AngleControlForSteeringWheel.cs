using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class AngleControlForSteeringWheel
{
	private PIDPositionController Yc283jvgl;

	private PIDPositionController mcJhLWYSZ;

	private IList<ISegment> H0beIhdyw;

	private DeltaForLineSegment EWUjTsrpx;

	private DeltaForArcSegment wtiHmulim;

	private ISegment FfFSfVa3p;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AngleControlForSteeringWheel()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		Yc283jvgl = new PIDPositionController();
		mcJhLWYSZ = new PIDPositionController();
		base._002Ector();
		EWUjTsrpx = new DeltaForLineSegment();
		wtiHmulim = new DeltaForArcSegment();
		Yc283jvgl.IniController(MotionConfig.AngleStageKp, 0.0, MotionConfig.AngleStageKd, 0.0, 0.0, 0.0);
		mcJhLWYSZ.IniController(MotionConfig.ACDistanceKp, MotionConfig.ACDistanceKi, MotionConfig.ACDistanceKd, MotionConfig.ACDistanceMaxIntegral, 0.0, 0.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void IniAngleControl(ISegment adaptive_seg, IList<ISegment> segmentsOfSeek)
	{
		if (adaptive_seg != null)
		{
			Point start = adaptive_seg.Start - new Vector(MotionConfig.SeekLength, adaptive_seg.EndDirection);
			Point end = adaptive_seg.End - new Vector(MotionConfig.SeekLength, adaptive_seg.EndDirection);
			FfFSfVa3p = new LineSegment(start, end);
			Logger.LogAGVInformation("运动控制,参考路径", FfFSfVa3p);
		}
		else
		{
			FfFSfVa3p = null;
		}
		H0beIhdyw = segmentsOfSeek;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double gYxAl3pf6(double P_0, double P_1, double P_2, bool P_3)
	{
		double num = P_1 - Math.Tan(P_0) * MotionConfig.RudderShiftY * (double)(P_3 ? 1 : (-1));
		if (num < 0.001)
		{
			num = 0.001;
		}
		return Math.Atan2(P_2 * Math.Tan(P_0), num) * (double)(P_3 ? 1 : (-1));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetAngle(StructMovingParameters movingParameters, int index, Posture fArmPosture, Posture fSeekPosture, double seekLength, double fAngleSteering, double fAVelocity, bool pathForward, ISegment directional_seg, double distToEnd)
	{
		if ((movingParameters.AdaptiveMode || movingParameters.RelativeAdaptiveMode) && index != H0beIhdyw.Count - 1)
		{
			return GetAngleAdaptive(movingParameters, index, fArmPosture, fSeekPosture, seekLength, fAngleSteering, fAVelocity, pathForward, directional_seg, distToEnd);
		}
		ISegment segment = H0beIhdyw[index];
		double num = lBSKZBDIm(fSeekPosture, segment);
		double angleError = GetAngleError(fSeekPosture, segment, fArmPosture, pathForward);
		double num2 = lBSKZBDIm(fArmPosture, directional_seg);
		double value = Math.Sqrt(Math.Pow(seekLength * Math.Sin(fAngleSteering), 2.0) + Math.Pow(movingParameters.Length * Math.Cos(fAngleSteering), 2.0)) * fAVelocity / movingParameters.Length;
		value = Math.Abs(value);
		double num3 = 0.0;
		if (!pathForward && segment is LineSegment && !movingParameters.AdaptiveMode && !movingParameters.RelativeAdaptiveMode)
		{
			num3 = MotionConfig.ACAngleKp;
		}
		double num4 = 0.0;
		if (!pathForward && segment is LineSegment && distToEnd < MotionConfig.directional_accurate_dist && !movingParameters.AdaptiveMode && !movingParameters.RelativeAdaptiveMode)
		{
			num4 = MotionConfig.ACDirectionalKp;
			num2 += MotionConfig.back_directional_shift;
		}
		if (!pathForward && segment is ArcSegment)
		{
			num4 = MotionConfig.ACDirectionalKp;
			num2 += MotionConfig.back_directional_shift;
		}
		if (!pathForward && segment is SplineSegment)
		{
			num4 = MotionConfig.ACDirectionalKp;
			num2 += MotionConfig.back_directional_shift;
		}
		double num5 = 0.0 - num - num3 * angleError - num2 * num4;
		if (!pathForward)
		{
			num5 *= MotionConfig.ACBackwardK;
		}
		if (!pathForward && MotionConfig.AGVType == AGVType.CounterBalanced)
		{
			mcJhLWYSZ.SetPd(MotionConfig.ACDistanceKd / 2.0);
		}
		else
		{
			mcJhLWYSZ.SetPd(MotionConfig.ACDistanceKd);
		}
		bool isCompleted;
		double num6 = mcJhLWYSZ.GetValue(0.0, num5, out isCompleted, 100.0, 0.01, 0.005) / (value * MotionConfig.angle_velocity_factor + 0.1);
		if (num6 > 1.0)
		{
			num6 = 1.0;
		}
		else if (num6 < -1.0)
		{
			num6 = -1.0;
		}
		double num7 = Math.Asin(num6);
		if (num7 > 0.5236)
		{
			num7 = 0.5236;
		}
		else if (num7 < -0.5236)
		{
			num7 = -0.5236;
		}
		double distance = 0.0;
		double distance2 = 0.0;
		double num8;
		if (segment is LineSegment)
		{
			num8 = segment.EndDirection.Value;
		}
		else if (segment is ArcSegment)
		{
			ArcSegment arcSegment = segment as ArcSegment;
			num8 = (new Point(fSeekPosture.X, fSeekPosture.Y) - arcSegment.Center).Radian.Value + Math.PI / 2.0 * (double)(arcSegment.Counterclockwise ? 1 : (-1));
		}
		else if (segment is SplineSegment)
		{
			SplineSegment splineSegment = segment as SplineSegment;
			double num9 = splineSegment.ReferenceOrientation(fSeekPosture.GetPosition());
			if (num9 > 10000.0)
			{
				num9 = fArmPosture.Theata + Math.PI * (double)((!pathForward) ? 1 : 0);
			}
			num8 = ((Radian)(num9 + splineSegment.ReferenceSteeringAngle(fSeekPosture.GetPosition()))).Value;
			double num10 = Math.Atan2(seekLength * Math.Tan(fAngleSteering), movingParameters.Length) * (double)(pathForward ? 1 : (-1));
			distance = Math.Cos(((Radian)num8 - (fArmPosture.Theata + Math.PI * (double)((!pathForward) ? 1 : 0)) - num10).Value) * MotionConfig.CycleTime * MotionConfig.spline_delay_loop * value;
			num8 = ((Radian)(num9 + splineSegment.ReferenceSteeringAngle(fSeekPosture.GetPosition(), distance))).Value;
		}
		else
		{
			B_SplineSegments b_SplineSegments = segment as B_SplineSegments;
			double num11 = b_SplineSegments.ReferenceOrientation(fSeekPosture.GetPosition());
			if (num11 > 10000.0)
			{
				num11 = fArmPosture.Theata + Math.PI * (double)((!pathForward) ? 1 : 0);
			}
			num8 = ((Radian)(num11 + b_SplineSegments.ReferenceSteeringAngle(fSeekPosture.GetPosition()))).Value;
			double num12 = Math.Atan2(seekLength * Math.Tan(fAngleSteering), movingParameters.Length) * (double)(pathForward ? 1 : (-1));
			distance2 = Math.Cos(((Radian)num8 - (fArmPosture.Theata + Math.PI * (double)((!pathForward) ? 1 : 0)) - num12).Value) * MotionConfig.CycleTime * MotionConfig.spline_delay_loop * value;
			num8 = ((Radian)(num11 + b_SplineSegments.ReferenceSteeringAngle(fSeekPosture.GetPosition(), distance2))).Value;
		}
		Radian radian = (Radian)(num8 - (fArmPosture.Theata + Math.PI * (double)((!pathForward) ? 1 : 0)) + num7);
		if (radian.Value > 1.5697963267948967)
		{
			radian = (Radian)1.5697963267948967;
		}
		else if (radian.Value < -1.5697963267948967)
		{
			radian = (Radian)(-1.5697963267948967);
		}
		double num13 = gYxAl3pf6(radian.Value, seekLength, movingParameters.Length, pathForward);
		double num14;
		if (segment is LineSegment)
		{
			num14 = 0.0;
		}
		else if (!(segment is ArcSegment))
		{
			num14 = ((!(segment is SplineSegment)) ? (segment as B_SplineSegments).ReferenceSteeringAngle(fSeekPosture.GetPosition(), distance2) : (segment as SplineSegment).ReferenceSteeringAngle(fSeekPosture.GetPosition(), distance));
		}
		else
		{
			ArcSegment arcSegment2 = segment as ArcSegment;
			num14 = Math.Asin(seekLength / arcSegment2.SignedRadius);
		}
		double num15 = gYxAl3pf6(num14, seekLength, movingParameters.Length, pathForward);
		double num16 = num13 - num15;
		double num17 = 0.4 / (value * value + 1.0);
		if (num16 > num17)
		{
			num16 = num17;
		}
		else if (num16 < 0.0 - num17)
		{
			num16 = 0.0 - num17;
		}
		double num18 = num15 + num16;
		return qt4uWtRTB(movingParameters, num18);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetAngleAdaptive(StructMovingParameters movingParameters, int index, Posture fArmPosture, Posture fSeekPosture, double seekLength, double fAngleSteering, double fAVelocity, bool pathForward, ISegment directional_seg, double distToEnd)
	{
		Posture posture = new Posture(directional_seg.End.X, directional_seg.End.Y, directional_seg.EndDirection.Value);
		Logger.LogAGVInformation("运动控制,goal", posture);
		Vector vector = posture.GetPosition() - fArmPosture.GetPosition();
		double num = Math.Abs(vector.Length);
		double num2 = fArmPosture.Theata;
		if (!pathForward)
		{
			num2 += Math.PI;
		}
		new Vector(Math.Cos(num2), Math.Sin(num2));
		Vector vector2 = new Vector(Math.Cos(posture.Theata), Math.Sin(posture.Theata));
		double num3 = Math.Atan2((new Transform2D(fArmPosture.X, fArmPosture.Y, num2).Inverse() * new Transform2D(posture)).y, 0.3);
		double num4 = gq5GV0AHO(vector, vector2);
		double num5 = 0.0;
		double num6 = 0.0;
		if (num < 0.3)
		{
			num5 = 0.3;
			double num7 = directional_seg.EndDirection.Value + (pathForward ? 0.0 : Math.PI) - fArmPosture.Theata;
			num7 = ((Radian)num7).Value;
			num6 = MotionConfig.AdaptiveKangle * (num7 + 0.25 * num3);
		}
		else
		{
			num5 = MotionConfig.AdaptiveKrho * num;
			num6 = MotionConfig.AdaptiveKalpha * num3 + MotionConfig.AdaptiveKbeta * num4;
		}
		double num8 = Math.Atan2(num6 * movingParameters.Length, num5);
		double num9 = gYxAl3pf6(num8, movingParameters.Length, movingParameters.Length, pathForward);
		if (FfFSfVa3p != null && num >= 0.3)
		{
			double num10 = lBSKZBDIm(SplineSegment.DirectionalToSteering(fArmPosture, MotionConfig.SeekLength), FfFSfVa3p);
			double value = (FfFSfVa3p.EndDirection + Math.PI - fArmPosture.Theata).Value;
			double num11 = MotionConfig.AdaptiveAngleLimitationK * (num10 + MotionConfig.MaxAdaptiveY) + value;
			double num12 = MotionConfig.AdaptiveAngleLimitationK * (num10 - MotionConfig.MaxAdaptiveY) + value;
			Logger.LogAGVInformation("运动控制,限制舵角", num11, num12, value);
			if (num9 > num11)
			{
				num9 = num11;
			}
			else if (num9 < num12)
			{
				num9 = num12;
			}
		}
		if (Math.Abs(num9) > MotionConfig.max_steering_angle)
		{
			num9 = (double)Math.Sign(num9) * MotionConfig.max_steering_angle;
		}
		return num9;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double gq5GV0AHO(Vector P_0, Vector P_1)
	{
		if (P_0.Length * P_1.Length == 0.0)
		{
			return 0.0;
		}
		double num = (P_0.X * P_1.X + P_0.Y * P_1.Y) / (P_0.Length * P_1.Length);
		if (num > 1.0)
		{
			num = 1.0;
		}
		if (num < -1.0)
		{
			num = -1.0;
		}
		double num2 = Math.Acos(num);
		double num3 = P_0.X * P_1.Y - P_1.X * P_0.Y;
		return num2 * (double)((num3 > 0.0) ? 1 : (-1));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetAngle3(StructMovingParameters movingParameters, Posture fArmPosture, double fVelocity, Radian end_direction, bool forward)
	{
		double num = end_direction.Value + (forward ? 0.0 : Math.PI) - fArmPosture.Theata;
		num = ((Radian)num).Value;
		bool isCompleted;
		double value = Yc283jvgl.GetValue(0.0, 0.0 - num, out isCompleted);
		if (Math.Abs(fVelocity) < 0.01)
		{
			return 0.0;
		}
		if (Math.Abs(fVelocity) < 0.2)
		{
			fVelocity = (double)Math.Sign(fVelocity) * 0.2;
		}
		double num2 = movingParameters.Length * value / fVelocity;
		if (Math.Abs(num2) > 0.5)
		{
			num2 = (double)Math.Sign(num2) * 0.5;
		}
		return Math.Asin(num2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double qt4uWtRTB(StructMovingParameters P_0, double P_1)
	{
		double num = P_1;
		if (num > MotionConfig.max_steering_angle - 0.001)
		{
			num = MotionConfig.max_steering_angle - 0.001;
		}
		else if (num < 0.0 - MotionConfig.max_steering_angle + 0.001)
		{
			num = 0.0 - MotionConfig.max_steering_angle + 0.001;
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double lBSKZBDIm(Posture P_0, ISegment P_1)
	{
		if (P_1 is LineSegment)
		{
			return EWUjTsrpx.GetDistance(P_1 as LineSegment, P_0);
		}
		if (P_1 is ArcSegment)
		{
			return wtiHmulim.GetDistance(P_1 as ArcSegment, P_0);
		}
		if (P_1 is SplineSegment)
		{
			return (P_1 as SplineSegment).DistanceFrom(P_0.GetPosition());
		}
		return (P_1 as B_SplineSegments).DistanceFrom(P_0.GetPosition());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetAngleError(Posture virtual_steering_pos, ISegment virtual_steering_segment, Posture directional_pos, bool forward)
	{
		Radian radian;
		if (virtual_steering_segment is LineSegment)
		{
			radian = (virtual_steering_segment as LineSegment).EndDirection;
		}
		else if (!(virtual_steering_segment is ArcSegment))
		{
			radian = ((virtual_steering_segment is SplineSegment) ? ((Radian)(virtual_steering_segment as SplineSegment).ReferenceOrientation(virtual_steering_pos.GetPosition())) : ((!(virtual_steering_segment is B_SplineSegments)) ? virtual_steering_segment.EndDirection : ((Radian)(virtual_steering_segment as B_SplineSegments).ReferenceOrientation(virtual_steering_pos.GetPosition()))));
		}
		else
		{
			ArcSegment arcSegment = virtual_steering_segment as ArcSegment;
			radian = (SplineSegment.SteeringToDirectional(new Posture(virtual_steering_pos.X, virtual_steering_pos.Y, directional_pos.Theata + (forward ? 0.0 : Math.PI)), MotionConfig.SeekLength).GetPosition() - arcSegment.Center).Radian + Math.PI / 2.0 * (double)(arcSegment.Counterclockwise ? 1 : (-1));
		}
		return ((Radian)directional_pos.Theata + (forward ? 0.0 : Math.PI) - radian).Value;
	}
}
