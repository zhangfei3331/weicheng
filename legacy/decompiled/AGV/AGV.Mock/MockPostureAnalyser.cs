using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.PostureAnalyser;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Mock;

internal class MockPostureAnalyser : IPostureAnalyser
{
	private PostureAnalyserDistrictHelper hWKwNPvKn9;

	private Posture lErwRFJGeW;

	private int ysrweqfkbY;

	[CompilerGenerated]
	private Posture mKbwbbp4UQ;

	[CompilerGenerated]
	private double TIQwHasf4f;

	public Posture ArmPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return lErwRFJGeW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			lErwRFJGeW = posture;
			if (!string.IsNullOrWhiteSpace(hWKwNPvKn9.GetDistrict(this)))
			{
				District = hWKwNPvKn9.GetDistrict(this);
			}
		}
	}

	public string District
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ysrweqfkbY++.ToString();
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		private set
		{
		}
	}

	public IPostureAnalyserLogger Logger
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return null;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
		}
	}

	public Posture Odometer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mKbwbbp4UQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			mKbwbbp4UQ = posture;
		}
	}

	public Posture Posture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ArmPosture;
		}
	}

	public double Reliability
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TIQwHasf4f;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TIQwHasf4f = tIQwHasf4f;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Config(IDictionary<string, string> P_0)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Refresh(DateTime dateTime, IAGVParameter agv)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Stop()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockPostureAnalyser()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		hWKwNPvKn9 = new PostureAnalyserDistrictHelper();
		base._002Ector();
	}
}
