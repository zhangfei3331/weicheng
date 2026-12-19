using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Paths;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectForGetWithMove : TaskStepBase
{
	private Path m7GLHc7pjf;

	private Path EmyLjAt3CP;

	private TaskStepDetectForGet y0dLB08GgK;

	private TaskStepMove m6TLw7UsEc;

	private bool I4XLyCSDka;

	[CompilerGenerated]
	private int zEpL3mnayV;

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zEpL3mnayV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zEpL3mnayV = num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectForGetWithMove";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectForGetWithMove(Path P_0, Path P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		I4XLyCSDka = true;
		base._002Ector();
		m7GLHc7pjf = P_0;
		EmyLjAt3CP = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		if (w9YLRDxmOf() < Predefine.KxHeEslDxB().SkipPerceptionLength)
		{
			I4XLyCSDka = false;
			return;
		}
		I4XLyCSDka = true;
		m6TLw7UsEc = new TaskStepMove(EmyLjAt3CP, oODdJQAmG2np1Pp7FaA.None);
		y0dLB08GgK = new TaskStepDetectForGet(PathExtensions.fNVtrjefDB(m7GLHc7pjf, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0)
		{
			PalletTypeID = PalletTypeID
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		if (!I4XLyCSDka)
		{
			UHShoAX75m();
		}
		else if (m6TLw7UsEc.aYeVVnH1LAd() != TaskStatus.Completed)
		{
			m6TLw7UsEc.s1MVV62bqXN();
		}
		else if (y0dLB08GgK.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
		else
		{
			y0dLB08GgK.s1MVV62bqXN();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double w9YLRDxmOf()
	{
		return App.AGV.kpDb49tlZJ().ArmPosture.GetPosition().DistanceFrom(m7GLHc7pjf.PathSegments.Last().GetPoint());
	}
}
