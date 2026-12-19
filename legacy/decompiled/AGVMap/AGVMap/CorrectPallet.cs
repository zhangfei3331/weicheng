using System;
using System.Runtime.CompilerServices;
using AGV;
using AGV.Geometry;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class CorrectPallet
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public CorrectPallet()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int hcRbp0uyZo(Posture P_0, Posture P_1)
	{
		Radian radian = new Radian(((new Point(P_1.X, P_1.Y) - new Point(P_0.X, P_0.Y)).Radian.Value - P_0.Theata) * 2.0 + P_0.Theata);
		Radian radian2 = new Radian(radian.Value - P_1.Theata);
		if (radian2.Value > 0.0)
		{
			return 1;
		}
		if (radian2.Value < 0.0)
		{
			return -1;
		}
		return 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CreateSCurve(Posture pointA, Posture pointB, out ArcSegment curveA, out ArcSegment curveB)
	{
		Vector vector = new Vector(1.0, new Radian(pointA.Theata + Math.PI / 2.0));
		Vector vector2 = new Vector(1.0, new Radian(pointB.Theata - Math.PI / 2.0));
		double x = pointA.X;
		double y = pointA.Y;
		double x2 = pointB.X;
		double y2 = pointB.Y;
		double x3 = vector.X;
		double y3 = vector.Y;
		double x4 = vector2.X;
		double y4 = vector2.Y;
		double num = x2 - x;
		double num2 = y2 - y;
		double num3 = x4 - x3;
		double num4 = y4 - y3;
		double num5 = Math.Pow(num3, 2.0) + Math.Pow(num4, 2.0) - 4.0;
		double num6 = 2.0 * (num * num3 + num2 * num4);
		double num7 = Math.Pow(num, 2.0) + Math.Pow(num2, 2.0);
		double x5 = Math.Pow(num6, 2.0) - 4.0 * num5 * num7;
		double num8 = (0.0 - num6 + Math.Pow(x5, 0.5)) / 2.0 / num5;
		double num9 = (0.0 - num6 - Math.Pow(x5, 0.5)) / 2.0 / num5;
		double num10 = ((hcRbp0uyZo(pointA, pointB) == 1) ? ((!(num8 > 0.0)) ? num9 : num8) : ((!(num8 < 0.0)) ? num9 : num8));
		Point point = new Point(x2 + num10 * x4, y2 + num10 * y4);
		Point point2 = new Point(x + num10 * x3, y + num10 * y3);
		Point point3 = new Point((point2.X + point.X) / 2.0, (point2.Y + point.Y) / 2.0);
		curveA = new ArcSegment(new Point(pointA.X, pointA.Y), point3, num10);
		curveB = new ArcSegment(point3, new Point(pointB.X, pointB.Y), 0.0 - num10);
		return true;
	}
}
