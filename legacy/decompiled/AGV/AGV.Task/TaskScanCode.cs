using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using AGwja38Fk0KwOgEbtkg;
using CSYLATi0juwZueITlFW;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.CounterBalanced, TaskType.ScanCode, PathIsRequired = false)]
[TaskFactory(AGVType.Reach, TaskType.ScanCode, PathIsRequired = false)]
[TaskFactory(AGVType.Clamped, TaskType.ScanCode, PathIsRequired = false)]
internal class TaskScanCode : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi
{
	[CompilerGenerated]
	private Path FN1P6lgmRS;

	[CompilerGenerated]
	private IList<Path> k92PLEgMyf;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FN1P6lgmRS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			FN1P6lgmRS = fN1P6lgmRS;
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
			return Y9O2fELnNY().u6sJDNnd5F("PerceptionHeight", float.NaN);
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

	public double PalletScanStartHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("PalletScanStartHeight", double.NaN);
		}
	}

	public double PalletScanEndHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("PalletScanEndHeight", double.NaN);
		}
	}

	public bool PerceptionWhileLifting
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("PerceptionWhileLifting", _0020: false);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return k92PLEgMyf;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void GRXPBH23Us(IList<Path> P_0)
	{
		k92PLEgMyf = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double y9TPbtEF8B(double P_0, double P_1)
	{
		if (double.IsNaN(P_0))
		{
			return (double)ULL2yZ3Da6().Z + P_1;
		}
		return P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void HTgPHNobEq(Path P_0, out Path P_1, out double P_2, out double P_3, out double P_4, out double P_5)
	{
		P_1 = TaskBase.uKE2XVNGBH(P_0, StopLengthForGet, Predefine.KxHeEslDxB().TravelLengthForGet, out P_5);
		P_2 = Predefine.NH9eMEIqNh().LiftReachDistance - P_5;
		if (P_2 < 0.0)
		{
			P_2 = 0.0;
		}
		if (float.IsNaN(PerceptionHeight))
		{
			if (PerceptionWhileLifting)
			{
				P_3 = y9TPbtEF8B(PalletScanStartHeight, Predefine.KxHeEslDxB().HeightAbovePallet);
			}
			else
			{
				P_3 = (double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().PalletHeightDifference;
			}
		}
		else
		{
			P_3 = PerceptionHeight;
		}
		if (P_3 > Predefine.NH9eMEIqNh().MaxLiftZ)
		{
			throw new ArgumentException("Perception height is larger than MaxLiftZ");
		}
		P_4 = y9TPbtEF8B(PalletScanEndHeight, Predefine.KxHeEslDxB().HeightBelowPallet);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskScanCode(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		Path = P_1;
		GRXPBH23Us(new List<Path> { P_1 });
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
		else if (PerceptionWhileLifting)
		{
			HTgPHNobEq(P_1, out var path, out var num, out var num2, out var num3, out var num4);
			TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(path, oODdJQAmG2np1Pp7FaA.None, "ZY", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num2, 0.0)
			{
				FinishDistance = num
			};
			taskStepMoveForkBeforeStop.n5efQIyIZf().PreciseMode = true;
			vkF22g9bTi(taskStepMoveForkBeforeStop);
			TaskStepDetectPelletPositionWhileLifting taskStepDetectPelletPositionWhileLifting = new TaskStepDetectPelletPositionWhileLifting(PathExtensions.fNVtrjefDB(P_1, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0, num3, 0.0);
			vkF22g9bTi(taskStepDetectPelletPositionWhileLifting);
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
			if ((double)CutDistance < Predefine.MoseQkpfFD().CutDistanceOfGet)
			{
				throw new ArgumentException("扫码任务的CutDistance需要大于CutDistanceOfGet");
			}
			if ((double)CutDistance > num4)
			{
				throw new ArgumentException("扫码位置需要在检测位置之后，请减短CutDistance");
			}
			float num5 = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfGet);
			NYZebqiLCxqIdMghX7H<TaskStepScanCode> nYZebqiLCxqIdMghX7H = new NYZebqiLCxqIdMghX7H<TaskStepScanCode>(P_1, oODdJQAmG2np1Pp7FaA.None);
			nYZebqiLCxqIdMghX7H.aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			NYZebqiLCxqIdMghX7H<TaskStepScanCode> nYZebqiLCxqIdMghX7H2 = nYZebqiLCxqIdMghX7H;
			nYZebqiLCxqIdMghX7H2.Ejuh3j9K40().CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
			nYZebqiLCxqIdMghX7H2.Ejuh3j9K40().dHsYkGjbGv(0f - num5);
			nYZebqiLCxqIdMghX7H2.Ejuh3j9K40().AdaptiveMode = true;
			nYZebqiLCxqIdMghX7H2.Ejuh3j9K40().zPPY9JKMda(_0020: true);
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().EjuLf7QxV0(DistanceForStarting);
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().CountOfCode = CountOfCode;
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().TargetCodes = TargetCodes;
			nYZebqiLCxqIdMghX7H2.WgKhB8REsU().DoTLs1Das5(Breakdown);
			vkF22g9bTi(nYZebqiLCxqIdMghX7H2);
		}
		else if (AdaptiveMode)
		{
			double num6 = 0.0;
			TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop2 = new TaskStepMoveForkBeforeStop(TaskBase.uKE2XVNGBH(P_1, StopLengthForGet, Predefine.KxHeEslDxB().TravelLengthForGet, out num6), (!float.IsNaN(PerceptionHeight)) ? ((double)PerceptionHeight) : ((double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().PalletHeightDifference), oODdJQAmG2np1Pp7FaA.None, "XZYC", (double)ULL2yZ3Da6().X, 0.0, 0.0, (double)ULL2yZ3Da6().C)
			{
				FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance - num6
			};
			taskStepMoveForkBeforeStop2.n5efQIyIZf().PreciseMode = true;
			vkF22g9bTi(taskStepMoveForkBeforeStop2);
			vkF22g9bTi(new TaskStepDetectForGet(PathExtensions.fNVtrjefDB(P_1, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0)
			{
				PalletTypeID = PalletTypeID
			});
			vkF22g9bTi(new TaskStepMoveFork(ULL2yZ3Da6().Order, ULL2yZ3Da6().X, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0, ULL2yZ3Da6().C));
			if ((double)CutDistance < Predefine.MoseQkpfFD().CutDistanceOfGet)
			{
				throw new ArgumentException("扫码任务的CutDistance需要大于CutDistanceOfGet");
			}
			if ((double)CutDistance > num6)
			{
				throw new ArgumentException("扫码位置需要在检测位置之后，请减短CutDistance");
			}
			float num7 = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfGet);
			NYZebqiLCxqIdMghX7H<TaskStepScanCode> nYZebqiLCxqIdMghX7H3 = new NYZebqiLCxqIdMghX7H<TaskStepScanCode>(P_1, oODdJQAmG2np1Pp7FaA.None);
			nYZebqiLCxqIdMghX7H3.aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			NYZebqiLCxqIdMghX7H<TaskStepScanCode> nYZebqiLCxqIdMghX7H4 = nYZebqiLCxqIdMghX7H3;
			nYZebqiLCxqIdMghX7H4.Ejuh3j9K40().CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfGet;
			nYZebqiLCxqIdMghX7H4.Ejuh3j9K40().dHsYkGjbGv(0f - num7);
			nYZebqiLCxqIdMghX7H4.Ejuh3j9K40().AdaptiveMode = true;
			nYZebqiLCxqIdMghX7H4.Ejuh3j9K40().zPPY9JKMda(_0020: true);
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().EjuLf7QxV0(DistanceForStarting);
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().CountOfCode = CountOfCode;
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().TargetCodes = TargetCodes;
			nYZebqiLCxqIdMghX7H4.WgKhB8REsU().DoTLs1Das5(Breakdown);
			vkF22g9bTi(nYZebqiLCxqIdMghX7H4);
		}
		else
		{
			gBfhwC8VucwCVoZRcN7<TaskStepScanCode> gBfhwC8VucwCVoZRcN = new gBfhwC8VucwCVoZRcN7<TaskStepScanCode>(P_1, oODdJQAmG2np1Pp7FaA.None, ULL2yZ3Da6().Order, ULL2yZ3Da6().X, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0, ULL2yZ3Da6().C);
			gBfhwC8VucwCVoZRcN.aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			gBfhwC8VucwCVoZRcN7<TaskStepScanCode> gBfhwC8VucwCVoZRcN2 = gBfhwC8VucwCVoZRcN;
			gBfhwC8VucwCVoZRcN2.TaskStepMoveForkBeforeStop.FinishDistance = FinishDistance;
			gBfhwC8VucwCVoZRcN2.TaskStepMoveForkBeforeStop.n5efQIyIZf().CutDistance = CutDistance;
			gBfhwC8VucwCVoZRcN2.TaskStepMoveForkBeforeStop.n5efQIyIZf().zPPY9JKMda(_0020: true);
			gBfhwC8VucwCVoZRcN2.c43rHNtHW5().aUHhaEU3Z7(CompletedInformationTags.f5rJdQOyub);
			gBfhwC8VucwCVoZRcN2.c43rHNtHW5().EjuLf7QxV0(DistanceForStarting);
			gBfhwC8VucwCVoZRcN2.c43rHNtHW5().CountOfCode = CountOfCode;
			gBfhwC8VucwCVoZRcN2.c43rHNtHW5().TargetCodes = TargetCodes;
			gBfhwC8VucwCVoZRcN2.c43rHNtHW5().DoTLs1Das5(Breakdown);
			vkF22g9bTi(gBfhwC8VucwCVoZRcN2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskScanCode";
	}
}
