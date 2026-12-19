using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.Geometry;
using AGV.Paths;
using AGV.RunStatus;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.ControlCenter;

internal class BeforehandRegionControl : RegionControlBase
{
	private enum Kcpu7DN5qhNIe0orUNj
	{
		None
	}

	private readonly Tuple<double, Kcpu7DN5qhNIe0orUNj>[] lHXmH43nuX;

	private object GetmjK2O48;

	private PostureSeeker FKNmBO5Jmv;

	private List<int> CHbmwa9Hil;

	private List<int> PTpmyyiqAh;

	private List<int> R0Km3PYCrB;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BeforehandRegionControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		lHXmH43nuX = new Tuple<double, Kcpu7DN5qhNIe0orUNj>[5]
		{
			Tuple.Create(0.0, (Kcpu7DN5qhNIe0orUNj)3),
			Tuple.Create(0.5, (Kcpu7DN5qhNIe0orUNj)3),
			Tuple.Create(1.0, (Kcpu7DN5qhNIe0orUNj)2),
			Tuple.Create(1.5, (Kcpu7DN5qhNIe0orUNj)1),
			Tuple.Create(2.0, Kcpu7DN5qhNIe0orUNj.None)
		};
		GetmjK2O48 = new object();
		FKNmBO5Jmv = new PostureSeeker(0.5, 0.4);
		CHbmwa9Hil = new List<int>();
		PTpmyyiqAh = new List<int>();
		R0Km3PYCrB = new List<int>();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double WTtVVNudeUx(Posture P_0, string P_1, Path P_2)
	{
		double num = 2.5;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		ISegment segment;
		Point point;
		bool flag = FKNmBO5Jmv.TryGetProjectivePoint(P_2, P_0, out segment, out point);
		Tuple<double, Kcpu7DN5qhNIe0orUNj>[] array = lHXmH43nuX;
		foreach (Tuple<double, Kcpu7DN5qhNIe0orUNj> tuple in array)
		{
			Posture furherrPostrue;
			if (tuple.Item1 == 0.0)
			{
				furherrPostrue = P_0;
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				FKNmBO5Jmv.GetPostureByDistance(P_2, segment, point, tuple.Item1, out furherrPostrue, out var _);
				if (double.IsNaN(furherrPostrue.X) || double.IsNaN(furherrPostrue.Y))
				{
					continue;
				}
			}
			List<int> list3 = new List<int>();
			lock (GetmjK2O48)
			{
				list3.AddRange(R0Km3PYCrB);
			}
			j1JmbZbVfh(furherrPostrue, P_1, list3, out var list4, out var list5);
			if (list5 != null && list5.Any() && tuple.Item1 == 0.0)
			{
				foreach (int item in list5)
				{
					if (!list2.Contains(item))
					{
						list2.Add(item);
					}
				}
			}
			if (list4 == null || !list4.Any())
			{
				continue;
			}
			if (tuple.Item2 == (Kcpu7DN5qhNIe0orUNj)3)
			{
				num = 0.0;
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(35652106, Emergency.Warning));
			}
			else if (tuple.Item2 == (Kcpu7DN5qhNIe0orUNj)2)
			{
				if (num > 0.4)
				{
					num = 0.4;
					BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(35652107, Emergency.Warning));
				}
			}
			else if (tuple.Item2 == (Kcpu7DN5qhNIe0orUNj)1 && num > 0.4)
			{
				num = 0.8;
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(35652107, Emergency.Warning));
			}
			foreach (int item2 in list4)
			{
				if (!list.Contains(item2))
				{
					list.Add(item2);
				}
			}
			break;
		}
		lock (GetmjK2O48)
		{
			CHbmwa9Hil.Clear();
			CHbmwa9Hil.AddRange(list);
			PTpmyyiqAh.Clear();
			PTpmyyiqAh.AddRange(list2);
			return num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void j1JmbZbVfh(Posture P_0, string P_1, List<int> P_2, out List<int> P_3, out List<int> P_4)
	{
		P_3 = new List<int>();
		P_4 = new List<int>();
		foreach (ControlRegion item in h1VmEKSUh4(P_0, P_1))
		{
			if (!P_2.Contains(item.Id))
			{
				if (!P_3.Contains(item.Id * -1))
				{
					P_3.Add(item.Id * -1);
				}
			}
			else if (!P_4.Contains(item.Id))
			{
				P_4.Add(item.Id);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(IEnumerable<int> regionIds)
	{
		lock (GetmjK2O48)
		{
			if (regionIds.Count() == 1 && regionIds.First() == int.MinValue)
			{
				PTpmyyiqAh.Clear();
			}
			R0Km3PYCrB.Clear();
			R0Km3PYCrB.AddRange(PTpmyyiqAh);
			foreach (int regionId in regionIds)
			{
				if (!R0Km3PYCrB.Contains(regionId))
				{
					R0Km3PYCrB.Add(regionId);
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IEnumerable<int> an6VVsotLWx()
	{
		lock (GetmjK2O48)
		{
			List<int> list = new List<int>();
			list.AddRange(R0Km3PYCrB);
			list.AddRange(CHbmwa9Hil);
			return list;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(RunStatusType runStatusType, Posture armPosture, string district)
	{
		base.Refresh(runStatusType, armPosture, district);
		if (runStatusType != RunStatusType.Auto)
		{
			Refresh(armPosture, district);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Refresh(Posture posture, string district)
	{
		List<int> list = new List<int>();
		lock (GetmjK2O48)
		{
			list.AddRange(R0Km3PYCrB);
		}
		j1JmbZbVfh(posture, district, list, out var collection, out var collection2);
		lock (GetmjK2O48)
		{
			CHbmwa9Hil.Clear();
			CHbmwa9Hil.AddRange(collection);
			PTpmyyiqAh.Clear();
			PTpmyyiqAh.AddRange(collection2);
		}
	}
}
