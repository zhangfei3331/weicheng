using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using WfmIcDAvM3qwsSLkFJK;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.Clamped, TaskType.Loading)]
internal class TaskGetOfClamp : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO
{
	[CompilerGenerated]
	private Path tn1lnUJ5Nd;

	[CompilerGenerated]
	private IList<Path> Pc2l7xv5Ji;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tn1lnUJ5Nd;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			tn1lnUJ5Nd = path;
		}
	}

	public bool LoadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("LoadingCheck", _0020: false);
		}
	}

	public bool ParkWhileMovingFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("ParkWhileMovingFork", _0020: false);
		}
	}

	public double StopLengthForGet
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StopLengthForGet", (float)Predefine.KxHeEslDxB().StopLengthForGet);
		}
	}

	public float PerceptionHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("PerceptionHeight", float.NaN);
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

	public double PressureThreshold
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("PressureThreshold", Predefine.NH9eMEIqNh().PressureThreshold);
		}
	}

	public bool AdjustFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("AdjustFork", _0020: false);
		}
	}

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().RsHJhaIeOp("PalletTypeID", -1);
		}
	}

	public float CutDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("CutDistance", (float)Predefine.MoseQkpfFD().CutDistanceOfGet);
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

	public bool DoNotMove
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DoNotMove", _0020: false);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return Pc2l7xv5Ji;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void hPnlGXUcbg(IList<Path> P_0)
	{
		Pc2l7xv5Ji = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Kkwlmn0VrH()
	{
		if (Path.Forward)
		{
			throw new ArgumentException("取货路径必须是倒车路径,请检查任务列表或路径文件。");
		}
		if ((double)ULL2yZ3Da6().OutZ <= (double)ULL2yZ3Da6().Z + 0.05)
		{
			throw new ArgumentException("入叉高度(Z)+0.05要小于出叉高度（OutZ）");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskGetOfClamp(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		P_1 = TaskBase.M3b2LdPDbX(vPV2hQrLnY(P_1, EndOffsetX, EndOffsetY), EndOffsetX, EndOffsetY);
		P_1 = hSt244Xq06(P_1);
		Path = P_1;
		hPnlGXUcbg(new List<Path> { P_1 });
		Kkwlmn0VrH();
		if (AdaptiveMode || AdjustFork)
		{
			double num;
			Path path = TaskBase.uKE2XVNGBH(P_1, StopLengthForGet, Predefine.KxHeEslDxB().TravelLengthForGet, out num);
			double num2 = Predefine.NH9eMEIqNh().LiftReachDistance - num;
			double num3 = ((!float.IsNaN(PerceptionHeight)) ? ((double)PerceptionHeight) : ((double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().PalletHeightDifference));
			if (ParkWhileMovingFork)
			{
				vkF22g9bTi(new TaskStepMoveFork("ZYC", 0.0, 0.0, num3, 0.0, ULL2yZ3Da6().C));
			}
			vkF22g9bTi(new TaskStepDetectWithMoveAndFork(P_1, path, "ZYC", 0.0, 0.0, num3, 0.0, ULL2yZ3Da6().C)
			{
				PalletTypeID = PalletTypeID,
				FinishDistance = num2,
				AdjustFork = AdjustFork,
				AdaptiveMode = AdaptiveMode
			});
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0, 0.0));
			float num4 = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfGet);
			TaskStepMove taskStepMove = new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)1);
			taskStepMove.dHsYkGjbGv(0f - num4 + (float)Predefine.MoseQkpfFD().LoadingOffset);
			taskStepMove.AdaptiveMode = AdaptiveMode;
			taskStepMove.CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
			taskStepMove.aUHhaEU3Z7(CompletedInformationTags.EFpJZwb6cB);
			vkF22g9bTi(taskStepMove);
			TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("CZ", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0, ULL2yZ3Da6().OutC);
			taskStepMoveFork.CtpgMKnNwZ("C");
			taskStepMoveFork.LoadingCheck = LoadingCheck;
			taskStepMoveFork.PressureThreshold = PressureThreshold;
			vkF22g9bTi(taskStepMoveFork);
		}
		else if (DoNotMove)
		{
			TaskStepMoveFork taskStepMoveFork2 = new TaskStepMoveFork("CZ", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0, ULL2yZ3Da6().OutC);
			taskStepMoveFork2.CtpgMKnNwZ("C");
			taskStepMoveFork2.PressureThreshold = PressureThreshold;
			vkF22g9bTi(taskStepMoveFork2);
		}
		else
		{
			if (ParkWhileMovingFork)
			{
				vkF22g9bTi(new TaskStepMoveFork("ZYC", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0, ULL2yZ3Da6().C));
			}
			TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(P_1, (oODdJQAmG2np1Pp7FaA)1, "ZYC", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0, ULL2yZ3Da6().C);
			taskStepMoveForkBeforeStop.FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance;
			taskStepMoveForkBeforeStop.LoadingCheck = LoadingCheck;
			taskStepMoveForkBeforeStop.aUHhaEU3Z7(CompletedInformationTags.EFpJZwb6cB);
			TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop2 = taskStepMoveForkBeforeStop;
			taskStepMoveForkBeforeStop2.n5efQIyIZf().CutDistance = CutDistance;
			vkF22g9bTi(taskStepMoveForkBeforeStop2);
			TaskStepMoveFork taskStepMoveFork3 = new TaskStepMoveFork("CZ", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0, ULL2yZ3Da6().OutC);
			taskStepMoveFork3.CtpgMKnNwZ("C");
			taskStepMoveFork3.PressureThreshold = PressureThreshold;
			vkF22g9bTi(taskStepMoveFork3);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskGetOfClamp";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		if (LoadingCheck && !App.AGV.kpDb49tlZJ().TouchGoods)
		{
			P_0 = "未取到货物";
			return false;
		}
		return LOV2JSumtu(out P_0);
	}
}
