using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV;
using AGV.Geometry;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.HelperFunctions;

internal class MutiArcPathHelper
{
	private Posture LdPOTWE5cV;

	private Posture WYTO7UOcZh;

	private double haSOk7yn7k;

	private double AMfOQ59ltS;

	private double iZLOCYJR6e;

	private int HH9O0JV6Ed;

	private ArcSegment mOIOExftH3;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MutiArcPathHelper(MapPosture P_0, MapPosture P_1, double P_2, double P_3, double P_4)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		LdPOTWE5cV = new Posture(P_0.X, P_0.Y, P_0.Theta);
		WYTO7UOcZh = new Posture(P_1.X, P_1.Y, P_1.Theta);
		iZLOCYJR6e = P_4;
		mOIOExftH3 = new ArcSegment(LdPOTWE5cV, WYTO7UOcZh);
		HH9O0JV6Ed = Math.Sign(mOIOExftH3.SignedRadius);
		haSOk7yn7k = P_2 * (double)HH9O0JV6Ed;
		AMfOQ59ltS = P_3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool YkrOLKJiF9()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<ISegment> xnMOhiT0SX()
	{
		List<ArcSegment> list = new List<ArcSegment>();
		List<Tuple<double, double>> list2 = new List<Tuple<double, double>>();
		Posture posture = LdPOTWE5cV;
		Radian radian = (Radian)0.0;
		while (!(Math.Abs(radian.Value) > Math.PI / 2.0))
		{
			double num = Math.Abs(haSOk7yn7k) * AMfOQ59ltS * Math.Abs(Math.Cos(radian.Value + haSOk7yn7k));
			double num2 = iZLOCYJR6e / Math.Tan(radian.Value + haSOk7yn7k);
			ArcSegment arcSegment = dPTO1haC5P(posture, num2, num);
			if (Nb0OioQxMe(arcSegment))
			{
				Radian radian2 = (Radian)posture.Theata - (Radian)((LdPOTWE5cV.Theata + WYTO7UOcZh.Theata) / 2.0);
				double num3 = Math.Abs(new LineSegment(end: new Point((LdPOTWE5cV.X + WYTO7UOcZh.X) / 2.0, (LdPOTWE5cV.Y + WYTO7UOcZh.Y) / 2.0), start: mOIOExftH3.Center).DistanceFrom(arcSegment.Start) / Math.Sin(radian2.Value)) * (double)HH9O0JV6Ed;
				double num4 = Math.Abs(num3 * radian2.Value);
				arcSegment = dPTO1haC5P(posture, num3, num4);
				list.Add(arcSegment);
				list2.Add(Tuple.Create(num3, num4));
				break;
			}
			radian += haSOk7yn7k;
			posture = new Posture(arcSegment.End.X, arcSegment.End.Y, arcSegment.EndDirection.Value);
			list.Add(arcSegment);
			list2.Add(Tuple.Create(num2, num));
		}
		mNaOXNEvVP(list, list2);
		return list.AsReadOnly();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void mNaOXNEvVP(List<ArcSegment> P_0, List<Tuple<double, double>> P_1)
	{
		ArcSegment arcSegment = P_0.Last();
		Posture posture = new Posture(arcSegment.End.X, arcSegment.End.Y, arcSegment.EndDirection.Value);
		P_1.Reverse();
		foreach (Tuple<double, double> item in P_1)
		{
			arcSegment = dPTO1haC5P(posture, item.Item1, item.Item2);
			P_0.Add(arcSegment);
			posture = new Posture(arcSegment.End.X, arcSegment.End.Y, arcSegment.EndDirection.Value);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool Nb0OioQxMe(ArcSegment P_0)
	{
		double num = Math.Abs((P_0.StartDirection - (Radian)((LdPOTWE5cV.Theata + WYTO7UOcZh.Theata) / 2.0)).Value * P_0.SignedRadius);
		double signedRadius = P_0.SignedRadius;
		ArcSegment arcSegment = dPTO1haC5P(y6ROagFufa(P_0.Start, P_0.StartDirection), signedRadius, num);
		Radian radian = (arcSegment.End - mOIOExftH3.Center).Radian;
		Radian radian2 = radian - (LdPOTWE5cV.GetPosition() - mOIOExftH3.Center).Radian;
		Radian radian3 = (WYTO7UOcZh.GetPosition() - mOIOExftH3.Center).Radian - radian;
		if (nVGOPLGgql(mOIOExftH3, arcSegment.End) && Math.Abs(radian2.Value) <= Math.Abs(radian3.Value))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool nVGOPLGgql(ArcSegment P_0, Point P_1)
	{
		Vector vector = P_0.Start - P_0.Center;
		Vector vector2 = P_0.End - P_0.Center;
		Vector vector3 = P_1 - P_0.Center;
		double num = Vector.RadianBetween(vector, vector3);
		double num2 = Vector.RadianBetween(vector3, vector2);
		return Math.Abs(Vector.RadianBetween(vector, vector2) - num - num2) < 1E-07;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Posture y6ROagFufa(Point P_0, Radian P_1)
	{
		return new Posture(P_0.X, P_0.Y, P_1.Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ArcSegment dPTO1haC5P(Posture P_0, double P_1, double P_2)
	{
		Vector vector = new Vector(P_1, (Radian)P_0.Theata + Math.PI / 2.0);
		Point point = P_0.GetPosition() + vector;
		Vector vector2 = new Vector(P_1, (Radian)P_0.Theata + Math.PI / 2.0 + P_2 / P_1);
		Point end = point - vector2;
		return new ArcSegment(P_0.GetPosition(), end, P_1);
	}
}
