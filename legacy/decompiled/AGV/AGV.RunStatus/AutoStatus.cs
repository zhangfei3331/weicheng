using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Actuator;
using AGV.Breakdowns;
using AGV.MotionControl;
using AGV.Multilingual;
using AGV.Task;
using XSG2XZvnYr9JGfk2nT;
using cKSr5SAIhhCOe7bdbOs;
using hNVhfoNY7cpAMwaF6Si;
using qTUR0vAZBCpqMbKDM97;

namespace AGV.RunStatus;

internal class AutoStatus : RunStatusBase
{
	private bool F5Ea99xtUy;

	[CompilerGenerated]
	private z3BhX8A7cWWMh32cd5Y FL6aXJAwwY;

	private int CeIa6UVmbq;

	private int zAbaLEpONy;

	public z3BhX8A7cWWMh32cd5Y Task
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FL6aXJAwwY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			FL6aXJAwwY = fL6aXJAwwY;
		}
	}

	public override string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			MultilingualHelper multilingualHelper = MultilingualHelper.CreateInstance();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(F5Ea99xtUy ? multilingualHelper.GetLanguageValueByKey("自动任务暂停执行!") : multilingualHelper.GetLanguageValueByKey("自动任务正在执行!"));
			stringBuilder.Append(base.Information);
			return stringBuilder.ToString();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AutoStatus()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(RunStatusType.Auto);
		Task = RunStatusCenter.Center.eH2axV3bPm();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RbWaqIUevI()
	{
		(Task as TaskBase).E8y2ClMNfa(_0020: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus Interrupt()
	{
		if (RunStatusCenter.Center.Halt)
		{
			return null;
		}
		if (base.Switch.ManualMode)
		{
			Task.FePVVrEPgoo();
			return new ManualStatus();
		}
		if (base.Switch.MaintenanceMode)
		{
			Task.FePVVrEPgoo();
			return new MaintenanceStatus();
		}
		if (RunStatusCenter.Center.zRba4P36rO(out var runStatusType) && runStatusType == RunStatusType.Manual)
		{
			Task.FePVVrEPgoo();
			return new MaintenanceStatus();
		}
		IRunStatus runStatus = InterruptByBreakdown();
		if (runStatus != null)
		{
			Task.FePVVrEPgoo();
			return runStatus;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus TransForm()
	{
		if (RunStatusCenter.Center.Halt)
		{
			Task.FePVVrEPgoo();
			return new HaltStatus();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryComplete()
	{
		SetBatteryLight();
		if (base.Switch.Pause)
		{
			Pause();
		}
		if (base.Switch.Continue)
		{
			Bmta5lEmlc();
		}
		if (RunStatusBase.AlarmHappened())
		{
			zAbaLEpONy = 100;
		}
		if (F5Ea99xtUy)
		{
			Task.FePVVrEPgoo();
			if (!LaserHelper.xDt8x41b1j())
			{
				RunStatusBase.LightControl.Pause();
			}
			RunStatusBase.LightControl.ResetPause();
			App.AGV.MotionControl.qntpJhVr8i();
			return false;
		}
		if (Predefine.NH9eMEIqNh() != null)
		{
			App.AGV.XN3enYutZQ(Predefine.NH9eMEIqNh().KUyiPyeNJH());
		}
		if (zAbaLEpONy > 0)
		{
			zAbaLEpONy--;
			RunStatusBase.LightControl.Breakdown();
			App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)16);
			App.AGV.XN3enYutZQ(0.0);
		}
		else if (!LaserHelper.xDt8x41b1j())
		{
			vQFaJQcpCD();
		}
		return jLEalJ15H7();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool jLEalJ15H7()
	{
		if (base.Switch.Stop || base.Switch.LowLayerStop || BreakdownManager.LalQzPqFBI().RTJGilorjP().Count() > 0)
		{
			RunStatusBase.LightControl.ResetBreakdown();
		}
		if (base.Switch.LowLayerStop)
		{
			App.AGV.OdPeFi3U7S(0.0, (KWfQeLGPsL366ktBZq)16);
			if (Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < 0.001)
			{
				if (!LaserHelper.ja882Xf9FN())
				{
					CeIa6UVmbq++;
					if (CeIa6UVmbq > 200)
					{
						AGV.Actuator.ActuatorManager.Manager.MakeOutput(new OutputCode[1]
						{
							new OutputCode
							{
								OutputType = OutputType.LowLayerStopReset,
								IsEnabled = true
							}
						});
						CeIa6UVmbq = 0;
					}
				}
				else
				{
					CeIa6UVmbq = 0;
				}
			}
		}
		else
		{
			CeIa6UVmbq = 0;
			if (Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < 0.001 && !LaserHelper.ja882Xf9FN() && LaserHelper.UTH85tfYve())
			{
				LaserHelper.dWr83nhD61();
			}
		}
		if (LaserHelper.y9986aA4RN())
		{
			CeIa6UVmbq = 0;
			if (Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < 0.001 && !LaserHelper.ja882Xf9FN() && LaserHelper.UTH85tfYve())
			{
				LaserHelper.dWr83nhD61();
			}
			AGV.Actuator.ActuatorManager.Manager.MakeOutput(new OutputCode[1]
			{
				new OutputCode
				{
					OutputType = OutputType.LowLayerStopReset,
					IsEnabled = true
				}
			});
		}
		if (Task.lr9VVvbDeWl() != TaskStatus.Cancled)
		{
			Task.s1MVV62bqXN();
			Task.lr9VVvbDeWl();
			_ = 3;
		}
		if (Task.lr9VVvbDeWl() != TaskStatus.Completed)
		{
			return Task.lr9VVvbDeWl() == TaskStatus.Cancled;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Pause()
	{
		F5Ea99xtUy = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Bmta5lEmlc()
	{
		F5Ea99xtUy = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void vQFaJQcpCD()
	{
		if (Task is OJ7UTQAdFESyZ2y2uSi { Path: { } path })
		{
			RunStatusBase.LightControl.SetAutoStatus(App.AGV.kpDb49tlZJ(), path);
		}
	}
}
