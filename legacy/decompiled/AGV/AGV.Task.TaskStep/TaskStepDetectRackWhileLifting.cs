using System.Runtime.CompilerServices;
using AGV.Pallet;
using hNVhfoNY7cpAMwaF6Si;
using zTnRymUhupQ5BX0pfFG;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectRackWhileLifting : TaskStepForNotMoveBase
{
	private tTiWrnU4hD61SkyNiYD WhfoD19hQF;

	private double wy1o4O2bra;

	private double MO2ohJVkib;

	private double QGyoWKJTAm;

	private float fmvoYxCCVm;

	private double nSdogjfLby;

	private double G3doftO4hQ;

	private bool? zbRoaZ2M6d;

	private TaskStepMoveFork uamopnddwA;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectRackWhileLifting(double P_0, float P_1, double P_2 = double.NaN)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		wy1o4O2bra = double.NaN;
		MO2ohJVkib = double.NaN;
		QGyoWKJTAm = double.NaN;
		base._002Ector();
		nSdogjfLby = P_0;
		if (double.IsNaN(P_2))
		{
			G3doftO4hQ = P_0;
		}
		else
		{
			G3doftO4hQ = P_2;
		}
		fmvoYxCCVm = P_1;
		WhfoD19hQF = LiftPerceptionFunction.LiftPerception;
		uamopnddwA = new TaskStepMoveFork("Z", 0.0, 0.0, P_0, 0.0)
		{
			VelocityLimitOfZ = Predefine.KxHeEslDxB().ForkVelocityWhilePerception
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectRackWhileLifting";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		uamopnddwA.FePVVrEPgoo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		float num = (float)App.AGV.kpDb49tlZJ().LiftHeight + fmvoYxCCVm;
		zbRoaZ2M6d = WhfoD19hQF.o12VQZWAfOo(num, out var qGyoWKJTAm, out var num2, out var mO2ohJVkib, out var _);
		if (zbRoaZ2M6d == true)
		{
			uamopnddwA.cmwVVF4xjk0(_0020: true);
			QGyoWKJTAm = qGyoWKJTAm;
			wy1o4O2bra = num2;
			MO2ohJVkib = mO2ohJVkib;
		}
		uamopnddwA.s1MVV62bqXN();
		if (uamopnddwA.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		zbRoaZ2M6d = null;
		wy1o4O2bra = double.NaN;
		MO2ohJVkib = double.NaN;
		WhfoD19hQF.Reset();
		WhfoD19hQF.xLGVQ2lgtc8(G3doftO4hQ);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double ONLorOpbTX()
	{
		if (double.IsNaN(MO2ohJVkib))
		{
			return G3doftO4hQ;
		}
		return MO2ohJVkib;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double otVooK47pS()
	{
		return wy1o4O2bra;
	}
}
