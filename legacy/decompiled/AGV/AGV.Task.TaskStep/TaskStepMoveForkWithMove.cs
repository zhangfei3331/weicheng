using System.Runtime.CompilerServices;
using AGV.Paths;
using WMbKQFih5lsF5NIBd8D;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task.TaskStep;

internal class TaskStepMoveForkWithMove : TaskStepBase, huYiWPi44KRXs3nkvJ6
{
	[CompilerGenerated]
	private TaskStepMove YP9WkNUIZe;

	[CompilerGenerated]
	private TaskStepMoveFork OR1WqRt3T2;

	[CompilerGenerated]
	private bool? liqWltv4m0;

	[CompilerGenerated]
	private bool hXcW5mlhnJ;

	[CompilerGenerated]
	private bool tBCWJolYXq;

	private Path nfOW2POte3;

	public TaskStepMoveFork TaskStepMoveFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OR1WqRt3T2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			OR1WqRt3T2 = oR1WqRt3T;
		}
	}

	public bool KeepStill
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return hXcW5mlhnJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			hXcW5mlhnJ = flag;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public TaskStepMove qe1WbjIhkR()
	{
		return YP9WkNUIZe;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void pHaWHovpb5(TaskStepMove P_0)
	{
		YP9WkNUIZe = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool? nusWysgrnI()
	{
		return liqWltv4m0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void uIJW3FHeeJ(bool? P_0)
	{
		liqWltv4m0 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool B4sVVAVAFuV()
	{
		return tBCWJolYXq;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void cmwVVF4xjk0(bool P_0)
	{
		tBCWJolYXq = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepMoveForkWithMove(Path P_0, oODdJQAmG2np1Pp7FaA P_1, string P_2, double P_3, double P_4, double P_5, double P_6, double P_7 = double.NaN)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		nfOW2POte3 = P_0;
		pHaWHovpb5(new TaskStepMove(P_0, P_1));
		TaskStepMoveFork = new TaskStepMoveFork(P_2, P_3, P_4, P_5, P_6, P_7);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepMoveForkWithMove";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if (B4sVVAVAFuV())
		{
			TaskStepMoveFork.cmwVVF4xjk0(_0020: true);
			qe1WbjIhkR().cmwVVF4xjk0(_0020: true);
			TaskStepMoveFork.s1MVV62bqXN();
			qe1WbjIhkR().s1MVV62bqXN();
		}
		else if (nusWysgrnI().HasValue && nusWysgrnI().Value)
		{
			TaskStepMoveFork.s1MVV62bqXN();
			qe1WbjIhkR().KeepStill = TaskStepMoveFork.aYeVVnH1LAd() != TaskStatus.Completed;
			qe1WbjIhkR().s1MVV62bqXN();
		}
		else if (nusWysgrnI().HasValue && !nusWysgrnI().Value)
		{
			qe1WbjIhkR().s1MVV62bqXN();
			TaskStepMoveFork.KeepStill = qe1WbjIhkR().aYeVVnH1LAd() != TaskStatus.Completed;
			TaskStepMoveFork.s1MVV62bqXN();
		}
		else
		{
			qe1WbjIhkR().s1MVV62bqXN();
			TaskStepMoveFork.s1MVV62bqXN();
		}
		if (TaskStepMoveFork.aYeVVnH1LAd() == TaskStatus.Completed && qe1WbjIhkR().aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		qe1WbjIhkR().FePVVrEPgoo();
		TaskStepMoveFork.FePVVrEPgoo();
	}
}
