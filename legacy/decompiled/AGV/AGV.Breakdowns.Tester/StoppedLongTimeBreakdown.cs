using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.RunStatus;
using XSG2XZvnYr9JGfk2nT;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class StoppedLongTimeBreakdown : BreakdownTester
{
	[CompilerGenerated]
	private double iekvh71sTi;

	[CompilerGenerated]
	private double CFavWRcWSl;

	private int YhjvYEygVv;

	private int om7vgsNpoe;

	[XmlAttribute]
	public double StopSeconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iekvh71sTi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			iekvh71sTi = value;
		}
	}

	[XmlAttribute]
	public double ControlCenterStopSeconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return CFavWRcWSl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			CFavWRcWSl = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StoppedLongTimeBreakdown()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		StopSeconds = 120.0;
		ControlCenterStopSeconds = 240.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (App.AGV.MotionControl.Path != null && App.AGV.KNRbkBLh4g().RunStatusType == RunStatusType.Auto)
		{
			if (App.AGV.eiMbbiUOyH() == 0.0)
			{
				if (App.AGV.D0tbBhStQb() == (KWfQeLGPsL366ktBZq)1)
				{
					YhjvYEygVv = 0;
					om7vgsNpoe = 0;
					return null;
				}
				if (App.AGV.D0tbBhStQb() == (KWfQeLGPsL366ktBZq)2)
				{
					YhjvYEygVv = 0;
					if ((double)om7vgsNpoe++ > ControlCenterStopSeconds * 100.0)
					{
						return new Breakdown(37749262, Emergency.Unrecoverable);
					}
					return null;
				}
			}
			if (App.AGV.MotionControl.dE4VQkGFY7K())
			{
				YhjvYEygVv = 0;
				if ((double)om7vgsNpoe++ > ControlCenterStopSeconds * 100.0)
				{
					return new Breakdown(37749262, Emergency.Unrecoverable);
				}
				return null;
			}
			if (Math.Abs(App.AGV.kpDb49tlZJ().Velocity) <= 0.01)
			{
				om7vgsNpoe = 0;
				if ((double)YhjvYEygVv++ > StopSeconds * 100.0)
				{
					return new Breakdown(37748755, Emergency.Unrecoverable);
				}
				return null;
			}
		}
		YhjvYEygVv = 0;
		om7vgsNpoe = 0;
		return null;
	}
}
