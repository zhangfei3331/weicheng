using System;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectForStorageWithForkAdjust : TaskStepDetectForStorage
{
	[CompilerGenerated]
	private double S9cxc7qFJ5;

	private DateTime iCsxK7AmMu;

	[CompilerGenerated]
	private double jNHxVfRlJU;

	[CompilerGenerated]
	private bool z2CxSreYNu;

	private bool nI7xFb9pAv;

	[CompilerGenerated]
	private double zdhxnbtACf;

	private TaskStepMoveFork zZTx7OPovm;

	public bool HeightAdaptiveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return z2CxSreYNu;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			z2CxSreYNu = flag;
		}
	}

	public double Z
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zdhxnbtACf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zdhxnbtACf = num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double zdJxmp1e4E()
	{
		return S9cxc7qFJ5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void VEGxQloTZ2(double P_0)
	{
		S9cxc7qFJ5 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double iXLxvHksq7()
	{
		return jNHxVfRlJU;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void NSsxML5nr1(double P_0)
	{
		jNHxVfRlJU = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectForStorageWithForkAdjust(Posture P_0, double P_1, double P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(P_0, P_1);
		Z = P_2;
		NSsxML5nr1(0.03);
		HeightAdaptiveMode = true;
		VEGxQloTZ2(3.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void tJVVVym4Zwj()
	{
		base.tJVVVym4Zwj();
		if (zZTx7OPovm != null)
		{
			zZTx7OPovm.FePVVrEPgoo();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		vxvxpfXFPH();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void vxvxpfXFPH()
	{
		if (!HeightAdaptiveMode)
		{
			return;
		}
		if (aYeVVnH1LAd() == TaskStatus.Completed)
		{
			if (zZTx7OPovm != null)
			{
				zZTx7OPovm.cmwVVF4xjk0(_0020: true);
				zZTx7OPovm.s1MVV62bqXN();
			}
			return;
		}
		if (zZTx7OPovm == null || zZTx7OPovm.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			iCsxK7AmMu = DateTime.Now;
			nI7xFb9pAv = !nI7xFb9pAv;
			zZTx7OPovm = new TaskStepMoveFork("Z", 0.0, 0.0, Z + (nI7xFb9pAv ? iXLxvHksq7() : 0.0), 0.0);
		}
		if ((DateTime.Now - iCsxK7AmMu).TotalSeconds > zdJxmp1e4E())
		{
			zZTx7OPovm.s1MVV62bqXN();
		}
	}
}
