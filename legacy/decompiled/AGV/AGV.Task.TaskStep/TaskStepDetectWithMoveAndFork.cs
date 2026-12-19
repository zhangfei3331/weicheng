using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Geometry;
using AGV.Pallet;
using AGV.Paths;
using hNVhfoNY7cpAMwaF6Si;
using oCR6ObAQkfVJeID9Whq;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectWithMoveAndFork : TaskStepBase
{
	private Path Boo0K5H7sN;

	private Path jcH0VaifiY;

	private string E340SRwfb5;

	private double i0D0FCROpm;

	private double i0k0nStA8e;

	private double NEm079bJOK;

	private double Vby0ZP8RqI;

	private double vF50ddD5xV;

	private TaskStepDetectForGet Ecj0IdpI7y;

	private TaskStepBase uEU0zd3YcE;

	private TaskStepAdjustFork WPTrTem2XU;

	[CompilerGenerated]
	private int vObrUEZhTB;

	[CompilerGenerated]
	private double nLFrAcC9y9;

	[CompilerGenerated]
	private bool mjAr8YuKix;

	[CompilerGenerated]
	private bool NtAriq09a7;

	[CompilerGenerated]
	private bool roDrt32BEW;

	[CompilerGenerated]
	private bool e3BrNtghXw;

	private bool HXDrRK2S4X;

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return vObrUEZhTB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			vObrUEZhTB = num;
		}
	}

	public double FinishDistance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return nLFrAcC9y9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			nLFrAcC9y9 = num;
		}
	}

	public bool HeightAdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mjAr8YuKix;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			mjAr8YuKix = flag;
		}
	}

	public bool ParkWhileMovingFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return NtAriq09a7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			NtAriq09a7 = ntAriq09a;
		}
	}

	public bool AdjustFork
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return roDrt32BEW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			roDrt32BEW = flag;
		}
	}

	public bool AdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return e3BrNtghXw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			e3BrNtghXw = flag;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectWithMoveAndFork";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectWithMoveAndFork(Path P_0, Path P_1, string P_2, double P_3, double P_4, double P_5, double P_6, double P_7 = double.NaN)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		HXDrRK2S4X = true;
		base._002Ector();
		Boo0K5H7sN = P_0;
		jcH0VaifiY = P_1;
		E340SRwfb5 = P_2;
		i0D0FCROpm = P_3;
		i0k0nStA8e = P_4;
		NEm079bJOK = P_5;
		Vby0ZP8RqI = P_6;
		vF50ddD5xV = P_7;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		if (mUN0fE3PfD() < Predefine.KxHeEslDxB().SkipPerceptionLength)
		{
			HXDrRK2S4X = false;
			return;
		}
		HXDrRK2S4X = true;
		if (ParkWhileMovingFork)
		{
			TaskStepMoveForkWithMove taskStepMoveForkWithMove = new TaskStepMoveForkWithMove(jcH0VaifiY, oODdJQAmG2np1Pp7FaA.None, E340SRwfb5, i0D0FCROpm, i0k0nStA8e, NEm079bJOK, Vby0ZP8RqI, vF50ddD5xV);
			taskStepMoveForkWithMove.uIJW3FHeeJ(true);
			TaskStepMoveForkWithMove taskStepMoveForkWithMove2 = taskStepMoveForkWithMove;
			taskStepMoveForkWithMove2.qe1WbjIhkR().PreciseMode = true;
			uEU0zd3YcE = taskStepMoveForkWithMove2;
		}
		else
		{
			TaskStepMoveForkBeforeStop taskStepMoveForkBeforeStop = new TaskStepMoveForkBeforeStop(jcH0VaifiY, oODdJQAmG2np1Pp7FaA.None, E340SRwfb5, i0D0FCROpm, i0k0nStA8e, NEm079bJOK, Vby0ZP8RqI, vF50ddD5xV)
			{
				FinishDistance = FinishDistance
			};
			taskStepMoveForkBeforeStop.n5efQIyIZf().PreciseMode = true;
			uEU0zd3YcE = taskStepMoveForkBeforeStop;
		}
		Ecj0IdpI7y = new TaskStepDetectForGetWithForkAdjust(PathExtensions.fNVtrjefDB(Boo0K5H7sN, Predefine.MoseQkpfFD().CutDistanceOfGet), 0.0, NEm079bJOK)
		{
			HeightAdaptiveMode = HeightAdaptiveMode,
			PalletTypeID = PalletTypeID
		};
		if (AdjustFork)
		{
			WPTrTem2XU = new TaskStepAdjustFork("Y");
			Ecj0IdpI7y.k1BhMnLump(US10a5wFfg);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		if (HXDrRK2S4X)
		{
			if (uEU0zd3YcE.aYeVVnH1LAd() != TaskStatus.Completed)
			{
				uEU0zd3YcE.s1MVV62bqXN();
			}
			else if (Ecj0IdpI7y.aYeVVnH1LAd() != TaskStatus.Completed)
			{
				Ecj0IdpI7y.s1MVV62bqXN();
			}
			else if (AdjustFork && WPTrTem2XU.aYeVVnH1LAd() != TaskStatus.Completed)
			{
				WPTrTem2XU.s1MVV62bqXN();
			}
			else
			{
				UHShoAX75m();
			}
		}
		else
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		Ecj0IdpI7y.FePVVrEPgoo();
		uEU0zd3YcE.FePVVrEPgoo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double mUN0fE3PfD()
	{
		return App.AGV.kpDb49tlZJ().ArmPosture.GetPosition().DistanceFrom(Boo0K5H7sN.PathSegments.Last().GetPoint());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void US10a5wFfg(object P_0, EventArgs P_1)
	{
		if (!LiftPerceptionFunction.LiftPerception.IsPerceptionResultValid())
		{
			TaskStepBase.JsGhcje9vS.Debug("感知结果无效！！！");
			return;
		}
		Posture value = LiftPerceptionFunction.LiftPerception.RelativeTargetPosture.Value;
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Adjust Fork,");
			stringBuilder.Append(value.ToString());
			TaskStepBase.JsGhcje9vS.Info(stringBuilder.ToString());
		}
		if (!AdaptiveMode)
		{
			WPTrTem2XU.Y = value.Y;
			return;
		}
		Transform2D transform2D = new Transform2D(value);
		Transform2D transform2D2 = transform2D.Inverse();
		WPTrTem2XU.Y = 0.0 - transform2D2.y;
		if (WPTrTem2XU.Y > Predefine.NH9eMEIqNh().MaxLiftY)
		{
			WPTrTem2XU.Y = Predefine.NH9eMEIqNh().MaxLiftY;
		}
		else if (WPTrTem2XU.Y < Predefine.NH9eMEIqNh().MinLiftY)
		{
			WPTrTem2XU.Y = Predefine.NH9eMEIqNh().MinLiftY;
		}
		Transform2D transform2D3 = new Transform2D(0.0, 0.0 - WPTrTem2XU.Y, 0.0);
		LiftPerceptionFunction.LiftPerception.UpdatePostures((transform2D * transform2D3).ToPosture(), "XYT");
	}
}
