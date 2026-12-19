using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.ErrorCode;
using AGV.Paths;
using E1N81s8xaPX9sf2Il14;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;
using zyHgnYiSJR2i5pIXZtp;

namespace AGV.Task.TaskStep;

internal class TaskStepAdaptiveModeForPiling : TaskStepBase
{
	[CompilerGenerated]
	private double DE1xXj0B8C;

	private cUSJx88LZ8jlofXsRkM aoRx65SXC3;

	private TaskStepDetectGoodsHeightWhileLifting oPuxLhsLoU;

	protected List<TaskStepBase> Nvxxxf0jci;

	[CompilerGenerated]
	private Path vSLx0oMpHU;

	[CompilerGenerated]
	private int EXexr7ov6R;

	[CompilerGenerated]
	private bool JysxoS0pdK;

	[CompilerGenerated]
	private bool b8rxDCvLgc;

	[CompilerGenerated]
	private double EVax4aRnIv;

	[CompilerGenerated]
	private double pN6xhHADnY;

	[CompilerGenerated]
	private float Lr3xWYup0E;

	[CompilerGenerated]
	private bool XPHxYMSLnT;

	private double wmJxgNthd3;

	private int AQZxffaBeD;

	[CompilerGenerated]
	private double oQhxa9juKw;

	public double GoodsHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DE1xXj0B8C;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DE1xXj0B8C = dE1xXj0B8C;
		}
	}

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return vSLx0oMpHU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			vSLx0oMpHU = path;
		}
	}

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return EXexr7ov6R;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			EXexr7ov6R = eXexr7ov6R;
		}
	}

	public bool UnloadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JysxoS0pdK;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JysxoS0pdK = jysxoS0pdK;
		}
	}

	public bool CompletedZWhenDetached
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return b8rxDCvLgc;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			b8rxDCvLgc = flag;
		}
	}

	public double Z
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return EVax4aRnIv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			EVax4aRnIv = eVax4aRnIv;
		}
	}

	public double OutZ
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return pN6xhHADnY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			pN6xhHADnY = num;
		}
	}

	public float CutDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Lr3xWYup0E;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Lr3xWYup0E = lr3xWYup0E;
		}
	}

	public bool PerceptionWhileLifting
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return XPHxYMSLnT;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			XPHxYMSLnT = xPHxYMSLnT;
		}
	}

	public double VelocityLimitOfZ
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return oQhxa9juKw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		internal set
		{
			oQhxa9juKw = num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepAdaptiveModeForPiling(Path P_0, double P_1, double P_2, double P_3 = 0.0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		Nvxxxf0jci = new List<TaskStepBase>();
		AQZxffaBeD = -1;
		oQhxa9juKw = 0.6;
		base._002Ector();
		wmJxgNthd3 = P_3;
		Path = P_0;
		Z = P_1;
		GoodsHeight = 0.1;
		OutZ = P_2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if (LugxJBHBNY() == null)
		{
			UHShoAX75m();
			return;
		}
		LugxJBHBNY().s1MVV62bqXN();
		if (LugxJBHBNY().aYeVVnH1LAd() != TaskStatus.Completed)
		{
			return;
		}
		if (LugxJBHBNY() == oPuxLhsLoU)
		{
			if (oPuxLhsLoU.ul2oOUNuCG() < GoodsHeight)
			{
				TaskStepBase.JsGhcje9vS.Debug("TaskStepDetectGoodHeight.GetOutZ() :" + oPuxLhsLoU.ul2oOUNuCG());
				TaskStepBase.JsGhcje9vS.Debug("GoodsHeight :" + GoodsHeight);
				if (aoRx65SXC3.xtuVVidcMZa())
				{
					BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(AGV.ErrorCode.ErrorCode.PerceptionHeightLow, Emergency.Unrecoverable));
				}
				else
				{
					Nvxxxf0jci.Add(new TaskStepMove(Path, (oODdJQAmG2np1Pp7FaA)2)
					{
						AdaptiveMode = true,
						CutDistance = CutDistance
					});
					List<TaskStepBase> nvxxxf0jci = Nvxxxf0jci;
					TaskStepMoveFork taskStepMoveFork = new TaskStepMoveFork("Z", 0.0, 0.0, OutZ, 0.0, 0.0);
					taskStepMoveFork.UnloadingCheck = UnloadingCheck;
					taskStepMoveFork.blBgKgfSyI(_0020: true);
					taskStepMoveFork.VelocityLimitOfZ = VelocityLimitOfZ;
					taskStepMoveFork.CompletedZWhenDetached = CompletedZWhenDetached;
					nvxxxf0jci.Add(taskStepMoveFork);
				}
			}
			else if (!aoRx65SXC3.xtuVVidcMZa())
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(AGV.ErrorCode.ErrorCode.NoCardDetected, Emergency.Unrecoverable));
			}
			else
			{
				List<TaskStepBase> nvxxxf0jci2 = Nvxxxf0jci;
				TaskStepMoveFork2 taskStepMoveFork2 = new TaskStepMoveFork2("Z");
				taskStepMoveFork2.wFyDNFjCo5(oPuxLhsLoU.LJKoqbSOKB);
				nvxxxf0jci2.Add(taskStepMoveFork2);
				Nvxxxf0jci.Add(new TaskStepMove(Path, (oODdJQAmG2np1Pp7FaA)2)
				{
					AdaptiveMode = true,
					CutDistance = CutDistance
				});
				List<TaskStepBase> nvxxxf0jci3 = Nvxxxf0jci;
				TaskStepMoveFork2 taskStepMoveFork3 = new TaskStepMoveFork2("Z");
				taskStepMoveFork3.wFyDNFjCo5(oPuxLhsLoU.ul2oOUNuCG);
				taskStepMoveFork3.UnloadingCheck = UnloadingCheck;
				taskStepMoveFork3.kKGonaJkGl(_0020: true);
				taskStepMoveFork3.CompletedZWhenDetached = CompletedZWhenDetached;
				taskStepMoveFork3.VelocityLimitOfZ = VelocityLimitOfZ;
				nvxxxf0jci3.Add(taskStepMoveFork3);
			}
		}
		AQZxffaBeD++;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepAdaptiveModeForPiling";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		if (LugxJBHBNY() == null)
		{
			Nvxxxf0jci.Clear();
			if (PerceptionWhileLifting)
			{
				Nvxxxf0jci.Add(new TaskStepMoveFork("Z", 0.0, 0.0, OutZ + Predefine.KxHeEslDxB().HeightAbovePallet, 0.0));
				TaskStepDetectPelletPositionWhileLifting taskStepDetectPelletPositionWhileLifting = new TaskStepDetectPelletPositionWhileLifting(PathExtensions.fNVtrjefDB(Path, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0, OutZ, 0.0);
				taskStepDetectPelletPositionWhileLifting.xBXoAVYkNM(_0020: true);
				TaskStepDetectPelletPositionWhileLifting taskStepDetectPelletPositionWhileLifting2 = taskStepDetectPelletPositionWhileLifting;
				taskStepDetectPelletPositionWhileLifting2.EwXrIJGGx3(Predefine.KxHeEslDxB().ForkVelocityWhilePerception);
				aoRx65SXC3 = taskStepDetectPelletPositionWhileLifting2;
			}
			else
			{
				Nvxxxf0jci.Add(new TaskStepMoveFork("Z", 0.0, 0.0, OutZ + Predefine.KxHeEslDxB().PalletHeightDifference, 0.0));
				TaskStepDetectForStorage taskStepDetectForStorage = new TaskStepDetectForStorage(PathExtensions.fNVtrjefDB(Path, CutDistance), 0.0);
				taskStepDetectForStorage.PalletTypeID = PalletTypeID;
				taskStepDetectForStorage.IO24AIJYgA(_0020: true);
				aoRx65SXC3 = taskStepDetectForStorage;
			}
			Nvxxxf0jci.Add(aoRx65SXC3);
			TaskStepDetectGoodsHeightWhileLifting taskStepDetectGoodsHeightWhileLifting = new TaskStepDetectGoodsHeightWhileLifting(Z + Predefine.KxHeEslDxB().PalletHeightDifference, wmJxgNthd3);
			taskStepDetectGoodsHeightWhileLifting.aUHhaEU3Z7(new string[1] { CompletedInformationTags.UBsJFkbXIx });
			oPuxLhsLoU = taskStepDetectGoodsHeightWhileLifting;
			oPuxLhsLoU.kpNo5Fwq6v(Predefine.KxHeEslDxB().ForkVelocityWhilePerception);
			Nvxxxf0jci.Add(oPuxLhsLoU);
			AQZxffaBeD = 0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	protected PYmFpJiVRBDqNAbpKkO LugxJBHBNY()
	{
		int aQZxffaBeD = AQZxffaBeD;
		if (aQZxffaBeD >= 0 && aQZxffaBeD < Nvxxxf0jci.Count)
		{
			return Nvxxxf0jci[aQZxffaBeD];
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		if (LugxJBHBNY() != null)
		{
			LugxJBHBNY().FePVVrEPgoo();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		IEnumerable<KeyValuePair<string, string>> enumerable = Enumerable.Empty<KeyValuePair<string, string>>();
		foreach (TaskStepBase item in Nvxxxf0jci)
		{
			enumerable = item.cQ0VV717J8W().Union(enumerable);
		}
		return enumerable;
	}
}
