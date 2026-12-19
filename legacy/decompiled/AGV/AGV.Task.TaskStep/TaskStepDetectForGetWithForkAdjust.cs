using System;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectForGetWithForkAdjust : TaskStepDetectForGet
{
	[CompilerGenerated]
	private double O2v0lNWms3;

	private DateTime SkZ05Nw6ln;

	[CompilerGenerated]
	private double Qam0JaRM4M;

	[CompilerGenerated]
	private bool FWx02Sp8k7;

	private bool SWa0PSBSbo;

	[CompilerGenerated]
	private double C4O09D6NR1;

	private TaskStepMoveFork ock0XuoM4o;

	public bool HeightAdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FWx02Sp8k7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FWx02Sp8k7 = fWx02Sp8k;
		}
	}

	public double Z
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return C4O09D6NR1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			C4O09D6NR1 = c4O09D6NR;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double f890bFIY3T()
	{
		return O2v0lNWms3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void bQP0HVq6YG(double P_0)
	{
		O2v0lNWms3 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double LXg0BA0iU9()
	{
		return Qam0JaRM4M;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void oSN0wokukA(double P_0)
	{
		Qam0JaRM4M = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectForGetWithForkAdjust(Posture P_0, double P_1, double P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_1);
		Z = P_2;
		oSN0wokukA(0.03);
		HeightAdaptiveMode = true;
		bQP0HVq6YG(4.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		if (ock0XuoM4o != null)
		{
			ock0XuoM4o.FePVVrEPgoo();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		H660e7cnHD();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void H660e7cnHD()
	{
		if (!HeightAdaptiveMode)
		{
			return;
		}
		if (aYeVVnH1LAd() == TaskStatus.Completed)
		{
			if (ock0XuoM4o != null)
			{
				ock0XuoM4o.cmwVVF4xjk0(_0020: true);
				ock0XuoM4o.s1MVV62bqXN();
			}
			return;
		}
		if (ock0XuoM4o == null || ock0XuoM4o.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			SkZ05Nw6ln = DateTime.Now;
			SWa0PSBSbo = !SWa0PSBSbo;
			ock0XuoM4o = new TaskStepMoveFork("Z", 0.0, 0.0, Z + (SWa0PSBSbo ? LXg0BA0iU9() : 0.0), 0.0);
		}
		if ((DateTime.Now - SkZ05Nw6ln).TotalSeconds > f890bFIY3T())
		{
			ock0XuoM4o.s1MVV62bqXN();
		}
	}
}
