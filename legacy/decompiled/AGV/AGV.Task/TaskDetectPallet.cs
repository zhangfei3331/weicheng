using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Task.TaskStep;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.CounterBalanced, TaskType.DetectPallet)]
[TaskFactory(AGVType.Carry, TaskType.DetectPallet)]
[TaskFactory(AGVType.Reach, TaskType.DetectPallet)]
internal class TaskDetectPallet : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi
{
	[CompilerGenerated]
	private Path i7R9NNDdSN;

	[CompilerGenerated]
	private IList<Path> QpM9RPJ1J3;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return i7R9NNDdSN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			i7R9NNDdSN = path;
		}
	}

	public bool DetectingSpaceEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DetectingSpaceEnable", _0020: false);
		}
	}

	public bool DetectingRackEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DetectingRackEnable", _0020: false);
		}
	}

	public bool DetectingStorageEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DetectingStorageEnable", _0020: false);
		}
	}

	public bool DetectingPalletEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DetectingPalletEnable", _0020: false);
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

	public double StopLengthForGet
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StopLengthForGet", (float)Predefine.KxHeEslDxB().StopLengthForGet);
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

	public bool DetectingPalletByTouchingGoods
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("DetectingPalletByTouchingGoods", _0020: false);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return QpM9RPJ1J3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void vWsPdENhs9(IList<Path> P_0)
	{
		QpM9RPJ1J3 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskDetectPallet(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		Path = P_1;
		vWsPdENhs9(new List<Path> { P_1 });
		if (DetectingPalletByTouchingGoods)
		{
			TaskStepMove taskStepMove = new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)1);
			taskStepMove.aUHhaEU3Z7(new string[1] { CompletedInformationTags.TARJcbcFA6 });
			vkF22g9bTi(taskStepMove);
		}
		else if (DetectingSpaceEnable)
		{
			double num;
			Path path = TaskBase.uKE2XVNGBH(P_1, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack, out num);
			_ = ULL2yZ3Da6().Z;
			_ = Predefine.KxHeEslDxB().GoodsHeightDifference;
			vkF22g9bTi(new TaskStepMoveForkBeforeStop(path, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, ULL2yZ3Da6().P)
			{
				FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance - num
			});
			int num2 = PalletTypeID;
			if (num2 < 0)
			{
				num2 = 0;
			}
			TaskStepDetectForPut taskStepDetectForPut = new TaskStepDetectForPut(PathExtensions.RPxtoUCIIy(P_1, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0);
			taskStepDetectForPut.PalletTypeID = num2;
			taskStepDetectForPut.aUHhaEU3Z7(new string[1] { CompletedInformationTags.NXiJv49LlY });
			vkF22g9bTi(taskStepDetectForPut);
		}
		else if (DetectingPalletEnable)
		{
			double num3;
			Path path2 = TaskBase.uKE2XVNGBH(P_1, StopLengthForGet, Predefine.KxHeEslDxB().TravelLengthForGet, out num3);
			double num4 = (double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().PalletHeightDifference;
			vkF22g9bTi(new TaskStepMoveForkBeforeStop(path2, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num4, ULL2yZ3Da6().P)
			{
				FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance - num3
			});
			TaskStepDetectPelletType taskStepDetectPelletType = new TaskStepDetectPelletType();
			taskStepDetectPelletType.IIErJCXoQf(_0020: true);
			taskStepDetectPelletType.plEr9MfJJ3(PalletTypeID);
			taskStepDetectPelletType.aUHhaEU3Z7(new string[1] { CompletedInformationTags.qrXJMyieaJ });
			vkF22g9bTi(taskStepDetectPelletType);
		}
		else if (DetectingRackEnable)
		{
			double num5;
			Path path3 = TaskBase.uKE2XVNGBH(P_1, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack, out num5);
			double num6 = (double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().RackHeightDifference;
			vkF22g9bTi(new TaskStepMoveForkBeforeStop(path3, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num6, ULL2yZ3Da6().P)
			{
				FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance - num5
			});
			TaskStepDetectRackExist taskStepDetectRackExist = new TaskStepDetectRackExist();
			taskStepDetectRackExist.aUHhaEU3Z7(new string[2]
			{
				CompletedInformationTags.v0uJsNQsAf,
				CompletedInformationTags.UHeJ1ej16Z
			});
			vkF22g9bTi(taskStepDetectRackExist);
		}
		else if (DetectingStorageEnable)
		{
			double num7;
			Path path4 = TaskBase.uKE2XVNGBH(P_1, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack, out num7);
			double num8 = (double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().StorageHeightDifference;
			vkF22g9bTi(new TaskStepMoveForkBeforeStop(path4, oODdJQAmG2np1Pp7FaA.None, "ZYX", Predefine.NH9eMEIqNh().DefaultLiftX, ULL2yZ3Da6().Y, num8, ULL2yZ3Da6().P)
			{
				FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance - num7
			});
			TaskStepDetectPelletType taskStepDetectPelletType = new TaskStepDetectPelletType();
			taskStepDetectPelletType.IIErJCXoQf(_0020: true);
			taskStepDetectPelletType.plEr9MfJJ3(PalletTypeID);
			taskStepDetectPelletType.aUHhaEU3Z7(new string[2]
			{
				CompletedInformationTags.ooxJCL3CcA,
				CompletedInformationTags.qysJu14AEL
			});
			vkF22g9bTi(taskStepDetectPelletType);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskDetectPallet";
	}
}
