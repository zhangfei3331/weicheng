using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

internal class B_SplineSegments : SegmentBase
{
	[CompilerGenerated]
	private readonly Radian NS83kJPWaQ;

	[CompilerGenerated]
	private readonly double Gnn3fsUduB;

	[CompilerGenerated]
	private readonly Radian MKp3OSdX18;

	public bool _is_valid;

	[CompilerGenerated]
	private readonly bool TY330nsCuJ;

	public double _equivalence_signed_radius;

	private List<Posture> soq3gRSf4c;

	private List<double> xxa3Tx7vOw;

	private List<Posture> H1m3U8PHiR;

	private List<double> CKl3Dskbo8;

	private List<double> eKw3svK810;

	public int bsplinecountnum;

	public double bsplinecountnum2;

	private Point j6T3PrNJF9;

	private int lBM31JtOlb;

	private int lns3YSaoWB;

	private double[,] beA3tvLZwx;

	private int bjn3xivd2q;

	public override Radian EndDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return NS83kJPWaQ;
		}
	}

	public override double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Gnn3fsUduB;
		}
	}

	public override Radian StartDirection
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return MKp3OSdX18;
		}
	}

	public bool _is_directional_path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TY330nsCuJ;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public B_SplineSegments(Posture start_pos, Posture end_pos, double radius, double[,] control_points, int degree)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		soq3gRSf4c = new List<Posture>();
		xxa3Tx7vOw = new List<double>();
		H1m3U8PHiR = new List<Posture>();
		CKl3Dskbo8 = new List<double>();
		eKw3svK810 = new List<double>();
		lBM31JtOlb = -1;
		lns3YSaoWB = -1;
		base._002Ector(start_pos.GetPosition(), end_pos.GetPosition());
		TY330nsCuJ = true;
		_equivalence_signed_radius = radius;
		NS83kJPWaQ = (Radian)end_pos.Theata;
		MKp3OSdX18 = (Radian)start_pos.Theata;
		beA3tvLZwx = control_points;
		bjn3xivd2q = degree;
		int num = control_points.GetLength(1) - 1;
		_ = new double[2, num + 1];
		double[] array = new double[num + degree + 2];
		array = Clamped_Uniform(num, degree);
		_ = new double[num + 1];
		_ = new double[2, 1];
		double[,] array2 = new double[2, 1];
		_ = new double[2, 1];
		double num2 = 0.9;
		while (num2 > 0.0)
		{
			double[,] array3 = B_Spline(control_points, degree, num2, array);
			array2 = B_Spline_First_Derivative(control_points, degree, num2, array);
			B_Spline_Second_Derivative(control_points, degree, num2, array);
			double x = array3[0, 0];
			double y = array3[1, 0];
			double num3 = array2[0, 0];
			double num4 = array2[1, 0];
			double theata = Math.Atan2(num4, num3);
			Posture item = new Posture(x, y, theata);
			H1m3U8PHiR.Add(item);
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			num2 -= 0.01 / num5;
		}
		if (!num2.Equals(0.0))
		{
			Posture item2 = new Posture(base.Start.X, base.Start.Y, StartDirection.Value);
			Gnn3fsUduB = (double)(H1m3U8PHiR.Count - 1) * 0.01 + H1m3U8PHiR.Last().GetPosition().DistanceFrom(item2.GetPosition());
			H1m3U8PHiR.Add(item2);
		}
		Gnn3fsUduB = (double)H1m3U8PHiR.Count * 0.01;
		Posture item3 = new Posture(base.Start.X, base.Start.Y, StartDirection.Value);
		H1m3U8PHiR.Add(item3);
		if (H1m3U8PHiR.Count < 2)
		{
			_is_valid = false;
			return;
		}
		j6T3PrNJF9 = base.Start;
		lBM31JtOlb = H1m3U8PHiR.Count - 1;
		lns3YSaoWB = H1m3U8PHiR.Count - 2;
		_is_valid = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private B_SplineSegments(B_SplineSegments directional_spline, double shaft_length)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		soq3gRSf4c = new List<Posture>();
		xxa3Tx7vOw = new List<double>();
		H1m3U8PHiR = new List<Posture>();
		CKl3Dskbo8 = new List<double>();
		eKw3svK810 = new List<double>();
		lBM31JtOlb = -1;
		lns3YSaoWB = -1;
		base._002Ector(DirectionalToSteering(new Posture(directional_spline.Start.X, directional_spline.Start.Y, directional_spline.StartDirection.Value), shaft_length).GetPosition(), DirectionalToSteering(new Posture(directional_spline.End.X, directional_spline.End.Y, directional_spline.EndDirection.Value), shaft_length).GetPosition());
		TY330nsCuJ = false;
		beA3tvLZwx = directional_spline.beA3tvLZwx;
		bjn3xivd2q = directional_spline.bjn3xivd2q;
		int num = beA3tvLZwx.GetLength(1) - 1;
		_ = new double[2, 1];
		double[,] array = new double[2, 1];
		double[,] array2 = new double[2, 1];
		double[] array3 = new double[num + bjn3xivd2q + 2];
		array3 = Clamped_Uniform(num, bjn3xivd2q);
		_equivalence_signed_radius = Math.Sqrt(shaft_length * shaft_length + directional_spline._equivalence_signed_radius * directional_spline._equivalence_signed_radius);
		MKp3OSdX18 = directional_spline.StartDirection;
		NS83kJPWaQ = directional_spline.EndDirection;
		double num2 = 0.9;
		while (num2 > 0.0)
		{
			double[,] array4 = B_Spline(beA3tvLZwx, bjn3xivd2q, num2, array3);
			array = B_Spline_First_Derivative(beA3tvLZwx, bjn3xivd2q, num2, array3);
			array2 = B_Spline_Second_Derivative(beA3tvLZwx, bjn3xivd2q, num2, array3);
			double x = array4[0, 0];
			double y = array4[1, 0];
			double num3 = array[0, 0];
			double num4 = array[1, 0];
			double num5 = array2[0, 0];
			double num6 = array2[1, 0];
			double theata = Math.Atan2(num4, num3);
			Posture item = DirectionalToSteering(new Posture(x, y, theata), shaft_length);
			double num7 = (num6 * num3 - num4 * num5) / Math.Pow(num3 * num3 + num4 * num4, 1.5);
			double num8 = shaft_length * num7;
			double num9 = Math.Atan(num8);
			double item2 = num7 * Math.Cos(num9);
			CKl3Dskbo8.Add(num7);
			eKw3svK810.Add(item2);
			xxa3Tx7vOw.Add(num9);
			soq3gRSf4c.Add(item);
			double num10 = num3 - num4 * num8;
			double num11 = num4 + num3 * num8;
			double num12 = Math.Sqrt(num10 * num10 + num11 * num11);
			num2 -= 0.01 / num12;
		}
		if (!num2.Equals(0.0))
		{
			Posture item3 = DirectionalToSteering(directional_spline.Start, StartDirection.Value, shaft_length);
			Gnn3fsUduB = (double)(xxa3Tx7vOw.Count - 1) * 0.01 + item3.GetPosition().DistanceFrom(soq3gRSf4c.Last().GetPosition());
			soq3gRSf4c.Add(item3);
			xxa3Tx7vOw.Add(0.0);
			CKl3Dskbo8.Add(0.0);
			eKw3svK810.Add(0.0);
		}
		else
		{
			Gnn3fsUduB = (double)xxa3Tx7vOw.Count * 0.01;
			Posture item4 = DirectionalToSteering(directional_spline.Start, StartDirection.Value, shaft_length);
			soq3gRSf4c.Add(item4);
			xxa3Tx7vOw.Add(0.0);
			CKl3Dskbo8.Add(0.0);
			eKw3svK810.Add(0.0);
		}
		bsplinecountnum = CKl3Dskbo8.Count;
		if (H1m3U8PHiR.Count < 2)
		{
			_is_valid = false;
			return;
		}
		j6T3PrNJF9 = DirectionalToSteering(new Posture(directional_spline.Start.X, directional_spline.Start.Y, StartDirection.Value), shaft_length).GetPosition();
		lBM31JtOlb = soq3gRSf4c.Count - 1;
		lns3YSaoWB = soq3gRSf4c.Count - 2;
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
		if (other is B_SplineSegments)
		{
			return base.Equals(other);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override ISegment GetEquivalenceSegment(double distanceToDirectionalWheel)
	{
		return new B_SplineSegments(this, distanceToDirectionalWheel);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double GetB_SplineCurvature(int index)
	{
		if (_is_directional_path)
		{
			if (index > H1m3U8PHiR.Count || index < 0)
			{
				return 1000.0;
			}
			return CKl3Dskbo8[index];
		}
		if (index > soq3gRSf4c.Count || index < 0)
		{
			return 1000.0;
		}
		return eKw3svK810[index];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double B_SplineCurvature(Point point)
	{
		if (_is_directional_path)
		{
			if (!Point.Equals(j6T3PrNJF9, point))
			{
				Jqp3HTnMoJ(point, out lBM31JtOlb, out lns3YSaoWB);
			}
			if (lBM31JtOlb < 0 || lns3YSaoWB < 0 || lBM31JtOlb >= H1m3U8PHiR.Count || lns3YSaoWB >= H1m3U8PHiR.Count)
			{
				return 1000.0;
			}
			return CKl3Dskbo8[lBM31JtOlb];
		}
		if (!Point.Equals(j6T3PrNJF9, point))
		{
			Jqp3HTnMoJ(point, out lBM31JtOlb, out lns3YSaoWB);
		}
		if (lBM31JtOlb < 0 || lns3YSaoWB < 0 || lBM31JtOlb >= soq3gRSf4c.Count || lns3YSaoWB >= soq3gRSf4c.Count)
		{
			return 1000.0;
		}
		return eKw3svK810[lBM31JtOlb];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double DistanceFrom(Point point)
	{
		if (_is_directional_path)
		{
			if (!Point.Equals(j6T3PrNJF9, point))
			{
				Jqp3HTnMoJ(point, out lBM31JtOlb, out lns3YSaoWB);
			}
			if (lBM31JtOlb < 0 || lns3YSaoWB < 0 || lBM31JtOlb >= H1m3U8PHiR.Count || lns3YSaoWB >= H1m3U8PHiR.Count)
			{
				return 1000.0;
			}
			Vector vector = new Vector(Math.Cos(H1m3U8PHiR[lBM31JtOlb].Theata), Math.Sin(H1m3U8PHiR[lBM31JtOlb].Theata));
			Vector vector2 = H1m3U8PHiR[lBM31JtOlb].GetPosition() - point;
			return vector.X * vector2.Y - vector.Y * vector2.X;
		}
		if (!Point.Equals(j6T3PrNJF9, point))
		{
			Jqp3HTnMoJ(point, out lBM31JtOlb, out lns3YSaoWB);
		}
		if (lBM31JtOlb < 0 || lns3YSaoWB < 0 || lBM31JtOlb >= soq3gRSf4c.Count || lns3YSaoWB >= soq3gRSf4c.Count)
		{
			return 1000.0;
		}
		Radian radian = (Radian)(soq3gRSf4c[lBM31JtOlb].Theata + xxa3Tx7vOw[lBM31JtOlb]);
		Vector vector3 = new Vector(Math.Cos(radian.Value), Math.Sin(radian.Value));
		Vector vector4 = soq3gRSf4c[lBM31JtOlb].GetPosition() - point;
		return vector3.X * vector4.Y - vector3.Y * vector4.X;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double DistanceToEnd(Point point)
	{
		if (_is_directional_path)
		{
			if (!Point.Equals(j6T3PrNJF9, point))
			{
				Jqp3HTnMoJ(point, out lBM31JtOlb, out lns3YSaoWB);
			}
			if (lBM31JtOlb < 0 || lns3YSaoWB < 0 || lBM31JtOlb >= H1m3U8PHiR.Count || lns3YSaoWB >= H1m3U8PHiR.Count)
			{
				return 1000.0;
			}
			Vector vector = new Vector(Math.Cos(H1m3U8PHiR[lBM31JtOlb].Theata), Math.Sin(H1m3U8PHiR[lBM31JtOlb].Theata));
			double num = (H1m3U8PHiR[lBM31JtOlb].GetPosition() - point) * vector;
			if (lBM31JtOlb == soq3gRSf4c.Count - 1)
			{
				return Length + num;
			}
			return (double)lBM31JtOlb * 0.01 + num;
		}
		if (!Point.Equals(j6T3PrNJF9, point))
		{
			Jqp3HTnMoJ(point, out lBM31JtOlb, out lns3YSaoWB);
		}
		if (lBM31JtOlb < 0 || lns3YSaoWB < 0 || lBM31JtOlb >= soq3gRSf4c.Count || lns3YSaoWB >= soq3gRSf4c.Count)
		{
			return 1000.0;
		}
		Radian radian = (Radian)(soq3gRSf4c[lBM31JtOlb].Theata + xxa3Tx7vOw[lBM31JtOlb]);
		Vector vector2 = new Vector(Math.Cos(radian.Value), Math.Sin(radian.Value));
		double num2 = (soq3gRSf4c[lBM31JtOlb].GetPosition() - point) * vector2;
		if (lBM31JtOlb == soq3gRSf4c.Count - 1)
		{
			return Length + num2;
		}
		return (double)lBM31JtOlb * 0.01 + num2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double ReferenceSteeringAngle(Point virtual_steering_point, double distance = 0.0)
	{
		if (_is_directional_path)
		{
			return 0.0;
		}
		double num = DistanceToEnd(virtual_steering_point) - distance;
		int index = ((!(num < 0.0)) ? ((!(num > Length)) ? ((int)(num / 0.01)) : (xxa3Tx7vOw.Count - 1)) : 0);
		return xxa3Tx7vOw[index];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double ReferenceOrientation(Point pt, double distance = 0.0)
	{
		List<Posture> list = ((!_is_directional_path) ? soq3gRSf4c : H1m3U8PHiR);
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
		if (!Point.Equals(j6T3PrNJF9, position))
		{
			Jqp3HTnMoJ(position, out lBM31JtOlb, out lns3YSaoWB);
		}
		if (lBM31JtOlb < 0 || lns3YSaoWB < 0 || lBM31JtOlb >= xxa3Tx7vOw.Count || lns3YSaoWB >= soq3gRSf4c.Count)
		{
			return 0.0;
		}
		Radian radian = (Radian)(soq3gRSf4c[lBM31JtOlb].Theata + xxa3Tx7vOw[lBM31JtOlb]);
		Vector vector = new Vector(Math.Cos(radian.Value), Math.Sin(radian.Value));
		Vector vector2 = new Vector(Math.Cos(vitual_steering_pos.Theata), Math.Sin(vitual_steering_pos.Theata));
		double num = 0.01;
		if (lBM31JtOlb == xxa3Tx7vOw.Count - 1 || lns3YSaoWB == xxa3Tx7vOw.Count - 1)
		{
			num = soq3gRSf4c[lns3YSaoWB].GetPosition().DistanceFrom(soq3gRSf4c[lBM31JtOlb].GetPosition());
		}
		double num2 = num / current_virtual_velocity;
		int num3 = lBM31JtOlb - lns3YSaoWB;
		return ((Radian)(xxa3Tx7vOw[lBM31JtOlb] - xxa3Tx7vOw[lns3YSaoWB])).Value / num2 * (double)num3 * (vector * vector2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[] B_SplineCoefficient(int max_control_point_idx, int degree, double[] node_vector, double u)
	{
		double[] array = new double[max_control_point_idx + 1];
		int num = max_control_point_idx + degree + 1;
		for (int i = 0; i <= max_control_point_idx; i++)
		{
			array[i] = 0.0;
		}
		int num2 = num + 1;
		double num3 = node_vector[num2 - 1];
		double num4 = node_vector[0];
		if (u == num4)
		{
			array[0] = 1.0;
			return array;
		}
		if (u == num3)
		{
			array[max_control_point_idx] = 1.0;
			return array;
		}
		int num5 = -1;
		for (int j = 0; j < num2 - 1; j++)
		{
			if (u >= node_vector[j] && u < node_vector[j + 1])
			{
				num5 = j;
				break;
			}
		}
		array[num5] = 1.0;
		for (int k = 1; k <= degree; k++)
		{
			if (num5 - k >= 0)
			{
				array[num5 - k] = (node_vector[num5 + 1] - u) / (node_vector[num5 + 1] - node_vector[num5 - k + 1]) * array[num5 - k + 1];
			}
			for (int l = num5 - k + 1; l <= num5 - 1; l++)
			{
				array[l] = (u - node_vector[l]) / (node_vector[l + k] - node_vector[l]) * array[l] + (node_vector[l + k + 1] - u) / (node_vector[l + k + 1] - node_vector[l + 1]) * array[l + 1];
			}
			array[num5] = (u - node_vector[num5]) / (node_vector[num5 + k] - node_vector[num5]) * array[num5];
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[] Quasi_Uniform(int max_control_point_idx, int degree)
	{
		double[] array = new double[max_control_point_idx + degree + 2];
		int num = max_control_point_idx - degree + 1;
		if (num == 1)
		{
			for (int i = max_control_point_idx + 2; i <= max_control_point_idx + degree + 2; i++)
			{
				array[i] = 1.0;
			}
		}
		else
		{
			for (int j = 1; j != num; j++)
			{
				array[degree + 1 + j] = array[degree + j] + 1.0 / (double)num;
			}
			for (int k = max_control_point_idx + 2; k <= max_control_point_idx + degree + 2; k++)
			{
				array[k] = 1.0;
			}
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[] Uniform(int max_control_point_idx, int degree)
	{
		double[] array = new double[max_control_point_idx + degree + 2];
		double num = 1.0 / (double)(max_control_point_idx + degree + 1);
		for (int i = 0; i <= max_control_point_idx + degree + 1; i++)
		{
			array[i] = (double)i * num;
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[] Clamped_Uniform(int max_control_point_idx, int degree)
	{
		int num = max_control_point_idx + degree + 2;
		double[] array = new double[num];
		double num2 = 1.0 / (double)(num - 2 * degree - 1);
		for (int i = 0; i < num; i++)
		{
			if (i < degree)
			{
				array[i] = 0.0;
			}
			else if (i >= degree && i < num - degree)
			{
				array[i] = (double)(i - degree) * num2;
			}
			else
			{
				array[i] = 1.0;
			}
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[] Clamped_Uniform_First_Deri(int max_control_point_idx, int degree)
	{
		int num = max_control_point_idx + degree;
		double[] array = new double[num];
		double num2 = 1.0 / (double)(num - 2 * degree - 1 + 2);
		for (int i = 0; i < num; i++)
		{
			if (i < degree - 1)
			{
				array[i] = 0.0;
			}
			else if (i >= degree - 1 && i < num - degree + 1)
			{
				array[i] = (double)(i - degree + 1) * num2;
			}
			else
			{
				array[i] = 1.0;
			}
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[] Clamped_Uniform_Second_Deri(int max_control_point_idx, int degree)
	{
		int num = max_control_point_idx + degree - 2;
		double[] array = new double[num];
		double num2 = 1.0 / (double)(num - 2 * degree - 1 + 4);
		for (int i = 0; i < num; i++)
		{
			if (i < degree - 2)
			{
				array[i] = 0.0;
			}
			else if (i >= degree - 2 && i < num - degree + 2)
			{
				array[i] = (double)(i - degree + 2) * num2;
			}
			else
			{
				array[i] = 1.0;
			}
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[,] B_Spline(double[,] control_points, int degree, double u, double[] node_vector)
	{
		int num = control_points.GetLength(1) - 1;
		double[,] array = new double[2, num + 1];
		array = control_points;
		double[] array2 = new double[num + 1];
		double[,] array3 = new double[2, 1];
		array2 = B_SplineCoefficient(num, degree, node_vector, u);
		for (int i = 0; i < 2; i++)
		{
			array3[i, 0] = 0.0;
		}
		for (int j = 0; j < 2; j++)
		{
			for (int k = 0; k <= num; k++)
			{
				array3[j, 0] += array2[k] * array[j, k];
			}
		}
		return array3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[,] B_Spline_First_Derivative(double[,] control_points, int degree, double u, double[] node_vector)
	{
		int num = control_points.GetLength(1) - 1;
		double[,] array = new double[2, num];
		double[,] array2 = new double[2, 1];
		for (int i = 0; i < num; i++)
		{
			array[0, i] = (double)degree / (node_vector[i + degree + 1] - node_vector[i + 1]) * (control_points[0, i + 1] - control_points[0, i]);
			array[1, i] = (double)degree / (node_vector[i + degree + 1] - node_vector[i + 1]) * (control_points[1, i + 1] - control_points[1, i]);
		}
		_ = new double[num];
		double[] array3 = new double[num + 1];
		double[] node_vector2 = Clamped_Uniform_First_Deri(num, degree);
		array3 = B_SplineCoefficient(num - 1, degree - 1, node_vector2, u);
		for (int j = 0; j < 2; j++)
		{
			array2[j, 0] = 0.0;
		}
		for (int k = 0; k < 2; k++)
		{
			for (int l = 0; l < num; l++)
			{
				array2[k, 0] += array3[l] * array[k, l];
			}
		}
		return array2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double[,] B_Spline_Second_Derivative(double[,] control_points, int degree, double u, double[] node_vector)
	{
		int num = control_points.GetLength(1) - 1;
		double[,] array = new double[2, num];
		double[,] array2 = new double[2, num - 1];
		double[,] array3 = new double[2, 1];
		for (int i = 0; i < num; i++)
		{
			array[0, i] = (double)degree / (node_vector[i + degree + 1] - node_vector[i + 1]) * (control_points[0, i + 1] - control_points[0, i]);
			array[1, i] = (double)degree / (node_vector[i + degree + 1] - node_vector[i + 1]) * (control_points[1, i + 1] - control_points[1, i]);
		}
		double[] array4 = Clamped_Uniform_First_Deri(num, degree);
		for (int j = 0; j < num - 1; j++)
		{
			array2[0, j] = (double)(degree - 1) / (array4[j + degree - 1 + 1] - array4[j + 1]) * (array[0, j + 1] - array[0, j]);
			array2[1, j] = (double)(degree - 1) / (array4[j + degree - 1 + 1] - array4[j + 1]) * (array[1, j + 1] - array[1, j]);
		}
		_ = new double[num - 1];
		double[] array5 = new double[num + 1];
		double[] node_vector2 = Clamped_Uniform_Second_Deri(num, degree);
		array5 = B_SplineCoefficient(num - 2, degree - 2, node_vector2, u);
		for (int k = 0; k < 2; k++)
		{
			array3[k, 0] = 0.0;
		}
		for (int l = 0; l < 2; l++)
		{
			for (int m = 0; m < num - 1; m++)
			{
				array3[l, 0] += array5[m] * array2[l, m];
			}
		}
		return array3;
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
	private void Jqp3HTnMoJ(Point P_0, out int P_1, out int P_2)
	{
		List<Posture> list = ((!_is_directional_path) ? soq3gRSf4c : H1m3U8PHiR);
		if (list.Count <= 1)
		{
			P_1 = -1;
			P_2 = -1;
			return;
		}
		double num = list[0].GetPosition().DistanceFrom(P_0);
		double num2 = list.Last().GetPosition().DistanceFrom(P_0);
		f4W3SXTluU(ref list, P_0, 0, list.Count - 1, num, num2, out P_1, out P_2);
		j6T3PrNJF9 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void f4W3SXTluU(ref List<Posture> P_0, Point P_1, int P_2, int P_3, double P_4, double P_5, out int P_6, out int P_7)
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
			f4W3SXTluU(ref P_0, P_1, P_2, num4, P_4, num2, out P_6, out P_7);
			break;
		case 1:
			f4W3SXTluU(ref P_0, P_1, P_2, num5, P_4, num6, out P_6, out P_7);
			break;
		case 2:
			f4W3SXTluU(ref P_0, P_1, num4, P_3, num2, P_5, out P_6, out P_7);
			break;
		default:
			f4W3SXTluU(ref P_0, P_1, num5, P_3, num6, P_5, out P_6, out P_7);
			break;
		}
	}
}
