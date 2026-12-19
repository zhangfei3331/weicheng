using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using AGV.Geometry;
using AGV.Paths;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.HelperFunctions;

internal class WindowPathHelper
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path JVaHUjGoAq(string P_0, IMap P_1)
	{
		return MuyH90or6W(Path.Parse(P_0), P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path x4eHw1hcpb(bool P_0, ObservableCollection<AGVPathItem> P_1, IMap P_2)
	{
		return MuyH90or6W(new Path(P_0, P_1.Select([MethodImpl(MethodImplOptions.NoInlining)] (AGVPathItem item) =>
		{
			return new PathSegment(item.X, item.Y, item.R);
		})), P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path MuyH90or6W(Path P_0, IMap P_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_00f9: Expected O, but got Unknown
		PathFigureCollection val = new PathFigureCollection();
		Path val2 = new Path();
		val2.Data = (Geometry)new PathGeometry
		{
			Figures = val
		};
		foreach (ISegment segment in P_0.Segments)
		{
			PathFigure val3 = new PathFigure();
			val3.StartPoint = uy2HLHHWuM(segment.Start, P_1);
			PathSegmentCollection val4 = new PathSegmentCollection();
			if (segment is LineSegment)
			{
				val4.Add((PathSegment)new LineSegment
				{
					Point = uy2HLHHWuM(segment.End, P_1)
				});
			}
			else
			{
				ArcSegment arcSegment = segment as ArcSegment;
				val4.Add((PathSegment)new ArcSegment
				{
					Point = uy2HLHHWuM(segment.End, P_1),
					Size = new Size(arcSegment.Radius * (double)Map.GUIRATIO, arcSegment.Radius * (double)Map.GUIRATIO),
					SweepDirection = (SweepDirection)(!arcSegment.Counterclockwise)
				});
			}
			val3.Segments = val4;
			val.Add(val3);
		}
		return val2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Point uy2HLHHWuM(Point P_0, IMap P_1)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		MapPoint map = new MapPoint(P_0.X, P_0.Y);
		return P_1.Map2Windows(map);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WindowPathHelper()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}
}
