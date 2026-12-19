using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using AGV.Paths;
using AGV.Task;
using AGV.Task.TaskStep;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;
using yGCDm0iDr8u5MJIVCZD;

namespace AGwja38Fk0KwOgEbtkg;

internal class gBfhwC8VucwCVoZRcN7<juQVK68ShR7nGViubeQ> : TaskStepBase, XJwX6Pio3B4a7FcMxlZ where juQVK68ShR7nGViubeQ : TaskStepForNotMoveBase, new()
{
	[CompilerGenerated]
	private TaskStepMoveForkBeforeStop WjPrOKZWmh;

	[CompilerGenerated]
	private juQVK68ShR7nGViubeQ yg6rk0DShl;

	[CompilerGenerated]
	private bool YMFrqVelru;

	public TaskStepMoveForkBeforeStop TaskStepMoveForkBeforeStop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WjPrOKZWmh;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			WjPrOKZWmh = wjPrOKZWmh;
		}
	}

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return TaskStepMoveForkBeforeStop.n5efQIyIZf().Path;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public juQVK68ShR7nGViubeQ c43rHNtHW5()
	{
		return yg6rk0DShl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void YrhrjQgxKw(juQVK68ShR7nGViubeQ b2E8Hv8nBI4hMMrUwfD)
	{
		yg6rk0DShl = b2E8Hv8nBI4hMMrUwfD;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool d8erwKjwF7()
	{
		return YMFrqVelru;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void IWuryCvVfI(bool P_0)
	{
		YMFrqVelru = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public gBfhwC8VucwCVoZRcN7(Path P_0, oODdJQAmG2np1Pp7FaA P_1, string P_2, double P_3, double P_4, double P_5, double P_6, double P_7 = double.NaN)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		TaskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7);
		YrhrjQgxKw(new juQVK68ShR7nGViubeQ());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepWithMoveAndFork&" + c43rHNtHW5().aihVVYwKnKx();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if (c43rHNtHW5().aYeVVnH1LAd() == TaskStatus.Completed && (TaskStepMoveForkBeforeStop.aYeVVnH1LAd() == TaskStatus.Completed || d8erwKjwF7()))
		{
			UHShoAX75m();
			return;
		}
		TaskStepMoveForkBeforeStop.s1MVV62bqXN();
		c43rHNtHW5().s1MVV62bqXN();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		TaskStepMoveForkBeforeStop.FePVVrEPgoo();
		c43rHNtHW5().FePVVrEPgoo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return TaskStepMoveForkBeforeStop.cQ0VV717J8W().Union(c43rHNtHW5().cQ0VV717J8W());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public Vector epnVVewG9R0()
	{
		return TaskStepMoveForkBeforeStop.n5efQIyIZf().epnVVewG9R0();
	}
}
