using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Paths;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task.TaskStep;

internal class TaskStepMoveForkBeforeStop : TaskStepBase
{
	[CompilerGenerated]
	private TaskStepMove eiAfugLBgw;

	[CompilerGenerated]
	private TaskStepMoveFork uxufcHoYe1;

	private Path Fc7fKDKFoo;

	[CompilerGenerated]
	private double HRufVx0xKX;

	public TaskStepMoveFork TaskStepMoveFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return uxufcHoYe1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			uxufcHoYe1 = taskStepMoveFork;
		}
	}

	public double FinishDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return HRufVx0xKX;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			HRufVx0xKX = hRufVx0xKX;
		}
	}

	public bool LoadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			TaskStepMoveFork.LoadingCheck = flag;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public TaskStepMove n5efQIyIZf()
	{
		return eiAfugLBgw;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void rL0fGLrxRf(TaskStepMove P_0)
	{
		eiAfugLBgw = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepMoveForkBeforeStop(Path P_0, oODdJQAmG2np1Pp7FaA P_1, string P_2, double P_3, double P_4, double P_5, double P_6, double P_7 = double.NaN)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Fc7fKDKFoo = P_0;
		rL0fGLrxRf(new TaskStepMove(P_0, P_1));
		if (P_1 == (oODdJQAmG2np1Pp7FaA)2 || P_1 == (oODdJQAmG2np1Pp7FaA)1)
		{
			n5efQIyIZf().PreciseMode = true;
		}
		TaskStepMoveFork = new TaskStepMoveFork(P_2, P_3, P_4, P_5, P_6, P_7);
		FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepMoveForkBeforeStop";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		n5efQIyIZf().KeepStill = !rghfmSsnQn();
		n5efQIyIZf().s1MVV62bqXN();
		TaskStepMoveFork.s1MVV62bqXN();
		if (TaskStepMoveFork.aYeVVnH1LAd() == TaskStatus.Completed && n5efQIyIZf().aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double AHrfpI9nKf()
	{
		return App.AGV.kpDb49tlZJ().ArmPosture.GetPosition().DistanceFrom(Fc7fKDKFoo.PathSegments.Last().GetPoint());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected bool rghfmSsnQn()
	{
		if (AHrfpI9nKf() < FinishDistance && TaskStepMoveFork.aYeVVnH1LAd() != TaskStatus.Completed)
		{
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		n5efQIyIZf().FePVVrEPgoo();
		TaskStepMoveFork.FePVVrEPgoo();
	}
}
