using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Paths;
using AGV.Sensor;
using AGV.Task.TaskStep;
using AtLxa8iI9fI8xvuf9Am;
using WfmIcDAvM3qwsSLkFJK;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task;

[TaskFactory(AGVType.CounterBalanced, TaskType.Unloading)]
internal class TaskPutOfCounterBalanced : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO
{
	[CompilerGenerated]
	private Path h3rXits2bE;

	[CompilerGenerated]
	private IList<Path> vfcXtVj7gV;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return h3rXits2bE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			h3rXits2bE = path;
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

	public bool AdaptivePiling
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("AdaptivePiling", _0020: false);
		}
	}

	public bool PerceptionForRack
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("PerceptionForRack", _0020: false);
		}
	}

	public bool Perception
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("Perception", _0020: false);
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

	public bool SpaceAdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("SpaceAdaptiveMode", _0020: false);
		}
	}

	public bool HeightAdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("HeightAdaptiveMode", _0020: false);
		}
	}

	public bool UnloadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("UnloadingCheck", _0020: true);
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

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().RsHJhaIeOp("PalletTypeID", -1);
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

	public float MinPilingHeightDifference
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("MinPilingHeightDifference", 0.05f);
		}
	}

	public float MinRackHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("MinRackHeight", 0.2f);
		}
	}

	public float StoragePerceptionHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StoragePerceptionHeight", float.NaN);
		}
	}

	public string AdaptiveMask
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().tFOJo6Q27Z("AdaptiveMask", "XYZT");
		}
	}

	public float RackPerceptionHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("RackPerceptionHeight", float.NaN);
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

	public bool CompletedZWhenDetached
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("CompletedZWhenDetached", _0020: false);
		}
	}

	public float RackAdaptiveOffset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("RackAdaptiveOffset", (float)Predefine.KxHeEslDxB().RackAdaptiveOffset);
		}
	}

	public float StorageAdaptiveOffset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StorageAdaptiveOffset", 0f);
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

	public bool CompletedByTimeout
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("CompletedByTimeout", Predefine.MoseQkpfFD().CompleteByTimeout);
		}
	}

	public bool NeedStackConfirm
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("NeedStackConfirm", _0020: false);
		}
	}

	public double VelocityLimitOfZ
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("VelocityLimitOfZ", Predefine.NH9eMEIqNh().UnloadingVelocityOfLiftZ);
		}
	}

	public double AdaptiveOffsetY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("AdaptiveOffsetY", 0.0);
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
		return vfcXtVj7gV;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void AJb9fM7m01(IList<Path> P_0)
	{
		vfcXtVj7gV = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double nEu96b9grc(double P_0, double P_1)
	{
		if (double.IsNaN(P_0))
		{
			return (double)ULL2yZ3Da6().OutZ + P_1;
		}
		return P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void qY69LOmyGv()
	{
		if ((double)ULL2yZ3Da6().OutZ + 0.05 >= (double)ULL2yZ3Da6().Z)
		{
			throw new ArgumentException("出叉高度(OutZ)+0.05m一定要小于入叉高度(Z)");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Qej9xf8rIM(Path P_0, double P_1, double P_2)
	{
		double num;
		Path path = TaskBase.uKE2XVNGBH(P_0, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack, out num);
		double num2 = (double)FinishDistance - num;
		if (ParkWhileMovingFork)
		{
			TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("Z", 0.0, 0.0, nEu96b9grc(P_1, P_2), 0.0);
			vkF22g9bTi(taskStepMoveFork);
		}
		TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(path, oODdJQAmG2np1Pp7FaA.None, "Z", 0.0, 0.0, nEu96b9grc(P_1, P_2), 0.0)
		{
			FinishDistance = num2
		};
		taskStepMoveForkBeforeStop.n5efQIyIZf().PreciseMode = true;
		vkF22g9bTi(taskStepMoveForkBeforeStop);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskPutOfCounterBalanced(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		P_1 = TaskBase.M3b2LdPDbX(vPV2hQrLnY(P_1, EndOffsetX, EndOffsetY), EndOffsetX, EndOffsetY);
		P_1 = hSt244Xq06(P_1);
		Path = P_1;
		AJb9fM7m01(new List<Path> { Path });
		qY69LOmyGv();
		if (AdaptivePiling)
		{
			Y8F90oZEEm(P_1);
			return;
		}
		if (PerceptionWhileLifting)
		{
			Wr19DLDGZo(P_1);
			return;
		}
		if (AdaptiveMode)
		{
			pip9hWsnC9(P_1);
			return;
		}
		if (Perception)
		{
			Rlh9W2SBgM(P_1);
			return;
		}
		if (ParkWhileMovingFork)
		{
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
		}
		TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(P_1, (oODdJQAmG2np1Pp7FaA)2, "Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0)
		{
			FinishDistance = FinishDistance
		};
		taskStepMoveForkBeforeStop.n5efQIyIZf().CompletedByTimeout = CompletedByTimeout;
		vkF22g9bTi(taskStepMoveForkBeforeStop);
		taskStepMoveForkBeforeStop.n5efQIyIZf().CutDistance = CutDistance;
		TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0);
		taskStepMoveFork.UnloadingCheck = UnloadingCheck;
		taskStepMoveFork.CompletedZWhenDetached = CompletedZWhenDetached;
		taskStepMoveFork.blBgKgfSyI(_0020: true);
		taskStepMoveFork.VelocityLimitOfZ = VelocityLimitOfZ;
		vkF22g9bTi(taskStepMoveFork);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskPutOfCounterBalanced";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Y8F90oZEEm(Path P_0)
	{
		Qej9xf8rIM(P_0, double.NaN, Predefine.KxHeEslDxB().PalletHeightDifference);
		if (AdaptiveMode)
		{
			TaskStepAdaptiveModeForPiling taskStepAdaptiveModeForPiling = new TaskStepAdaptiveModeForPiling(P_0, ULL2yZ3Da6().Z, ULL2yZ3Da6().OutZ);
			taskStepAdaptiveModeForPiling.CutDistance = CutDistance;
			taskStepAdaptiveModeForPiling.PalletTypeID = PalletTypeID;
			taskStepAdaptiveModeForPiling.GoodsHeight = ULL2yZ3Da6().OutZ + MinPilingHeightDifference;
			taskStepAdaptiveModeForPiling.UnloadingCheck = UnloadingCheck;
			taskStepAdaptiveModeForPiling.aUHhaEU3Z7(new string[1] { CompletedInformationTags.UBsJFkbXIx });
			taskStepAdaptiveModeForPiling.VelocityLimitOfZ = VelocityLimitOfZ;
			taskStepAdaptiveModeForPiling.CompletedZWhenDetached = CompletedZWhenDetached;
			taskStepAdaptiveModeForPiling.PerceptionWhileLifting = PerceptionWhileLifting;
			vkF22g9bTi(taskStepAdaptiveModeForPiling);
		}
		else
		{
			TaskStepDetectGoodsHeightWhileLifting taskStepDetectGoodsHeightWhileLifting = new TaskStepDetectGoodsHeightWhileLifting((double)ULL2yZ3Da6().Z + Predefine.KxHeEslDxB().PalletHeightDifference);
			taskStepDetectGoodsHeightWhileLifting.aUHhaEU3Z7(new string[1] { CompletedInformationTags.UBsJFkbXIx });
			TaskStepDetectGoodsHeightWhileLifting taskStepDetectGoodsHeightWhileLifting2 = taskStepDetectGoodsHeightWhileLifting;
			vkF22g9bTi(taskStepDetectGoodsHeightWhileLifting2);
			TaskStepMoveFork2 taskStepMoveFork = new TaskStepMoveFork2("Z");
			taskStepMoveFork.wFyDNFjCo5(taskStepDetectGoodsHeightWhileLifting2.LJKoqbSOKB);
			vkF22g9bTi(taskStepMoveFork);
			vkF22g9bTi(new TaskStepMove(P_0, (oODdJQAmG2np1Pp7FaA)2)
			{
				CutDistance = CutDistance
			});
			TaskStepMoveFork2 taskStepMoveFork2 = new TaskStepMoveFork2("Z");
			taskStepMoveFork2.wFyDNFjCo5(taskStepDetectGoodsHeightWhileLifting2.ul2oOUNuCG);
			taskStepMoveFork2.UnloadingCheck = UnloadingCheck;
			taskStepMoveFork2.kKGonaJkGl(_0020: true);
			taskStepMoveFork2.CompletedZWhenDetached = CompletedZWhenDetached;
			taskStepMoveFork2.VelocityLimitOfZ = VelocityLimitOfZ;
			vkF22g9bTi(taskStepMoveFork2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void mxs9rkShOu(object P_0, EventArgs P_1)
	{
		TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0);
		taskStepMoveFork.UnloadingCheck = UnloadingCheck;
		taskStepMoveFork.CompletedZWhenDetached = CompletedZWhenDetached;
		taskStepMoveFork.VelocityLimitOfZ = VelocityLimitOfZ;
		taskStepMoveFork.blBgKgfSyI(_0020: true);
		vkF22g9bTi(taskStepMoveFork);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void vbF9oKaSKL(object P_0, EventArgs P_1)
	{
		Path path = PathExtensions.bcnthmeVlp(Path, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack);
		vkF22g9bTi(new crnIXIidnVXYBAOvCBD(path, oODdJQAmG2np1Pp7FaA.None, "Z", 0.0, 0.0, nEu96b9grc(double.NaN, Predefine.KxHeEslDxB().StorageScanStartDifference), 0.0)
		{
			EfficientMode = true
		});
		vkF22g9bTi(new TaskStepDetectPelletPositionWhileLifting(PathExtensions.fNVtrjefDB(Path, CutDistance), 0f - StorageAdaptiveOffset, (double)ULL2yZ3Da6().OutZ + Predefine.KxHeEslDxB().StorageScanEndDifference, 0.0));
		vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
		float num = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfPut);
		TaskStepMove taskStepMove = new TaskStepMove(Path, (oODdJQAmG2np1Pp7FaA)2);
		taskStepMove.AdaptiveMode = true;
		taskStepMove.dHsYkGjbGv(0f - num + StorageAdaptiveOffset);
		taskStepMove.AdaptiveMask = AdaptiveMask;
		taskStepMove.CompletedByTimeout = CompletedByTimeout;
		taskStepMove.CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfPut;
		vkF22g9bTi(taskStepMove);
		TaskStepStackConfirm taskStepStackConfirm = new TaskStepStackConfirm();
		taskStepStackConfirm.qngL5sqH6o(mxs9rkShOu);
		vkF22g9bTi(taskStepStackConfirm);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Wr19DLDGZo(Path P_0)
	{
		Qej9xf8rIM(P_0, double.NaN, Predefine.KxHeEslDxB().StorageScanStartDifference);
		TaskStepDetectPelletPositionWhileLifting taskStepDetectPelletPositionWhileLifting = new TaskStepDetectPelletPositionWhileLifting(PathExtensions.fNVtrjefDB(P_0, CutDistance), 0f - StorageAdaptiveOffset, (double)ULL2yZ3Da6().OutZ + Predefine.KxHeEslDxB().StorageScanEndDifference, 0.0);
		vkF22g9bTi(taskStepDetectPelletPositionWhileLifting);
		vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
		float num = (float)((double)CutDistance - Predefine.MoseQkpfFD().CutDistanceOfPut);
		TaskStepMove taskStepMove = new TaskStepMove(P_0, (oODdJQAmG2np1Pp7FaA)2);
		taskStepMove.AdaptiveMode = true;
		taskStepMove.dHsYkGjbGv(0f - num + StorageAdaptiveOffset);
		taskStepMove.AdaptiveMask = AdaptiveMask;
		taskStepMove.CompletedByTimeout = CompletedByTimeout;
		taskStepMove.CutDistance = (float)Predefine.MoseQkpfFD().CutDistanceOfPut;
		vkF22g9bTi(taskStepMove);
		if (NeedStackConfirm)
		{
			TaskStepStackConfirm taskStepStackConfirm = new TaskStepStackConfirm();
			taskStepStackConfirm.dqTLkEfqSr(vbF9oKaSKL);
			taskStepStackConfirm.qngL5sqH6o(mxs9rkShOu);
			vkF22g9bTi(taskStepStackConfirm);
		}
		else
		{
			TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0);
			taskStepMoveFork.UnloadingCheck = UnloadingCheck;
			taskStepMoveFork.CompletedZWhenDetached = CompletedZWhenDetached;
			taskStepMoveFork.VelocityLimitOfZ = VelocityLimitOfZ;
			taskStepMoveFork.blBgKgfSyI(_0020: true);
			vkF22g9bTi(taskStepMoveFork);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void cf194a0bDN(object P_0, EventArgs P_1)
	{
		Path path = PathExtensions.bcnthmeVlp(Path, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack);
		vkF22g9bTi(new crnIXIidnVXYBAOvCBD(path, oODdJQAmG2np1Pp7FaA.None, "Z", 0.0, 0.0, nEu96b9grc(StoragePerceptionHeight, Predefine.KxHeEslDxB().StorageHeightDifference), 0.0)
		{
			EfficientMode = true
		});
		vkF22g9bTi(new TaskStepDetectForStorageWithForkAdjust(PathExtensions.fNVtrjefDB(Path, CutDistance), 0f - StorageAdaptiveOffset, nEu96b9grc(StoragePerceptionHeight, Predefine.KxHeEslDxB().StorageHeightDifference))
		{
			HeightAdaptiveMode = HeightAdaptiveMode
		});
		vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
		TaskStepMove taskStepMove = new TaskStepMove(Path, (oODdJQAmG2np1Pp7FaA)2);
		taskStepMove.AdaptiveMode = true;
		taskStepMove.dHsYkGjbGv(StorageAdaptiveOffset);
		taskStepMove.AdaptiveMask = AdaptiveMask;
		taskStepMove.CompletedByTimeout = CompletedByTimeout;
		vkF22g9bTi(taskStepMove);
		TaskStepStackConfirm taskStepStackConfirm = new TaskStepStackConfirm();
		taskStepStackConfirm.qngL5sqH6o(mxs9rkShOu);
		vkF22g9bTi(taskStepStackConfirm);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void pip9hWsnC9(Path P_0)
	{
		if (Perception)
		{
			Qej9xf8rIM(P_0, PerceptionHeight, Predefine.KxHeEslDxB().GoodsHeightDifference);
			TaskStepDetectForPut taskStepDetectForPut = new TaskStepDetectForPut(PathExtensions.fNVtrjefDB(P_0, CutDistance), 0f - StorageAdaptiveOffset)
			{
				Breakdown = true,
				PalletTypeID = PalletTypeID
			};
			vkF22g9bTi(taskStepDetectForPut);
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, nEu96b9grc(RackPerceptionHeight, Predefine.KxHeEslDxB().StorageHeightDifference), 0.0));
		}
		else
		{
			Qej9xf8rIM(P_0, StoragePerceptionHeight, Predefine.KxHeEslDxB().StorageHeightDifference);
		}
		vkF22g9bTi(new TaskStepDetectForStorageWithForkAdjust(PathExtensions.fNVtrjefDB(P_0, CutDistance), 0f - StorageAdaptiveOffset, nEu96b9grc(StoragePerceptionHeight, Predefine.KxHeEslDxB().StorageHeightDifference))
		{
			HeightAdaptiveMode = HeightAdaptiveMode
		});
		vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
		vkF22g9bTi(new TaskStepMove(P_0, (oODdJQAmG2np1Pp7FaA)2)
		{
			AdaptiveMode = true,
			AdaptiveMask = AdaptiveMask,
			AdaptiveOffsetY = (float)AdaptiveOffsetY,
			CompletedByTimeout = CompletedByTimeout
		});
		if (NeedStackConfirm)
		{
			TaskStepStackConfirm taskStepStackConfirm = new TaskStepStackConfirm();
			taskStepStackConfirm.dqTLkEfqSr(cf194a0bDN);
			taskStepStackConfirm.qngL5sqH6o(mxs9rkShOu);
			vkF22g9bTi(taskStepStackConfirm);
		}
		else
		{
			TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0);
			taskStepMoveFork.UnloadingCheck = UnloadingCheck;
			taskStepMoveFork.CompletedZWhenDetached = CompletedZWhenDetached;
			taskStepMoveFork.blBgKgfSyI(_0020: true);
			taskStepMoveFork.VelocityLimitOfZ = VelocityLimitOfZ;
			vkF22g9bTi(taskStepMoveFork);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Rlh9W2SBgM(Path P_0)
	{
		Qej9xf8rIM(P_0, PerceptionHeight, Predefine.KxHeEslDxB().GoodsHeightDifference);
		int num = PalletTypeID;
		if (num < 0)
		{
			num = 0;
		}
		TaskStepDetectForPut taskStepDetectForPut = new TaskStepDetectForPut(PathExtensions.fNVtrjefDB(P_0, CutDistance), 0.0)
		{
			Breakdown = true,
			PalletTypeID = num
		};
		vkF22g9bTi(taskStepDetectForPut);
		if (PerceptionForRack && ULL2yZ3Da6().OutZ > MinRackHeight)
		{
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, nEu96b9grc(RackPerceptionHeight, Predefine.KxHeEslDxB().RackHeightDifference), 0.0));
			TaskStepDetectRack taskStepDetectRack = new TaskStepDetectRack();
			taskStepDetectRack.Breakdown = true;
			taskStepDetectRack.z8e0Ug8dhi(RackAdaptiveOffset);
			vkF22g9bTi(taskStepDetectRack);
		}
		vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
		vkF22g9bTi(new TaskStepMove(P_0, (oODdJQAmG2np1Pp7FaA)2)
		{
			AdaptiveMode = SpaceAdaptiveMode,
			CompletedByTimeout = CompletedByTimeout
		});
		TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0);
		taskStepMoveFork.UnloadingCheck = UnloadingCheck;
		taskStepMoveFork.CompletedZWhenDetached = CompletedZWhenDetached;
		taskStepMoveFork.blBgKgfSyI(_0020: true);
		taskStepMoveFork.VelocityLimitOfZ = VelocityLimitOfZ;
		vkF22g9bTi(taskStepMoveFork);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		SwitchSencer switchSencer = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().FirstOrDefault();
		if (UnloadingCheck && switchSencer != null && switchSencer.ForkConstricted == true)
		{
			P_0 = "未放下货物";
			return false;
		}
		return LOV2JSumtu(out P_0);
	}
}
