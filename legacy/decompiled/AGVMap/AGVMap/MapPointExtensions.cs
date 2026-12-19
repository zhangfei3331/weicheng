using System.Runtime.CompilerServices;
using System.Windows;

namespace AGVMap;

public static class MapPointExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MapPoint Offset(this MapPoint point, Point offset)
	{
		return point.Offset(new MapPoint(((Point)(ref offset)).X, ((Point)(ref offset)).Y));
	}
}
