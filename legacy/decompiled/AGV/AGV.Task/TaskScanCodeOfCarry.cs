using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using CSYLATi0juwZueITlFW;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.Carry, TaskType.ScanCode, PathIsRequired = false)]
internal class TaskScanCodeOfCarry : TaskBase, OJ7UTQAdFESyZ2y2uSi
{
	[CompilerGenerated]
	private Path I6857uQoP3;

	[CompilerGenerated]
	private IList<Path> ITm5ZTpCFu;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return I6857uQoP3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			I6857uQoP3 = i6857uQoP;
		}
	}

	public float DistanceForStarting
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("DistanceForStarting", 0.3f);
		}
	}

	public int CountOfCode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().RsHJhaIeOp("CountOfCode", 0);
		}
	}

	public bool Breakdown
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("Breakdown", _0020: false);
		}
	}

	public float CutDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("CutDistance", (float)(0.3 + Predefine.MoseQkpfFD().CutDistanceOfGet));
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

	public float PerceptionHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("PerceptionHeight", -1f);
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

	public float FinishDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("FinishDistance", (float)Predefine.NH9eMEIqNh().LiftReachDistance);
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

	public List<string> TargetCodes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string text = Y9O2fELnNY().tFOJo6Q27Z("TargetCodes", "");
			if (text.Count() == 0)
			{
				return new List<string>();
			}
			return text.Split(new char[1] { ';' }).ToList();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return ITm5ZTpCFu;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void SaY5sugQXD(IList<Path> P_0)
	{
		ITm5ZTpCFu = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskScanCodeOfCarry(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		Path = P_1;
		SaY5sugQXD(new List<Path> { P_1 });
		if (P_1 == null)
		{
			TaskStepScanCode taskStepScanCode = new TaskStepScanCode();
			taskStepScanCode.aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			taskStepScanCode.EjuLf7QxV0(float.MaxValue);
			taskStepScanCode.CountOfCode = CountOfCode;
			taskStepScanCode.DoTLs1Das5(Breakdown);
			TaskStepScanCode taskStepScanCode2 = taskStepScanCode;
			vkF22g9bTi(taskStepScanCode2);
		}
		else if (AdaptiveMode)
		{
			double num = 0.0;
			Path path = TaskBase.uKE2XVNGBH(P_1, StopLengthForGet, Predefine.KxHeEslDxB().TravelLengthForGet, out num);
			vkF22g9bTi(new TaskStepMove(path, oODdJQAmG2np1Pp7FaA.None));
			vkF22g9bTi(new TaskStepDetectForGet(PathExtensions.fNVtrjefDB(P_1, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0)
			{
				PalletTypeID = PalletTypeID
			});
			if ((double)CutDistance < Predefine.MoseQkpfFD().CutDistanceOfGet)
			{
				throw new ArgumentException("扫码任务的CutDistance需要大于CutDistanceOfGet");
			}
			if ((double)CutDistance > num)
			{
				throw new ArgumentException("扫码位置需要在检测位置之后，请减短CutDistance");
			}
			float num2 = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfGet);
			NYZebqiLCxqIdMghX7H<TaskStepScanCode> nYZebqiLCxqIdMghX7H = new NYZebqiLCxqIdMghX7H<TaskStepScanCode>(P_1, oODdJQAmG2np1Pp7FaA.None);
			nYZebqiLCxqIdMghX7H.aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			NYZebqiLCxqIdMghX7H<TaskStepScanCode> nYZebqiLCxqIdMghX7H2 = nYZebqiLCxqIdMghX7H;
			nYZebqiLCxqIdMghX7H2.Ejuh3j9K40().dHsYkGjbGv(0f - num2);
			nYZebqiLCxqIdMghX7H2.Ejuh3j9K40().AdaptiveMode = true;
			nYZebqiLCxqIdMghX7H2.Ejuh3j9K40().CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
			nYZebqiLCxqIdMghX7H2.Ejuh3j9K40().zPPY9JKMda(_0020: true);
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().EjuLf7QxV0(DistanceForStarting);
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().CountOfCode = CountOfCode;
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().TargetCodes = TargetCodes;
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().DoTLs1Das5(Breakdown);
			vkF22g9bTi(nYZebqiLCxqIdMghX7H2);
		}
		else
		{
			NYZebqiLCxqIdMghX7H<TaskStepScanCode> nYZebqiLCxqIdMghX7H3 = new NYZebqiLCxqIdMghX7H<TaskStepScanCode>(P_1, oODdJQAmG2np1Pp7FaA.None);
			nYZebqiLCxqIdMghX7H3.aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			NYZebqiLCxqIdMghX7H<TaskStepScanCode> nYZebqiLCxqIdMghX7H4 = nYZebqiLCxqIdMghX7H3;
			nYZebqiLCxqIdMghX7H4.Ejuh3j9K40().CutDistance = CutDistance;
			nYZebqiLCxqIdMghX7H4.Ejuh3j9K40().zPPY9JKMda(_0020: true);
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().EjuLf7QxV0(DistanceForStarting);
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().CountOfCode = CountOfCode;
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().TargetCodes = TargetCodes;
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().DoTLs1Das5(Breakdown);
			vkF22g9bTi(nYZebqiLCxqIdMghX7H4);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskScanCodeOfCarry";
	}
}
