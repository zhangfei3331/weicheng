using System;
using System.Runtime.CompilerServices;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class MapRectangleEventArgs : EventArgs
{
	[CompilerGenerated]
	private MapPoint[] d9qb2YM2ky;

	public MapPoint[] Points
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return d9qb2YM2ky;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			d9qb2YM2ky = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapRectangleEventArgs(MapPoint point1, MapPoint point2)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		Points = new MapPoint[4];
		Points[0] = point1;
		Points[1] = new MapPoint(point1.X, point2.Y);
		Points[2] = point2;
		Points[3] = new MapPoint(point2.X, point1.Y);
	}
}
