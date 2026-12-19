using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

public class SplineSegment : SegmentBase
{
	[CompilerGenerated]
	private readonly Radian pQ4lmrxjH3;

	[CompilerGenerated]
	private readonly double Gx5lZwicJ4;

	[CompilerGenerated]
	private readonly Radian pRplVkAJTP;

	public bool _is_valid;

	[CompilerGenerated]
	private readonly bool O4clLuswFG;

	public double _equivalence_signed_radius;

	public double k0;

	public double k1;

	private List<Posture> Jpilzfsv2N;

	private List<double> yhJbXUlR3W;

	private List<Posture> rfQb3ndGgZ;

	private double[] QdKbJMrqZE;

	private double[] QCFbdcVR1W;

	private Point KQQbELYLgT;

	private int rlUbll9hZv;

	private int DjQbbuEk5E;

	public override Radian EndDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return pQ4lmrxjH3;
		}
	}

	public override double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Gx5lZwicJ4;
		}
	}

	public override Radian StartDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return pRplVkAJTP;
		}
	}

	public bool _is_directional_path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return O4clLuswFG;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SplineSegment(Posture start_pos, Posture end_pos, double radius)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		k0 = 3.0;
		k1 = 3.0;
		Jpilzfsv2N = new List<Posture>();
		yhJbXUlR3W = new List<double>();
		rfQb3ndGgZ = new List<Posture>();
		QdKbJMrqZE = new double[4];
		QCFbdcVR1W = new double[4];
		rlUbll9hZv = -1;
		DjQbbuEk5E = -1;
		base._002Ector(start_pos.GetPosition(), end_pos.GetPosition());
		O4clLuswFG = true;
		_equivalence_signed_radius = radius;
		pQ4lmrxjH3 = (Radian)end_pos.Theata;
		pRplVkAJTP = (Radian)start_pos.Theata;
		Vector vector = new Vector(Math.Cos(StartDirection.Value), Math.Sin(StartDirection.Value));
		Vector vector2 = new Vector(Math.Cos(EndDirection.Value), Math.Sin(EndDirection.Value));
		double num = vector.X * vector2.Y - vector.Y * vector2.X;
		if (Math.Abs(num) < 0.001)
		{
			_is_valid = false;
			return;
		}
		Vector vector3 = base.End - base.Start;
		double num2 = 3.0 * (vector2.Y * vector3.X - vector2.X * vector3.Y);
		double num3 = 3.0 * (vector.X * vector3.Y - vector.Y * vector3.X);
		if (vector3.Length < 0.001)
		{
			_is_valid = false;
			return;
		}
		if (Math.Abs(num2 / vector3.Length) < 0.001)
		{
			_is_valid = false;
			return;
		}
		if (Math.Abs(num3 / vector3.Length) < 0.001)
		{
			_is_valid = false;
			return;
		}
		k0 = num2 / num;
		k1 = num3 / num;
		vector = k0 * vector;
		vector2 = k1 * vector2;
		QdKbJMrqZE[0] = 2.0 * base.Start.X + vector.X - 2.0 * base.End.X + vector2.X;
		QdKbJMrqZE[1] = -3.0 * base.Start.X - 2.0 * vector.X + 3.0 * base.End.X - vector2.X;
		QdKbJMrqZE[2] = vector.X;
		QdKbJMrqZE[3] = base.Start.X;
		QCFbdcVR1W[0] = 2.0 * base.Start.Y + vector.Y - 2.0 * base.End.Y + vector2.Y;
		QCFbdcVR1W[1] = -3.0 * base.Start.Y - 2.0 * vector.Y + 3.0 * base.End.Y - vector2.Y;
		QCFbdcVR1W[2] = vector.Y;
		QCFbdcVR1W[3] = base.Start.Y;
		double num4 = 1.0;
		while (num4 > 0.0)
		{
			double x = Kg5lYmwyeI(num4);
			double y = ds0lt7hX6W(num4);
			double num5 = sMHlxg955C(num4);
			double num6 = LWElif5LIc(num4);
			double theata = Math.Atan2(num6, num5);
			Posture item = new Posture(x, y, theata);
			rfQb3ndGgZ.Add(item);
			double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
			num4 -= 0.01 / num7;
		}
		if (!num4.Equals(0.0))
		{
			Posture item2 = new Posture(base.Start.X, base.Start.Y, StartDirection.Value);
			Gx5lZwicJ4 = (double)rfQb3ndGgZ.Count * 0.01 + rfQb3ndGgZ.Last().GetPosition().DistanceFrom(item2.GetPosition());
			rfQb3ndGgZ.Add(item2);
		}
		Gx5lZwicJ4 = (double)rfQb3ndGgZ.Count * 0.01;
		if (rfQb3ndGgZ.Count < 2)
		{
			_is_valid = false;
			return;
		}
		KQQbELYLgT = base.Start;
		rlUbll9hZv = rfQb3ndGgZ.Count - 1;
		DjQbbuEk5E = rfQb3ndGgZ.Count - 2;
		_is_valid = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private SplineSegment(SplineSegment directional_spline, double shaft_length)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		k0 = 3.0;
		k1 = 3.0;
		Jpilzfsv2N = new List<Posture>();
		yhJbXUlR3W = new List<double>();
		rfQb3ndGgZ = new List<Posture>();
		QdKbJMrqZE = new double[4];
		QCFbdcVR1W = new double[4];
		rlUbll9hZv = -1;
		DjQbbuEk5E = -1;
		base._002Ector(DirectionalToSteering(new Posture(directional_spline.Start.X, directional_spline.Start.Y, directional_spline.StartDirection.Value), shaft_length).GetPosition(), DirectionalToSteering(new Posture(directional_spline.End.X, directional_spline.End.Y, directional_spline.EndDirection.Value), shaft_length).GetPosition());
		O4clLuswFG = false;
		k0 = directional_spline.k0;
		k1 = directional_spline.k1;
		QdKbJMrqZE = directional_spline.QdKbJMrqZE;
		QCFbdcVR1W = directional_spline.QCFbdcVR1W;
		_equivalence_signed_radius = Math.Sqrt(shaft_length * shaft_length + directional_spline._equivalence_signed_radius * directional_spline._equivalence_signed_radius);
		pRplVkAJTP = directional_spline.StartDirection;
		pQ4lmrxjH3 = directional_spline.EndDirection;
		double num = 1.0;
		while (num > 0.0)
		{
			double x = Kg5lYmwyeI(num);
			double y = ds0lt7hX6W(num);
			double num2 = sMHlxg955C(num);
			double num3 = LWElif5LIc(num);
			double num4 = Ps1l9sB4kc(num);
			double num5 = nE3l4OBfxb(num);
			double theata = Math.Atan2(num3, num2);
			Posture item = DirectionalToSteering(new Posture(x, y, theata), shaft_length);
			double num6 = shaft_length * (num5 * num2 - num3 * num4) / Math.Pow(num2 * num2 + num3 * num3, 1.5);
			double item2 = Math.Atan(num6);
			yhJbXUlR3W.Add(item2);
			Jpilzfsv2N.Add(item);
			double num7 = num2 - num3 * num6;
			double num8 = num3 + num2 * num6;
			double num9 = Math.Sqrt(num7 * num7 + num8 * num8);
			num -= 0.01 / num9;
		}
		if (!num.Equals(0.0))
		{
			Posture item3 = DirectionalToSteering(directional_spline.Start, StartDirection.Value, shaft_length);
			Gx5lZwicJ4 = (double)yhJbXUlR3W.Count * 0.01 + item3.GetPosition().DistanceFrom(Jpilzfsv2N.Last().GetPosition());
			Jpilzfsv2N.Add(item3);
			yhJbXUlR3W.Add(0.0);
		}
		else
		{
			Gx5lZwicJ4 = (double)yhJbXUlR3W.Count * 0.01;
		}
		if (rfQb3ndGgZ.Count < 2)
		{
			_is_valid = false;
			return;
		}
		KQQbELYLgT = DirectionalToSteering(new Posture(directional_spline.Start.X, directional_spline.Start.Y, StartDirection.Value), shaft_length).GetPosition();
		rlUbll9hZv = Jpilzfsv2N.Count - 1;
		DjQbbuEk5E = Jpilzfsv2N.Count - 2;
		_is_valid = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Radian GetDirctionOfPoint(Point pointOnSegment)
	{
		return (Radian)0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double GetLengthBetween(Point pointOnSegment1, Point pointOnSegment2)
	{
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override Point SeekPoint(Point pointOnSegment, double length)
	{
		return new Point(0.0, 0.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryGetProjectivePoint(Point point, out Point projectivePoint)
	{
		projectivePoint = point;
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(ISegment other)
	{
		if (other is SplineSegment)
		{
			return base.Equals(other);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override ISegment GetEquivalenceSegment(double distanceToDirectionalWheel)
	{
		return new SplineSegment(this, distanceToDirectionalWheel);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double DistanceFrom(Point point)
	{
		if (_is_directional_path)
		{
			if (!Point.Equals(KQQbELYLgT, point))
			{
				SHIlPkEuFN(point, out rlUbll9hZv, out DjQbbuEk5E);
			}
			if (rlUbll9hZv < 0 || DjQbbuEk5E < 0 || rlUbll9hZv >= rfQb3ndGgZ.Count || DjQbbuEk5E >= rfQb3ndGgZ.Count)
			{
				return 1000.0;
			}
			Vector vector = new Vector(Math.Cos(rfQb3ndGgZ[rlUbll9hZv].Theata), Math.Sin(rfQb3ndGgZ[rlUbll9hZv].Theata));
			Vector vector2 = rfQb3ndGgZ[rlUbll9hZv].GetPosition() - point;
			return vector.X * vector2.Y - vector.Y * vector2.X;
		}
		if (!Point.Equals(KQQbELYLgT, point))
		{
			SHIlPkEuFN(point, out rlUbll9hZv, out DjQbbuEk5E);
		}
		if (rlUbll9hZv < 0 || DjQbbuEk5E < 0 || rlUbll9hZv >= Jpilzfsv2N.Count || DjQbbuEk5E >= Jpilzfsv2N.Count)
		{
			return 1000.0;
		}
		Radian radian = (Radian)(Jpilzfsv2N[rlUbll9hZv].Theata + yhJbXUlR3W[rlUbll9hZv]);
		Vector vector3 = new Vector(Math.Cos(radian.Value), Math.Sin(radian.Value));
		Vector vector4 = Jpilzfsv2N[rlUbll9hZv].GetPosition() - point;
		return vector3.X * vector4.Y - vector3.Y * vector4.X;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double DistanceToEnd(Point point)
	{
		if (_is_directional_path)
		{
			if (!Point.Equals(KQQbELYLgT, point))
			{
				SHIlPkEuFN(point, out rlUbll9hZv, out DjQbbuEk5E);
			}
			if (rlUbll9hZv < 0 || DjQbbuEk5E < 0 || rlUbll9hZv >= rfQb3ndGgZ.Count || DjQbbuEk5E >= rfQb3ndGgZ.Count)
			{
				return 1000.0;
			}
			Vector vector = new Vector(Math.Cos(rfQb3ndGgZ[rlUbll9hZv].Theata), Math.Sin(rfQb3ndGgZ[rlUbll9hZv].Theata));
			double num = (rfQb3ndGgZ[rlUbll9hZv].GetPosition() - point) * vector;
			if (rlUbll9hZv == Jpilzfsv2N.Count - 1)
			{
				return Length + num;
			}
			return (double)rlUbll9hZv * 0.01 + num;
		}
		if (!Point.Equals(KQQbELYLgT, point))
		{
			SHIlPkEuFN(point, out rlUbll9hZv, out DjQbbuEk5E);
		}
		if (rlUbll9hZv < 0 || DjQbbuEk5E < 0 || rlUbll9hZv >= Jpilzfsv2N.Count || DjQbbuEk5E >= Jpilzfsv2N.Count)
		{
			return 1000.0;
		}
		Radian radian = (Radian)(Jpilzfsv2N[rlUbll9hZv].Theata + yhJbXUlR3W[rlUbll9hZv]);
		Vector vector2 = new Vector(Math.Cos(radian.Value), Math.Sin(radian.Value));
		double num2 = (Jpilzfsv2N[rlUbll9hZv].GetPosition() - point) * vector2;
		if (rlUbll9hZv == Jpilzfsv2N.Count - 1)
		{
			return Length + num2;
		}
		return (double)rlUbll9hZv * 0.01 + num2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double ReferenceSteeringAngle(Point virtual_steering_point, double distance = 0.0)
	{
		if (_is_directional_path)
		{
			return 0.0;
		}
		double num = DistanceToEnd(virtual_steering_point) - distance;
		int index = ((!(num < 0.0)) ? ((!(num >= Length)) ? ((int)(num / 0.01)) : (yhJbXUlR3W.Count - 1)) : 0);
		return yhJbXUlR3W[index];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double ReferenceOrientation(Point pt, double distance = 0.0)
	{
		List<Posture> list = ((!_is_directional_path) ? Jpilzfsv2N : rfQb3ndGgZ);
		double num = DistanceToEnd(pt) - distance;
		int index = ((!(num < 0.0)) ? ((!(num > Length)) ? ((int)(num / 0.01)) : (list.Count - 1)) : 0);
		return list[index].Theata;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double ReferenceSteeringVelocity(Posture vitual_steering_pos, double current_virtual_steering_angle, double current_virtual_velocity, bool forward)
	{
		if (_is_directional_path)
		{
			return 0.0;
		}
		Point position = vitual_steering_pos.GetPosition();
		if (!Point.Equals(KQQbELYLgT, position))
		{
			SHIlPkEuFN(position, out rlUbll9hZv, out DjQbbuEk5E);
		}
		if (rlUbll9hZv < 0 || DjQbbuEk5E < 0 || rlUbll9hZv >= yhJbXUlR3W.Count || DjQbbuEk5E >= Jpilzfsv2N.Count)
		{
			return 0.0;
		}
		Radian radian = (Radian)(Jpilzfsv2N[rlUbll9hZv].Theata + yhJbXUlR3W[rlUbll9hZv]);
		Vector vector = new Vector(Math.Cos(radian.Value), Math.Sin(radian.Value));
		Vector vector2 = new Vector(Math.Cos(vitual_steering_pos.Theata), Math.Sin(vitual_steering_pos.Theata));
		double num = 0.01;
		if (rlUbll9hZv == yhJbXUlR3W.Count - 1 || DjQbbuEk5E == yhJbXUlR3W.Count - 1)
		{
			num = Jpilzfsv2N[DjQbbuEk5E].GetPosition().DistanceFrom(Jpilzfsv2N[rlUbll9hZv].GetPosition());
		}
		double num2 = num / current_virtual_velocity;
		int num3 = rlUbll9hZv - DjQbbuEk5E;
		return ((Radian)(yhJbXUlR3W[rlUbll9hZv] - yhJbXUlR3W[DjQbbuEk5E])).Value / num2 * (double)num3 * (vector * vector2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Posture DirectionalToSteering(Posture directional_pos, double shaft_length)
	{
		double x = directional_pos.X + shaft_length * Math.Cos(directional_pos.Theata);
		double y = directional_pos.Y + shaft_length * Math.Sin(directional_pos.Theata);
		return new Posture(x, y, directional_pos.Theata);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Posture DirectionalToSteering(Point directional_pt, double theta, double shaft_length)
	{
		double x = directional_pt.X + shaft_length * Math.Cos(theta);
		double y = directional_pt.Y + shaft_length * Math.Sin(theta);
		return new Posture(x, y, theta);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Posture SteeringToDirectional(Point steering_pt, double theta, double shaft_length)
	{
		double x = steering_pt.X - shaft_length * Math.Cos(theta);
		double y = steering_pt.Y - shaft_length * Math.Sin(theta);
		return new Posture(x, y, theta);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Posture SteeringToDirectional(Posture steering_pos, double shaft_length)
	{
		double x = steering_pos.X - shaft_length * Math.Cos(steering_pos.Theata);
		double y = steering_pos.Y - shaft_length * Math.Sin(steering_pos.Theata);
		return new Posture(x, y, steering_pos.Theata);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void SHIlPkEuFN(Point P_0, out int P_1, out int P_2)
	{
		List<Posture> list = ((!_is_directional_path) ? Jpilzfsv2N : rfQb3ndGgZ);
		if (list.Count <= 1)
		{
			P_1 = -1;
			P_2 = -1;
			return;
		}
		double num = list[0].GetPosition().DistanceFrom(P_0);
		double num2 = list.Last().GetPosition().DistanceFrom(P_0);
		cq5l1PJsES(ref list, P_0, 0, list.Count - 1, num, num2, out P_1, out P_2);
		KQQbELYLgT = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void cq5l1PJsES(ref List<Posture> P_0, Point P_1, int P_2, int P_3, double P_4, double P_5, out int P_6, out int P_7)
	{
		if (P_3 - P_2 == 1)
		{
			if (P_4 < P_5)
			{
				P_6 = P_2;
				P_7 = P_3;
			}
			else
			{
				P_6 = P_3;
				P_7 = P_2;
			}
			return;
		}
		double num2;
		if (P_3 - P_2 == 2)
		{
			int num = P_2 + 1;
			num2 = P_0[num].GetPosition().DistanceFrom(P_1);
			if (P_5 < P_4 && P_5 < num2)
			{
				P_6 = P_3;
				P_7 = num;
			}
			else if (P_4 < num2 && P_4 < P_5)
			{
				P_6 = P_2;
				P_7 = num;
			}
			else if (num2 < P_4 && P_4 < P_5)
			{
				P_6 = num;
				P_7 = P_2;
			}
			else
			{
				P_6 = num;
				P_7 = P_3;
			}
			return;
		}
		int num3 = (int)((double)(P_3 - P_2) / 3.0 + 0.5);
		int num4 = P_2 + num3;
		int num5 = P_3 - num3;
		num2 = P_0[num4].GetPosition().DistanceFrom(P_1);
		double num6 = P_0[num5].GetPosition().DistanceFrom(P_1);
		List<double> obj = new List<double> { P_4, num2, num6, P_5 };
		switch (obj.IndexOf(obj.Min()))
		{
		case 0:
			cq5l1PJsES(ref P_0, P_1, P_2, num4, P_4, num2, out P_6, out P_7);
			break;
		case 1:
			cq5l1PJsES(ref P_0, P_1, P_2, num5, P_4, num6, out P_6, out P_7);
			break;
		case 2:
			cq5l1PJsES(ref P_0, P_1, num4, P_3, num2, P_5, out P_6, out P_7);
			break;
		default:
			cq5l1PJsES(ref P_0, P_1, num5, P_3, num6, P_5, out P_6, out P_7);
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double Kg5lYmwyeI(double P_0)
	{
		return P_0 * P_0 * P_0 * QdKbJMrqZE[0] + P_0 * P_0 * QdKbJMrqZE[1] + P_0 * QdKbJMrqZE[2] + QdKbJMrqZE[3];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double ds0lt7hX6W(double P_0)
	{
		return P_0 * P_0 * P_0 * QCFbdcVR1W[0] + P_0 * P_0 * QCFbdcVR1W[1] + P_0 * QCFbdcVR1W[2] + QCFbdcVR1W[3];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double sMHlxg955C(double P_0)
	{
		return 3.0 * P_0 * P_0 * QdKbJMrqZE[0] + 2.0 * P_0 * QdKbJMrqZE[1] + QdKbJMrqZE[2];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double LWElif5LIc(double P_0)
	{
		return 3.0 * P_0 * P_0 * QCFbdcVR1W[0] + 2.0 * P_0 * QCFbdcVR1W[1] + QCFbdcVR1W[2];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double Ps1l9sB4kc(double P_0)
	{
		return 6.0 * P_0 * QdKbJMrqZE[0] + 2.0 * QdKbJMrqZE[1];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double nE3l4OBfxb(double P_0)
	{
		return 6.0 * P_0 * QCFbdcVR1W[0] + 2.0 * QCFbdcVR1W[1];
	}
}
