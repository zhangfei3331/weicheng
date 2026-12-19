using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV;
using AGV.Geometry;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.HelperFunctions;

internal class CutLines
{
	private IList<Posture> cYtOM6t7D4;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CutLines(IList<MapPosture> P_0)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		cYtOM6t7D4 = P_0.Select([MethodImpl(MethodImplOptions.NoInlining)] (MapPosture item) =>
		{
			return item.GetPosture();
		}).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IList<Posture> cjQONGH8aI()
	{
		List<Posture> list = new List<Posture>();
		list.Add(cYtOM6t7D4.First());
		for (int i = 1; i < cYtOM6t7D4.Count; i++)
		{
			if (Math.Abs(cYtOM6t7D4[i].Theata - cYtOM6t7D4[i - 1].Theata) < 0.001)
			{
				list.Add(cYtOM6t7D4[i]);
				continue;
			}
			Point point = HJyOxFwf0d(cYtOM6t7D4[i], cYtOM6t7D4[i - 1]);
			double num = point.DistanceFrom(cYtOM6t7D4[i - 1].GetPosition());
			double num2 = point.DistanceFrom(cYtOM6t7D4[i].GetPosition());
			if (Math.Abs(num2 - num) < 0.001)
			{
				list.Add(cYtOM6t7D4[i]);
			}
			else if (num2 - num > 0.0)
			{
				Point point2 = cYtOM6t7D4[i].GetPosition() - new Vector(num2 - num, (Radian)cYtOM6t7D4[i].Theata);
				list.Add(new Posture(point2.X, point2.Y, cYtOM6t7D4[i].Theata));
				list.Add(cYtOM6t7D4[i]);
			}
			else
			{
				Point point3 = cYtOM6t7D4[i - 1].GetPosition() + new Vector(num - num2, (Radian)cYtOM6t7D4[i - 1].Theata);
				list.Add(new Posture(point3.X, point3.Y, cYtOM6t7D4[i - 1].Theata));
				list.Add(cYtOM6t7D4[i]);
			}
		}
		list.Add(cYtOM6t7D4.Last());
		return list.AsReadOnly();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Point HJyOxFwf0d(Posture P_0, Posture P_1)
	{
		Vector vector = new Vector(100.0, (Radian)P_0.Theata);
		Vector vector2 = new Vector(100.0, (Radian)P_1.Theata);
		LineSegment line = new LineSegment(P_0.GetPosition(), P_0.GetPosition() + vector);
		LineSegment line2 = new LineSegment(P_1.GetPosition(), P_1.GetPosition() + vector2);
		return GeometryMethod.GetCross(line, line2);
	}
}
