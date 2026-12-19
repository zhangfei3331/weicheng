using System;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.Pallet;
using E1N81s8xaPX9sf2Il14;
using Oh0gD0Uf99aA4RNLRnE;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectPelletPositionWhileLifting : cUSJx88LZ8jlofXsRkM
{
	private G9Kxl5UgoGnvT00xyGo Y9AoiXIcdM;

	private double Ok4otMbrHn;

	private double bMloNPXirW;

	private double tiioRXHKOP;

	private double yUooeJoCvq;

	private double MYcoburCp8;

	private bool? WC1oHOxnk2;

	private TaskStepMoveFork t9SojoNTWY;

	private double T2SoBEFY0j;

	private Posture d8HowvT1Ch;

	private double pBHoyWsham;

	[CompilerGenerated]
	private bool R37o3hH6kl;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool TsboUdDMS6()
	{
		return R37o3hH6kl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void xBXoAVYkNM(bool P_0)
	{
		R37o3hH6kl = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectPelletPositionWhileLifting(Posture P_0, double P_1, double P_2, double P_3 = double.NaN)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		Ok4otMbrHn = double.NaN;
		bMloNPXirW = double.NaN;
		tiioRXHKOP = double.NaN;
		yUooeJoCvq = double.NaN;
		T2SoBEFY0j = 1.0;
		base._002Ector();
		d8HowvT1Ch = P_0;
		pBHoyWsham = P_1;
		MYcoburCp8 = P_2;
		yUooeJoCvq = P_3;
		Y9AoiXIcdM = LiftPerceptionFunction.LiftPerception;
		t9SojoNTWY = new TaskStepMoveFork("Z", 0.0, 0.0, P_2, 0.0)
		{
			VelocityLimitOfZ = Predefine.KxHeEslDxB().ForkVelocityWhilePerception
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void EwXrIJGGx3(double P_0)
	{
		T2SoBEFY0j = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectPelletPositionWhileLifting";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public override bool xtuVVidcMZa()
	{
		return WC1oHOxnk2 == true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		WC1oHOxnk2 = Y9AoiXIcdM.vyYVQMXBwnG(out var num, out var num2, out var num3, out var num4);
		if (WC1oHOxnk2 == false && !TsboUdDMS6())
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748775, Emergency.Unrecoverable));
		}
		else if (WC1oHOxnk2 == true)
		{
			if (!double.IsNaN(num2) && Math.Abs(num2) > Predefine.KxHeEslDxB().ToleranceOfY)
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748780, Emergency.Unrecoverable));
			}
			else if (!double.IsNaN(num4) && Math.Abs(num4) > Predefine.KxHeEslDxB().ToleranceOfTheta)
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748779, Emergency.Unrecoverable));
			}
			else
			{
				t9SojoNTWY.cmwVVF4xjk0(_0020: true);
				Ok4otMbrHn = num2;
				bMloNPXirW = num3;
				tiioRXHKOP = num;
			}
		}
		t9SojoNTWY.s1MVV62bqXN();
		if (t9SojoNTWY.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool pb7VVKybbEi()
	{
		if (WC1oHOxnk2 != true && !TsboUdDMS6())
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748775, Emergency.Unrecoverable));
			return false;
		}
		return base.pb7VVKybbEi();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		WC1oHOxnk2 = null;
		Ok4otMbrHn = double.NaN;
		bMloNPXirW = double.NaN;
		Y9AoiXIcdM.Reset();
		Y9AoiXIcdM.JY9VQ07awXV(d8HowvT1Ch, pBHoyWsham, MYcoburCp8);
		t9SojoNTWY = new TaskStepMoveFork("Z", 0.0, 0.0, MYcoburCp8, 0.0)
		{
			VelocityLimitOfZ = Math.Min(Predefine.KxHeEslDxB().ForkVelocityWhilePerception, T2SoBEFY0j)
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double yPhrzTlp12()
	{
		double result;
		if (double.IsNaN(yUooeJoCvq))
		{
			result = bMloNPXirW;
		}
		else
		{
			result = bMloNPXirW + Math.Sin(yUooeJoCvq) * (Predefine.MoseQkpfFD().LaserX - tiioRXHKOP + 0.4);
			TaskStepBase.JsGhcje9vS.Debug("GetTargetZ: P:" + Math.Sin(yUooeJoCvq) + " Z:" + bMloNPXirW + "X:" + (Predefine.MoseQkpfFD().LaserX - tiioRXHKOP));
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double NcGoTv2MB1()
	{
		return Ok4otMbrHn;
	}
}
