using System;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.Pallet;
using E1N81s8xaPX9sf2Il14;
using F9KB2NUSoVWOhWQ1qTU;
using W6PRBNUpnyZqijG0HwO;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectForStorage : cUSJx88LZ8jlofXsRkM
{
	private LElDxDUat41b1jx5Tp4 Cdr4iSsXam;

	private ggjFDfUVdG53gBm95wm hGF4tPrrQL;

	[CompilerGenerated]
	private int Bpa4Nt0iGf;

	private DateTime uRr4RXL4AT;

	[CompilerGenerated]
	private double X3J4eSQC76;

	private Posture Ekd4bdVH7R;

	private double ouQ4HXgssv;

	[CompilerGenerated]
	private bool cgu4jkJ7Ih;

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Bpa4Nt0iGf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Bpa4Nt0iGf = bpa4Nt0iGf;
		}
	}

	public double MaxDetectionTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return X3J4eSQC76;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			X3J4eSQC76 = x3J4eSQC;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool d3C4UJ2XjG()
	{
		return cgu4jkJ7Ih;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void IO24AIJYgA(bool P_0)
	{
		cgu4jkJ7Ih = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectForStorage(Posture P_0, double P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Ekd4bdVH7R = P_0;
		ouQ4HXgssv = P_1;
		Cdr4iSsXam = LiftPerceptionFunction.LiftPerception;
		PalletTypeID = -1;
		MaxDetectionTime = Predefine.KxHeEslDxB().MaxDetectionTime;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectForStorage";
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
		Cdr4iSsXam.Reset();
		Cdr4iSsXam.gbbVQJOsgjt(Ekd4bdVH7R, ouQ4HXgssv, PalletTypeID);
		uRr4RXL4AT = DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public override bool xtuVVidcMZa()
	{
		return hGF4tPrrQL.HasFlag((ggjFDfUVdG53gBm95wm)2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		double totalSeconds = (DateTime.Now - uRr4RXL4AT).TotalSeconds;
		if (totalSeconds > MaxDetectionTime)
		{
			if (d3C4UJ2XjG())
			{
				UHShoAX75m();
			}
			else
			{
				TaskStepBase.JsGhcje9vS.Debug("(detectingTime > MaxDetectionTime:" + totalSeconds);
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748777, Emergency.Unrecoverable));
			}
		}
		Cdr4iSsXam.RefreshWithLaserData();
		if (!Cdr4iSsXam.IsCompleted())
		{
			return;
		}
		hGF4tPrrQL = Cdr4iSsXam.ugCVQdNIV7Q();
		TaskStepBase.JsGhcje9vS.Debug("_perceptionState HasGoods:" + hGF4tPrrQL.HasFlag((ggjFDfUVdG53gBm95wm)2));
		if (hGF4tPrrQL.HasFlag((ggjFDfUVdG53gBm95wm)1) && hGF4tPrrQL.HasFlag((ggjFDfUVdG53gBm95wm)2))
		{
			UHShoAX75m();
		}
		else if (!d3C4UJ2XjG())
		{
			if (!hGF4tPrrQL.HasFlag((ggjFDfUVdG53gBm95wm)1))
			{
				TaskStepBase.JsGhcje9vS.Debug("!_perceptionState.HasFlag(PerceptionState.Safe)");
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748777, Emergency.Unrecoverable));
			}
			if (!hGF4tPrrQL.HasFlag((ggjFDfUVdG53gBm95wm)2))
			{
				TaskStepBase.JsGhcje9vS.Debug("!_perceptionState.HasFlag(PerceptionState.HasGoods)");
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748777, Emergency.Unrecoverable));
			}
		}
	}
}
