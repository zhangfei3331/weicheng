using System;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Breakdowns.Tester;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;
using zy72Pct6nXGrmtZSvYn;

namespace AGV.Task.TaskStep;

internal class TaskStepPutDown : TaskStepBase
{
	[CompilerGenerated]
	private bool b3OgkjAert;

	private int VuvgqjdAjF;

	public bool UnloadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return b3OgkjAert;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			b3OgkjAert = flag;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepPutDown()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepPutDown";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		App.AGV.MotionControl.UrqVQDCM6p1(bbpavutXqf2eCtCQKPT.Bottom);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		Hb5hrWG8Mh(new OutputCode
		{
			OutputType = OutputType.MuteLoadError,
			IsEnabled = true
		});
		g8rgyJxKrp();
		if (App.AGV.MotionControl.KFBVQYww5A2())
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool pb7VVKybbEi()
	{
		if (UnloadingCheck && UnloadingFailBreakdownTester.RuntimeTest())
		{
			return false;
		}
		return base.pb7VVKybbEi();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void g8rgyJxKrp()
	{
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First().LowLayerStop)
		{
			if (!(Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < 0.001))
			{
				return;
			}
			if (!LaserHelper.ja882Xf9FN())
			{
				VuvgqjdAjF++;
				if (VuvgqjdAjF > 200)
				{
					AGV.Actuator.ActuatorManager.Manager.MakeOutput(new OutputCode[1]
					{
						new OutputCode
						{
							OutputType = OutputType.LowLayerStopReset,
							IsEnabled = true
						}
					});
					VuvgqjdAjF = 0;
					LaserHelper.dWr83nhD61();
				}
			}
			else
			{
				VuvgqjdAjF = 0;
			}
		}
		else
		{
			VuvgqjdAjF = 0;
			if (Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < 0.001 && !LaserHelper.ja882Xf9FN() && LaserHelper.UTH85tfYve())
			{
				LaserHelper.dWr83nhD61();
			}
		}
	}
}
