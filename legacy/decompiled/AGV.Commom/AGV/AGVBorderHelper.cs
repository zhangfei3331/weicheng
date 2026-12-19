using System;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using QJ5uHq37n5BYdxhaCa;

namespace AGV;

public class AGVBorderHelper
{
	private double yOZedmNkl;

	private double hByNX2efq;

	private double mPuOZLBhF;

	private double tdyVryNJn;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVBorderHelper(Size size, Point point)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector(size.Height, size.Width - point.X, point.X);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVBorderHelper(double width, double distanceToHead, double distanceToTail)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		double num = width / 2.0;
		yOZedmNkl = Math.Sqrt(distanceToHead * distanceToHead + num * num);
		hByNX2efq = Math.Sqrt(distanceToTail * distanceToTail + num * num);
		mPuOZLBhF = Math.Atan2(num, distanceToHead);
		tdyVryNJn = Math.Atan2(num, distanceToTail);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Region GetBorder(Posture armPosture)
	{
		return new Region(new Point[4]
		{
			gDaromxoe(armPosture, yOZedmNkl, mPuOZLBhF),
			gDaromxoe(armPosture, yOZedmNkl, 0.0 - mPuOZLBhF),
			gDaromxoe(armPosture, hByNX2efq, Math.PI + tdyVryNJn),
			gDaromxoe(armPosture, hByNX2efq, Math.PI - tdyVryNJn)
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Point gDaromxoe(Posture P_0, double P_1, double P_2)
	{
		return new Vector(P_0.X, P_0.Y) + Point.FromPole(P_1, (Radian)(P_0.Theata + P_2));
	}
}
