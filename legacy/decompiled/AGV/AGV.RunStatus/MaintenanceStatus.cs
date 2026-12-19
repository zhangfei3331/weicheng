using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Actuator;
using AGV.Breakdowns;
using AGV.Diagnosis;
using AGV.Multilingual;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.RunStatus;

internal class MaintenanceStatus : RunStatusBase
{
	private int El5pUa62Rr;

	private bool q1spAy5EJX;

	public override string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(MultilingualHelper.CreateInstance().GetLanguageValueByKey("维护模式下无法接受中控机下发任务!点击退出维护模式返回待命状态!"));
			stringBuilder.AppendLine(MultilingualHelper.CreateInstance().GetLanguageValueByKey("当前最大速度：") + Predefine.MoseQkpfFD().kZqUrZSG2X());
			stringBuilder.AppendLine(base.Information);
			return stringBuilder.ToString();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MaintenanceStatus()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(RunStatusType.Manual);
		MakeOutput(new OutputCode
		{
			OutputType = OutputType.HandleEnable,
			IsEnabled = true
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus Interrupt()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryComplete()
	{
		if (base.Switch.Stop)
		{
			RunStatusBase.LightControl.Breakdown();
		}
		else
		{
			if (!LaserHelper.xDt8x41b1j())
			{
				RunStatusBase.LightControl.Manual();
			}
			SetBatteryLight();
		}
		List<OutputCode> list = new List<OutputCode>();
		if (RunStatusCenter.Center.Halt && El5pUa62Rr <= 50)
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(35651633, Emergency.Warning));
		}
		if (base.Switch.ForceMove)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.ForceMove,
				IsEnabled = true
			});
		}
		if (base.Switch.Floodlight)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.Floodlight,
				IsEnabled = true
			});
		}
		if (base.Switch.HandleHorn)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.Horn,
				IsEnabled = true
			});
		}
		if (base.Switch.LowLayerStop && base.Switch.ForceMove)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LowLayerStopReset,
				IsEnabled = true
			});
			LaserHelper.dWr83nhD61();
		}
		if (LaserHelper.y9986aA4RN())
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LowLayerStopReset,
				IsEnabled = true
			});
			LaserHelper.dWr83nhD61();
		}
		if (base.Switch.LampForTurningLeft)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LampForTurningLeft,
				IsEnabled = true
			});
		}
		if (base.Switch.LampForTurningRight)
		{
			list.Add(new OutputCode
			{
				OutputType = OutputType.LampForTurningRight,
				IsEnabled = true
			});
		}
		if (base.Switch.Reset)
		{
			Diagnoser.Reset();
			BreakdownManager.LalQzPqFBI().Reset();
		}
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(list);
		if (base.Switch.AutoMode || base.Switch.ManualMode)
		{
			return true;
		}
		return q1spAy5EJX;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus TransForm()
	{
		if (!base.Switch.MaintenanceMode && base.Switch.ManualMode)
		{
			return new ManualStatus();
		}
		if (!base.Switch.HandleEnable && Math.Abs(App.AGV.kpDb49tlZJ().Velocity) < 0.1)
		{
			El5pUa62Rr++;
		}
		else
		{
			El5pUa62Rr = 0;
		}
		if (RunStatusCenter.Center.Halt && El5pUa62Rr > 50)
		{
			return new HaltStatus();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Complete()
	{
		q1spAy5EJX = true;
	}
}
