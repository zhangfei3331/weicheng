using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Geometry;
using AGV.Pallet;
using AGV.Paths;
using AGV.Task.TaskStep;
using WfmIcDAvM3qwsSLkFJK;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;
using zyHgnYiSJR2i5pIXZtp;

namespace AGV.Task;

[TaskFactory(AGVType.Clamped, TaskType.Unloading)]
internal class TaskPutOfClamp : TaskWithForkParameter, OJ7UTQAdFESyZ2y2uSi, mMeSPIAGgAdVvTNGqZO
{
	[CompilerGenerated]
	private Path zSZ5Qe4nM0;

	[CompilerGenerated]
	private IList<Path> xSv5GcFWbE;

	private TaskStepAdjustFork DAi5vBBt2S;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zSZ5Qe4nM0;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			zSZ5Qe4nM0 = path;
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

	public bool ParkWhileMovingFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("ParkWhileMovingFork", _0020: false);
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

	public bool AdaptivePiling
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("AdaptivePiling", _0020: false);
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

	public string AdjustMask
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().tFOJo6Q27Z("AdjustMask", "XYZT");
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

	public float GoodsHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("GoodsHeight", (float)Predefine.KxHeEslDxB().GoodsHeightForPiling);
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

	public float RackAdaptiveOffset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("RackAdaptiveOffset", (float)Predefine.KxHeEslDxB().RackAdaptiveOffset);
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

