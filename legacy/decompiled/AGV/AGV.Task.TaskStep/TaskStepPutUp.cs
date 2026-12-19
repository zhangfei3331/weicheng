using System;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Breakdowns.Tester;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;
using zy72Pct6nXGrmtZSvYn;

namespace AGV.Task.TaskStep;

internal class TaskStepPutUp : TaskStepBase
{
	[CompilerGenerated]
	private bool eRDg2slOWH;

	private int OJHgPhQ8nl;

	public bool LoadingCheck
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eRDg2slOWH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eRDg2slOWH = flag;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepPutUp()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepPutUp";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		App.AGV.MotionControl.UrqVQDCM6p1(bbpavutXqf2eCtCQKPT.Top);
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
		bPigl0H136();
		if (App.AGV.MotionControl.KFBVQYww5A2())
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void bPigl0H136()
	{
		if (AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First().LowLayerStop)
		{
			if (!(Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < 0.001))
			{
				return;
			}
			if (!LaserHelper.ja882Xf9FN())
			{
				OJHgPhQ8nl++;
				if (OJHgPhQ8nl > 200)
				{
					AGV.Actuator.ActuatorManager.Manager.MakeOutput(new OutputCode[1]
					{
						new OutputCode
						{
							OutputType = OutputType.LowLayerStopReset,
							IsEnabled = true
						}
					});
					OJHgPhQ8nl = 0;
					LaserHelper.dWr83nhD61();
				}
			}
			else
			{
				OJHgPhQ8nl = 0;
			}
		}
		else
		{
			OJHgPhQ8nl = 0;
			if (Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < 0.001 && !LaserHelper.ja882Xf9FN() && LaserHelper.UTH85tfYve())
			{
				LaserHelper.dWr83nhD61();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool pb7VVKybbEi()
	{
		if (LoadingCheck && LoadingNoneBreakdownTester.RuntimeTest())
		{
			return false;
		}
		if (LoadingCheck && LoadingCheckHorizontalTester.RuntimeTest())
		{
			return false;
		}
		if (LoadingCheck && WellLoadedTester.RuntimeTest())
		{
			return false;
		}
		return base.pb7VVKybbEi();
	}
}
