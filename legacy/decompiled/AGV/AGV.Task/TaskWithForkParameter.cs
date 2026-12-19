using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using AGV.Paths;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task;

internal class TaskWithForkParameter : TaskBase
{
	public static PostureRegionConfigs<RackStorageRegionConfig> onI2kTjuTR;

	[CompilerGenerated]
	private ForkParameter A002qh4BJB;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	protected ForkParameter ULL2yZ3Da6()
	{
		return A002qh4BJB;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void MLM23B9d4k(ForkParameter P_0)
	{
		A002qh4BJB = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskWithForkParameter(long P_0, IDictionary<string, string> P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_1);
		MLM23B9d4k(new ForkParameter
		{
			Order = Y9O2fELnNY().tFOJo6Q27Z("Order", "").ToUpper(),
			X = Y9O2fELnNY().u6sJDNnd5F("X", float.NaN),
			Y = Y9O2fELnNY().u6sJDNnd5F("Y", float.NaN),
			Z = Y9O2fELnNY().u6sJDNnd5F("Z", float.NaN),
			C = Y9O2fELnNY().u6sJDNnd5F("C", float.NaN),
			P = Y9O2fELnNY().u6sJDNnd5F("P", float.NaN),
			OutX = Y9O2fELnNY().u6sJDNnd5F("OutX", float.NaN),
			OutY = Y9O2fELnNY().u6sJDNnd5F("OutY", float.NaN),
			OutZ = Y9O2fELnNY().u6sJDNnd5F("OutZ", float.NaN),
			OutP = Y9O2fELnNY().u6sJDNnd5F("OutP", float.NaN),
			OutC = Y9O2fELnNY().u6sJDNnd5F("OutC", float.NaN)
		});
		nRp2jlCQJd();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void nRp2jlCQJd()
	{
		string text = ULL2yZ3Da6().Order;
		for (int i = 0; i < text.Length; i++)
		{
			char value = text[i];
			if (!Enumerable.Contains("XYZPC", value))
			{
				throw new ArgumentException("未定义的货叉运动轴：" + value);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected Path nCT2BF69Mf(Path P_0)
	{
		float num = Y9O2fELnNY().u6sJDNnd5F("AngleOfX", 0f);
		if (num != 0f && !double.IsNaN(ULL2yZ3Da6().Z))
		{
			List<ISegment> list = P_0.Segments.ToList();
			if (list.Last() is LineSegment lineSegment)
			{
				double num2 = (double)ULL2yZ3Da6().Z * Math.Tan((double)(num / 180f) * Math.PI);
				Vector vector = new Vector(num2 * -1.0, lineSegment.EndDirection);
				Point end = lineSegment.End + vector;
				LineSegment value = new LineSegment(lineSegment.Start, end);
				list[list.Count - 1] = value;
				return new Path(P_0.Forward, list);
			}
		}
		return P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void psY2wvFcLQ()
	{
		float num = Y9O2fELnNY().u6sJDNnd5F("AngleOfY", 0f);
		if (num != 0f && !double.IsNaN(ULL2yZ3Da6().Z) && !double.IsNaN(ULL2yZ3Da6().Y))
		{
			double num2 = (double)ULL2yZ3Da6().Z * Math.Tan((double)(num / 180f) * Math.PI);
			ULL2yZ3Da6().Y += (float)num2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TaskWithForkParameter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		onI2kTjuTR = new PostureRegionConfigs<RackStorageRegionConfig>("config\\货架区域.config");
	}
}