	public float CutDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("CutDistance", (float)Predefine.MoseQkpfFD().CutDistanceOfPut);
		}
	}

	public double OutZOffset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().SYZJ4cKr3F("OutZOffset", Predefine.MoseQkpfFD().OutZOffsetForPut);
		}
	}

	public bool UnloadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("UnloadingCheck", _0020: false);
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

	public float PerceptionHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("PerceptionHeight", float.NaN);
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

	public float StoragePerceptionHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().u6sJDNnd5F("StoragePerceptionHeight", float.NaN);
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

	public bool AdjustFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Y9O2fELnNY().mcuJgMavr8("AdjustFork", _0020: false);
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IList<Path> XNPVQTDWy54()
	{
		return xSv5GcFWbE;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void bhW53m02NG(IList<Path> P_0)
	{
		xSv5GcFWbE = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public float YVo5h8Ij6J()
	{
		return Y9O2fELnNY().u6sJDNnd5F("EndOffsetTheta", 0f);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskPutOfClamp(long P_0, Path P_1, IDictionary<string, string> P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_2);
		P_1 = TaskBase.M3b2LdPDbX(vPV2hQrLnY(P_1, EndOffsetX, EndOffsetY), EndOffsetX, EndOffsetY);
		P_1 = hSt244Xq06(P_1);
		Path = P_1;
		bhW53m02NG(new List<Path> { Path });
		if ((double)ULL2yZ3Da6().OutZ + 0.05 >= (double)ULL2yZ3Da6().Z)
		{
			throw new ArgumentException("出叉高度(OutZ)+0.05m要小于入叉高度(Z)");
		}
		int num = PalletTypeID;
		if (num < 0)
		{
			num = 0;
		}
		if (AdaptivePiling)
		{
			double num2;
			Path path = TaskBase.uKE2XVNGBH(P_1, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack, out num2);
			double num3 = Predefine.NH9eMEIqNh().LiftReachDistance - num2;
			if (ParkWhileMovingFork)
			{
				vkF22g9bTi(new TaskStepMoveFork("ZY", 0.0, ULL2yZ3Da6().Y, (double)ULL2yZ3Da6().OutZ + Predefine.KxHeEslDxB().PalletHeightDifference, 0.0, 0.0));
			}
			new TaskStepMoveForkBeforeStop(path, oODdJQAmG2np1Pp7FaA.None, "ZY", 0.0, ULL2yZ3Da6().Y, (double)ULL2yZ3Da6().OutZ + Predefine.KxHeEslDxB().PalletHeightDifference, 0.0).FinishDistance = num3;
			if (AdaptiveMode)
			{
				TaskStepAdaptiveModeForPiling taskStepAdaptiveModeForPiling = new TaskStepAdaptiveModeForPiling(P_1, ULL2yZ3Da6().Z, (double)ULL2yZ3Da6().OutZ + OutZOffset, GoodsHeight / 2f);
				taskStepAdaptiveModeForPiling.CutDistance = CutDistance;
				taskStepAdaptiveModeForPiling.PalletTypeID = PalletTypeID;
				taskStepAdaptiveModeForPiling.GoodsHeight = (double)GoodsHeight - 0.05;
				taskStepAdaptiveModeForPiling.aUHhaEU3Z7(new string[1] { CompletedInformationTags.UBsJFkbXIx });
				vkF22g9bTi(taskStepAdaptiveModeForPiling);
			}
			else
			{
				TaskStepDetectGoodsHeightWhileLifting taskStepDetectGoodsHeightWhileLifting = new TaskStepDetectGoodsHeightWhileLifting(ULL2yZ3Da6().Z, GoodsHeight / 2f);
				taskStepDetectGoodsHeightWhileLifting.aUHhaEU3Z7(new string[1] { CompletedInformationTags.UBsJFkbXIx });
				TaskStepDetectGoodsHeightWhileLifting taskStepDetectGoodsHeightWhileLifting2 = taskStepDetectGoodsHeightWhileLifting;
				vkF22g9bTi(taskStepDetectGoodsHeightWhileLifting2);
				List<PYmFpJiVRBDqNAbpKkO> list = base.Pt92gPTDCy;
				TaskStepMoveFork2 taskStepMoveFork = new TaskStepMoveFork2("Z");
				taskStepMoveFork.wFyDNFjCo5(taskStepDetectGoodsHeightWhileLifting2.LJKoqbSOKB);
				list.Add(taskStepMoveFork);
				vkF22g9bTi(new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)2)
				{
					CutDistance = CutDistance
				});
				TaskStepMoveFork2 taskStepMoveFork2 = new TaskStepMoveFork2("Z");
				taskStepMoveFork2.wFyDNFjCo5(taskStepDetectGoodsHeightWhileLifting2.ul2oOUNuCG);
				vkF22g9bTi(taskStepMoveFork2);
			}
		}
		else if (AdaptiveMode)
		{
			double num4;
			if (Perception)
			{
				f015BDg3yP(P_1, PerceptionHeight, Predefine.KxHeEslDxB().GoodsHeightDifference, out num4);
				TaskStepDetectForPut taskStepDetectForPut = new TaskStepDetectForPut(PathExtensions.fNVtrjefDB(P_1, CutDistance), 0.0)
				{
					Breakdown = true,
					PalletTypeID = PalletTypeID
				};
				vkF22g9bTi(taskStepDetectForPut);
				vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, yJn5wHu728(RackPerceptionHeight, Predefine.KxHeEslDxB().StorageHeightDifference), 0.0));
			}
			else
			{
				f015BDg3yP(P_1, StoragePerceptionHeight, Predefine.KxHeEslDxB().StorageHeightDifference, out num4);
			}
			TaskStepDetectForStorage taskStepDetectForStorage = new TaskStepDetectForStorage(PathExtensions.fNVtrjefDB(P_1, CutDistance), StorageAdaptiveOffset)
			{
				PalletTypeID = PalletTypeID
			};
			vkF22g9bTi(taskStepDetectForStorage);
			if (AdjustFork)
			{
				taskStepDetectForStorage.k1BhMnLump(ONe5jV4DEE);
				vkF22g9bTi(DAi5vBBt2S = new TaskStepAdjustFork("Y"));
			}
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
			vkF22g9bTi(new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)2)
			{
				AdaptiveMode = true,
				CompletedByTimeout = CompletedByTimeout
			});
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().OutZ, 0.0)
			{
				UnloadingCheck = UnloadingCheck
			});
		}
		else
		{
			if (Perception || (PerceptionForRack && ULL2yZ3Da6().OutZ > MinRackHeight))
			{
				f015BDg3yP(P_1, PerceptionHeight, Predefine.KxHeEslDxB().GoodsHeightDifference, out var _);
				if (Perception)
				{
					TaskStepDetectForPut taskStepDetectForPut2 = new TaskStepDetectForPut(PathExtensions.fNVtrjefDB(P_1, CutDistance), 0.0)
					{
						Breakdown = true,
						PalletTypeID = num
					};
					vkF22g9bTi(taskStepDetectForPut2);
				}
				if (YVo5h8Ij6J() != 0f)
				{
					vkF22g9bTi(new TaskStepSetAdaptiveTheta(YVo5h8Ij6J()));
				}
				if (PerceptionForRack && ULL2yZ3Da6().OutZ > MinRackHeight)
				{
					vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, (double)ULL2yZ3Da6().OutZ + Predefine.KxHeEslDxB().RackHeightDifference, 0.0));
					TaskStepDetectRack taskStepDetectRack = new TaskStepDetectRack();
					taskStepDetectRack.Breakdown = true;
					taskStepDetectRack.z8e0Ug8dhi(RackAdaptiveOffset);
					vkF22g9bTi(taskStepDetectRack);
				}
				TaskStepMoveFork taskStepMoveFork3 = new TaskStepMoveFork("Z", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0);
				vkF22g9bTi(taskStepMoveFork3);
				if (AdjustFork)
				{
					taskStepMoveFork3.k1BhMnLump(ONe5jV4DEE);
					vkF22g9bTi(DAi5vBBt2S = new TaskStepAdjustFork("Y"));
				}
				vkF22g9bTi(new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)2)
				{
					AdaptiveMode = SpaceAdaptiveMode,
					CutDistance = CutDistance,
					CompletedByTimeout = CompletedByTimeout
				});
			}
			else if (ParkWhileMovingFork)
			{
				vkF22g9bTi(new TaskStepMoveFork("ZY", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0));
				vkF22g9bTi(new TaskStepMove(P_1, (oODdJQAmG2np1Pp7FaA)2)
				{
					CutDistance = CutDistance,
					CompletedByTimeout = CompletedByTimeout
				});
			}
			else if (DoNotMove)
			{
				vkF22g9bTi(new TaskStepMoveFork("ZY", 0.0, ULL2yZ3Da6().Y, ULL2yZ3Da6().Z, 0.0));
			}
			else
			{
				TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(P_1, (oODdJQAmG2np1Pp7FaA)2, "ZY", 0.0, 0.0, ULL2yZ3Da6().Z, 0.0)
				{
					FinishDistance = Predefine.NH9eMEIqNh().LiftReachDistance
				};
				taskStepMoveForkBeforeStop.n5efQIyIZf().CutDistance = CutDistance;
				taskStepMoveForkBeforeStop.n5efQIyIZf().CompletedByTimeout = CompletedByTimeout;
				vkF22g9bTi(taskStepMoveForkBeforeStop);
			}
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, (double)ULL2yZ3Da6().OutZ + OutZOffset, 0.0, 0.0));
		}
		vkF22g9bTi(new TaskStepMoveFork("C", 0.0, 0.0, 0.0, 0.0, ULL2yZ3Da6().OutC));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string yErVQzwu9ji()
	{
		return "TaskPutOfClamp";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PsZVVQZZN6Z(out string P_0)
	{
		return LOV2JSumtu(out P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ONe5jV4DEE(object P_0, EventArgs P_1)
	{
		if (!LiftPerceptionFunction.LiftPerception.IsPerceptionResultValid())
		{
			TaskBase.U4yPe6NiYr.Debug("感知结果无效！！！");
			return;
		}
		Posture value = LiftPerceptionFunction.LiftPerception.RelativeTargetPosture.Value;
		if (TaskBase.U4yPe6NiYr.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(yErVQzwu9ji());
			stringBuilder.Append(":");
			stringBuilder.Append("Adjust Fork,");
			stringBuilder.Append(value.ToString());
			TaskBase.U4yPe6NiYr.Info(stringBuilder.ToString());
		}
		if (!SpaceAdaptiveMode && !AdaptiveMode)
		{
			DAi5vBBt2S.Y = value.Y;
			return;
		}
		Transform2D transform2D = new Transform2D(value);
		Transform2D transform2D2 = transform2D.Inverse();
		DAi5vBBt2S.Y = 0.0 - transform2D2.y;
		if (DAi5vBBt2S.Y > Predefine.NH9eMEIqNh().MaxLiftY)
		{
			DAi5vBBt2S.Y = Predefine.NH9eMEIqNh().MaxLiftY;
		}
		else if (DAi5vBBt2S.Y < Predefine.NH9eMEIqNh().MinLiftY)
		{
			DAi5vBBt2S.Y = Predefine.NH9eMEIqNh().MinLiftY;
		}
		Transform2D transform2D3 = new Transform2D(0.0, 0.0 - DAi5vBBt2S.Y, 0.0);
		LiftPerceptionFunction.LiftPerception.UpdatePostures((transform2D * transform2D3).ToPosture(), "XYT");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void f015BDg3yP(Path P_0, double P_1, double P_2, out double P_3)
	{
		Path path = TaskBase.uKE2XVNGBH(P_0, StopLengthForRack, Predefine.KxHeEslDxB().TravelLengthForRack, out P_3);
		double num = Predefine.NH9eMEIqNh().LiftReachDistance - P_3;
		if (ParkWhileMovingFork)
		{
			vkF22g9bTi(new TaskStepMoveFork("Z", 0.0, 0.0, yJn5wHu728(P_1, P_2), 0.0));
		}
		TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(path, oODdJQAmG2np1Pp7FaA.None, "Z", 0.0, 0.0, yJn5wHu728(P_1, P_2), 0.0)
		{
			FinishDistance = num
		};
		taskStepMoveForkBeforeStop.n5efQIyIZf().PreciseMode = true;
		vkF22g9bTi(taskStepMoveForkBeforeStop);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double yJn5wHu728(double P_0, double P_1)
	{
		if (double.IsNaN(P_0))
		{
			return (double)ULL2yZ3Da6().OutZ + P_1;
		}
		return P_0;
	}
}
