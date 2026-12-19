using System;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.Pallet;
using F9KB2NUSoVWOhWQ1qTU;
using YDyXfHUY6ja8Xf9FNCD;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectRack : TaskStepBase
{
	private OFh99rUWnMFTHtfYveI eFN08VOwNp;

	[CompilerGenerated]
	private bool rrL0iMTIl9;

	private DateTime DJB0tRL8bf;

	[CompilerGenerated]
	private double OPB0NYT1GQ;

	[CompilerGenerated]
	private double KbT0RNH9sv;

	public bool Breakdown
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rrL0iMTIl9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			rrL0iMTIl9 = flag;
		}
	}

	public double MaxDetectionTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OPB0NYT1GQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			OPB0NYT1GQ = oPB0NYT1GQ;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double m8j0TV7sn4()
	{
		return KbT0RNH9sv;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void z8e0Ug8dhi(double P_0)
	{
		KbT0RNH9sv = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectRack()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		eFN08VOwNp = LiftPerceptionFunction.LiftPerception;
		MaxDetectionTime = 3.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectRack";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		eFN08VOwNp.Reset();
		eFN08VOwNp.VcfVQRjVoOt();
		DJB0tRL8bf = DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if ((DateTime.Now - DJB0tRL8bf).TotalSeconds > MaxDetectionTime)
		{
			if (Breakdown)
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(119538432, Emergency.Unrecoverable));
			}
			UHShoAX75m();
		}
		else if (eFN08VOwNp.KJ5VQ8KMLME(m8j0TV7sn4()) == (ggjFDfUVdG53gBm95wm)4)
		{
			UHShoAX75m();
		}
	}
}
