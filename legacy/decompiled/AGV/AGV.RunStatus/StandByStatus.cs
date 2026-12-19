using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Breakdowns;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.RunStatus;

internal class StandByStatus : RunStatusBase
{
	private static readonly int FHtaudW3mg;

	[CompilerGenerated]
	private bool qoVacRkXio;

	private int iu1aK6vHAv;

	private DateTime? vkmaVJ5ypE;

	private IRunStatus h8IaSE4K62;

	private bool mRuaFfst8X;

	[CompilerGenerated]
	private Queue<IRunStatus> zk8angOyES;

	public override string Description
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (ChargingManager.Manger.IsStopCharging)
			{
				return "停止充电中";
			}
			if (base.Battery.Charging)
			{
				return "自动充电中";
			}
			if (mRuaFfst8X)
			{
				return "低电休眠中";
			}
			if (iu1aK6vHAv > 0)
			{
				return "结束休眠中";
			}
			return base.Description;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool Og3avnkalv()
	{
		return qoVacRkXio;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void wiDaMDBBiD(bool P_0)
	{
		qoVacRkXio = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StandByStatus()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(RunStatusType.StandBy);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus Interrupt()
	{
		if (base.Switch.Charging && !base.Battery.Charging)
		{
			MakeOutput(new OutputCode
			{
				OutputType = OutputType.TorqueOff,
				IsEnabled = true
			});
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(AGV.ErrorCode.ErrorCode.ManualCharging, Emergency.Unrecoverable));
			return InterruptByBreakdown();
		}
		if (RunStatusCenter.Center.zRba4P36rO(out var runStatusType) && runStatusType == RunStatusType.Manual)
		{
			wiDaMDBBiD(_0020: true);
		}
		if (base.Switch.MaintenanceMode)
		{
			wiDaMDBBiD(_0020: true);
		}
		IRunStatus runStatus = null;
		if (base.Switch.ManualMode)
		{
			runStatus = new ManualStatus();
		}
		else if (base.Battery.Charging)
		{
			if (runStatus is BreakdownStatus)
			{
				ChargingManager.Manger.tryStop();
				return null;
			}
			runStatus = InterruptByBreakdown();
		}
		else if (RunStatusCenter.Center.Halt)
		{
			runStatus = null;
		}
		else if (iu1aK6vHAv > 0)
		{
			iu1aK6vHAv--;
			runStatus = null;
		}
		else if (!Og3avnkalv())
		{
			runStatus = ((runStatus != null || !RunStatusCenter.Center.Tdxa0SeMY9()) ? InterruptByBreakdown() : new AutoStatus());
		}
		else
		{
			wiDaMDBBiD(_0020: false);
			runStatus = new MaintenanceStatus();
		}
		if (runStatus != null)
		{
			base.Battery.Charging = false;
			iu1aK6vHAv = 0;
			vkmaVJ5ypE = null;
			ChargingManager.Manger.Reset();
		}
		return runStatus;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryComplete()
	{
		if (!vkmaVJ5ypE.HasValue)
		{
			vkmaVJ5ypE = DateTime.Now;
		}
		if (!Og3avnkalv() && !RunStatusCenter.Center.Tdxa0SeMY9() && !RunStatusCenter.Center.Halt)
		{
			if (InterruptByBreakdown() is BreakdownStatus)
			{
				ChargingManager.Manger.tryStop();
			}
			else
			{
				ChargingManager.Manger.tryCharge();
			}
		}
		else
		{
			ChargingManager.Manger.tryStop();
		}
		ChargingManager.Manger.Refresh();
		if (p85aGvaBNT())
		{
			iu1aK6vHAv = FHtaudW3mg;
			MakeOutput(new OutputCode
			{
				OutputType = OutputType.TorqueOff,
				IsEnabled = true
			});
			MakeOutput(new OutputCode
			{
				OutputType = OutputType.PlaySound,
				Value = 257.0
			});
			MakeOutput(new OutputCode
			{
				OutputType = OutputType.CameraLedUp,
				IsEnabled = false
			});
			MakeOutput(new OutputCode
			{
				OutputType = OutputType.CameraLedDown,
				IsEnabled = false
			});
		}
		if (RunStatusBase.AlarmHappened())
		{
			RunStatusBase.LightControl.Breakdown();
		}
		else
		{
			RunStatusBase.LightControl.StandBy();
		}
		SetBatteryLight();
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool p85aGvaBNT()
	{
		if (!RunStatusCenter.Center.Tdxa0SeMY9() && !Og3avnkalv() && base.Battery.IsLow && !base.Battery.Charging && (DateTime.Now - vkmaVJ5ypE.Value).TotalSeconds > 20.0)
		{
			mRuaFfst8X = true;
		}
		else
		{
			mRuaFfst8X = false;
		}
		return mRuaFfst8X;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus TransForm()
	{
		if (!base.Battery.Charging && RunStatusCenter.Center.Halt)
		{
			return new HaltStatus();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public Queue<IRunStatus> B1Aa1URNWI()
	{
		return zk8angOyES;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	internal void j8jaE3Tfvj(Queue<IRunStatus> P_0)
	{
		zk8angOyES = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static StandByStatus()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		FHtaudW3mg = 600;
	}
}
