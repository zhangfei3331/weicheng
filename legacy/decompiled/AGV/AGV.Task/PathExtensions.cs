using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using AGV.Paths;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task;

internal static class PathExtensions
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public List<LineSegment> lastLines;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass2_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetCutPath_003Eb__2(ISegment item)
		{
			return !lastLines.Contains(item);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public List<LineSegment> lastLines;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass3_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetPathForPerception_003Eb__2(ISegment item)
		{
			return !lastLines.Contains(item);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Posture fNVtrjefDB(Path P_0, double P_1)
	{
		Path path = GKMtDLSPd8(P_0, P_1);
		Point end = path.Segments.Last().End;
		Radian radian = path.Segments.Last().EndDirection + (path.Forward ? 0.0 : Math.PI);
		return new Posture(end.X, end.Y, radian.Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Posture RPxtoUCIIy(Path P_0, double P_1)
	{
		Path path = GKMtDLSPd8(P_0, P_1);
		Point end = path.Segments.Last().End;
		Radian radian = path.Segments.Last().EndDirection + (path.Forward ? 0.0 : Math.PI);
		Transform2D transform2D = new Transform2D(end.X, end.Y, radian.Value);
		Transform2D transform2D2 = new Transform2D(Predefine.KxHeEslDxB().LoadPositionX, 0.0, 0.0);
		return (transform2D * transform2D2).ToPosture();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path GKMtDLSPd8(Path P_0, double P_1)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass2_0();
		if (P_1 == 0.0)
		{
			return P_0;
		}
		if (P_0.Forward)
		{
			throw new ArgumentOutOfRangeException("路径必须是倒车路径");
		}
		if (!(P_0.Segments.Last() is LineSegment))
		{
			throw new ArgumentOutOfRangeException("路径最后一段必须是直线路径");
		}
		CS_0024_003C_003E8__locals4.lastLines = P_0.Segments.Reverse().TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return item is LineSegment;
		}).Reverse()
			.OfType<LineSegment>()
			.ToList();
		double num = CS_0024_003C_003E8__locals4.lastLines.Sum([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
		{
			return item.Length;
		}) - P_1;
		if (num < -0.1)
		{
			throw new ArgumentOutOfRangeException("最后的直线路径过短");
		}
		Queue<LineSegment> queue = new Queue<LineSegment>(CS_0024_003C_003E8__locals4.lastLines);
		List<ISegment> list = P_0.Segments.TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return !CS_0024_003C_003E8__locals4.lastLines.Contains(item);
		}).ToList();
		while (num > 0.0)
		{
			LineSegment lineSegment = queue.Dequeue();
			if (num > lineSegment.Length)
			{
				num -= lineSegment.Length;
				list.Add(lineSegment);
				continue;
			}
			Point end = lineSegment.Start + new Vector(num, lineSegment.EndDirection);
			list.Add(new LineSegment(lineSegment.Start, end));
			break;
		}
		return new Path(forward: false, list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path dKXt4VTBnW(Path P_0, double P_1, double P_2, out double P_3)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass3_0();
		if (P_0.Forward)
		{
			throw new ArgumentOutOfRangeException("感知路径必须是倒车路径");
		}
		if (!(P_0.Segments.Last() is LineSegment))
		{
			throw new ArgumentOutOfRangeException("感知路径最后一段必须是直线路径");
		}
		CS_0024_003C_003E8__locals4.lastLines = P_0.Segments.Reverse().TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return item is LineSegment;
		}).Reverse()
			.OfType<LineSegment>()
			.ToList();
		double num = CS_0024_003C_003E8__locals4.lastLines.Sum([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
		{
			return item.Length;
		});
		double num2 = num - P_1;
		if (num2 < 0.0)
		{
			num2 = P_2;
		}
		P_3 = num - num2;
		Queue<LineSegment> queue = new Queue<LineSegment>(CS_0024_003C_003E8__locals4.lastLines);
		List<ISegment> list = P_0.Segments.TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return !CS_0024_003C_003E8__locals4.lastLines.Contains(item);
		}).ToList();
		while (num2 > 0.0)
		{
			LineSegment lineSegment = queue.Dequeue();
			if (num2 > lineSegment.Length)
			{
				num2 -= lineSegment.Length;
				list.Add(lineSegment);
				continue;
			}
			Point end = lineSegment.Start + new Vector(num2, lineSegment.EndDirection);
			list.Add(new LineSegment(lineSegment.Start, end));
			break;
		}
		return new Path(forward: false, list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path bcnthmeVlp(Path P_0, double P_1, double P_2)
	{
		double num;
		Path path = dKXt4VTBnW(P_0, P_1, P_2, out num);
		List<ISegment> list = new List<ISegment>();
		list.Add(new LineSegment(P_0.Segments.Last().End, path.Segments.Last().End));
		return new Path(forward: true, list);
	}
}
