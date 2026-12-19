using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.RunStatus;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.ControlCenter;

internal class AfterRegionControl : RegionControlBase
{
	private object z4QmmWpBbA;

	private List<int> kvUmQYcLHp;

	private List<int> NTqmGmG6aH;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AfterRegionControl()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		z4QmmWpBbA = new object();
		kvUmQYcLHp = new List<int>();
		NTqmGmG6aH = new List<int>();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double WTtVVNudeUx(Posture P_0, string P_1, Path P_2)
	{
		double result = 2.5;
		lock (z4QmmWpBbA)
		{
			kvUmQYcLHp.Clear();
			foreach (ControlRegion item in h1VmEKSUh4(P_0, P_1))
			{
				if (!NTqmGmG6aH.Contains(item.Id))
				{
					if (!kvUmQYcLHp.Contains(item.Id * -1))
					{
						kvUmQYcLHp.Add(item.Id * -1);
					}
					result = 0.0;
				}
			}
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(IEnumerable<int> regionIds)
	{
		lock (z4QmmWpBbA)
		{
			NTqmGmG6aH.Clear();
			if (regionIds.Any())
			{
				NTqmGmG6aH.AddRange(regionIds);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IEnumerable<int> an6VVsotLWx()
	{
		lock (z4QmmWpBbA)
		{
			List<int> list = new List<int>();
			list.AddRange(NTqmGmG6aH);
			list.AddRange(kvUmQYcLHp);
			return list;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(RunStatusType runStatusType, Posture armPosture, string district)
	{
		base.Refresh(runStatusType, armPosture, district);
		if (runStatusType != RunStatusType.Auto)
		{
			kvUmQYcLHp.Clear();
		}
	}
}
