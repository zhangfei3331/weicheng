using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using AtLxa8iI9fI8xvuf9Am;
using CNvCa3ArEnhwQJJgia9;
using WfmIcDAvM3qwsSLkFJK;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.CounterBalanced, TaskType.MoveTo)]
internal class TaskLeaveOfCounterBalanced : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO, RPS6O8A05jVsRMYT6q3
{
	[CompilerGenerated]
	private Path bUuLiyjVMt;

	[CompilerGenerated]
	private IList<Path> w02LtusGHm;

	private TaskStepMove wgBLNsjBhq;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bUuLiyjVMt;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			bUuLiyjVMt = path;
		}
	}

	public bool HeightCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("HeightCheck", _0020: false);
		}
	}

	public bool WidthCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("WidthCheck", _0020: false);
		}
	}

	public bool DoNotMoveFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DoNotMoveFork", _0020: false);
		}
	}

	public bool EfficientMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("EfficientMode", Predefine.MoseQkpfFD().EfficientModeWhenLeaving);
		}
	}

	public oODdJQAmG2np1Pp7FaA FunctionOfMove
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (oODdJQAmG2np1Pp7FaA)Y9O2fELnNY().RuXJmHMfE2(typeof(oODdJQAmG2np1Pp7FaA), "FunctionOfMove", oODdJQAmG2np1Pp7FaA.None);
		}
	}

	public bool AdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("AdaptiveMode", _0020: false);
		}
	}

	public float CutDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("CutDistance", (float)Predefine.MoseQkpfFD().CutDistanceOfPut);
		}
	}

	public float FinishDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("FinishDistance", (float)Predefine.NH9eMEIqNh().LiftReachDistance);
		}
	}

	public float PerceptionHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("PerceptionHeight", -1f);
		}
	}

	public double StopLengthForRack
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StopLengthForRack", (float)Predefine.KxHeEslDxB().StopLengthForRack);
		}
	}

	public float EndOffsetX
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("EndOffsetX", 0f);
		}
	}

	public float EndOffsetY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("EndOffsetY", 0f);
		}
	}

	public float StartOffsetX
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StartOffsetX", 0f);
		}
	}

	public float StartOffsetY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StartOffsetY", 0f);
		}
	}

	public bool Charging
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("Charging", _0020: false);
		}
	}

	public int ChargingPile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().RsHJhaIeOp("ChargingPile", 0);
		}
	}

	public bool PreciseMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("PreciseMode", _0020: false);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return w02LtusGHm;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void RcM6EtovRs(IList<Path> P_0)
	{
		w02LtusGHm = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public double UdQVQLcbaCb()
	{
		return wgBLNsjBhq.XclWcc4tXY();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskLeaveOfCounterBalanced(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		P_1 = TaskBase.M3b2LdPDbX(P_1, EndOffsetX, EndOffsetY);
		P_1 = TaskBase.ov02xAKaRX(P_1, StartOffsetX, StartOffsetY);
		Path = hSt244Xq06(P_1);
		RcM6EtovRs(new List<Path> { Path });
		if (Charging)
		{
			TaskStepMove taskStepMove = new TaskStepMove(P_1, oODdJQAmG2np1Pp7FaA.None);
			taskStepMove.fVyYWRxQ6a(Charging);
			taskStepMove.ChargingPile = ChargingPile;
			TaskStepMove taskStepMove2 = taskStepMove;
			wgBLNsjBhq = taskStepMove;
			vkF22g9bTi(taskStepMove2);
		}
		else if (!P_1.Forward && AdaptiveMode)
		{
			double num;
			Path path = TaskBase.uKE2XVNGBH(P_1, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack, out num);
			double num2 = Predefine.NH9eMEIqNh().LiftReachDistance - num;
			TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(path, oODdJQAmG2np1Pp7FaA.None, "Z", 0.0, 0.0, (!(PerceptionHeight < 0f)) ? ((double)PerceptionHeight) : ((double)ULL2yZ3Da6().OutZ + Predefine.KxHeEslDxB().StorageHeightDifference), 0.0)
			{
				FinishDistance = num2
			};
			wgBLNsjBhq = taskStepMoveForkBeforeStop.n5efQIyIZf();
			vkF22g9bTi(taskStepMoveForkBeforeStop);
			vkF22g9bTi(new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)2)
			{
				AdaptiveMode = true,
				CutDistance = CutDistance
			});
		}
		else if (DoNotMoveFork)
		{
			wgBLNsjBhq = new TaskStepMove(Path, FunctionOfMove)
			{
				WidthCheck = WidthCheck,
				PreciseMode = PreciseMode
			};
			vkF22g9bTi(wgBLNsjBhq);
		}
		else if (ULL2yZ3Da6().Order == "")
		{
			crnIXIidnVXYBAOvCBD crnIXIidnVXYBAOvCBD = new crnIXIidnVXYBAOvCBD(Path, FunctionOfMove, "Z", 0.0, 0.0, Predefine.NH9eMEIqNh().DefaultLiftZ, 0.0)
			{
				EfficientMode = EfficientMode,
				WidthCheck = WidthCheck
			};
			crnIXIidnVXYBAOvCBD.TaskStepMoveFork.HeightCheck = HeightCheck;
			crnIXIidnVXYBAOvCBD.uwZfFn8nkg().PreciseMode = PreciseMode;
			wgBLNsjBhq = crnIXIidnVXYBAOvCBD.uwZfFn8nkg();
			vkF22g9bTi(crnIXIidnVXYBAOvCBD);
		}
		else
		{
			crnIXIidnVXYBAOvCBD crnIXIidnVXYBAOvCBD2 = new crnIXIidnVXYBAOvCBD(Path, FunctionOfMove, "Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0)
			{
				EfficientMode = EfficientMode,
				WidthCheck = WidthCheck
			};
			crnIXIidnVXYBAOvCBD2.TaskStepMoveFork.HeightCheck = HeightCheck;
			crnIXIidnVXYBAOvCBD2.uwZfFn8nkg().PreciseMode = PreciseMode;
			wgBLNsjBhq = crnIXIidnVXYBAOvCBD2.uwZfFn8nkg();
			vkF22g9bTi(crnIXIidnVXYBAOvCBD2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskLeaveOfCounterBalanced";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		return LOV2JSumtu(out P_0);
	}
}
