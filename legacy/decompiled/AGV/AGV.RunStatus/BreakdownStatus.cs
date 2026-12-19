using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Breakdowns;
using AGV.Diagnosis;
using AGV.ErrorCode;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.RunStatus;

internal class BreakdownStatus : RunStatusBase
{
	private SwitchSencer fK7aIj7e2f;

	private int wvrazO1PrU;

	private bool mYypT8dJTh;

	public override string Description
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (BreakdownManager.LalQzPqFBI().cx3GAKdZaV().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown o) =>
			{
				return o.EventCode == AGV.ErrorCode.ErrorCode.ManualCharging;
			}) != null)
			{
				return "手动充电中...";
			}
			return base.Description;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Pvma78ojT0()
	{
		Diagnoser.Reset();
		BreakdownManager.LalQzPqFBI().Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BreakdownStatus()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(RunStatusType.Breakdown);
		fK7aIj7e2f = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool bf3aZA2Lia()
	{
		return BreakdownManager.LalQzPqFBI().cx3GAKdZaV().Count([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown item) =>
		{
			return item.Emergency > Emergency.Warning;
		}) > 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryComplete()
	{
		SetBatteryLight();
		RunStatusBase.LightControl.Breakdown();
		if (base.Switch.Stop || base.Switch.LowLayerStop || BreakdownManager.LalQzPqFBI().RTJGilorjP().Count() > 0)
		{
			RunStatusBase.LightControl.ResetBreakdown();
		}
		if (base.Switch.Reset)
		{
			Pvma78ojT0();
		}
		IEnumerable<IBreakdown> source = BreakdownManager.LalQzPqFBI().cx3GAKdZaV();
		ALkadiWxJ3();
		if (source.Count([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown item) =>
		{
			return item.Emergency > Emergency.Warning;
		}) == 0)
		{
			wvrazO1PrU++;
			if (mYypT8dJTh)
			{
				MakeOutput(new OutputCode
				{
					OutputType = OutputType.LowLayerStopReset,
					IsEnabled = true
				});
			}
		}
		else
		{
			wvrazO1PrU = 0;
		}
		return wvrazO1PrU > 20;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus Interrupt()
	{
		if (RunStatusCenter.Center.Halt)
		{
			return null;
		}
		if (fK7aIj7e2f.ManualMode)
		{
			return new ManualStatus();
		}
		if (fK7aIj7e2f.MaintenanceMode)
		{
			return new MaintenanceStatus();
		}
		if (RunStatusCenter.Center.zRba4P36rO(out var runStatusType) && runStatusType == RunStatusType.Manual)
		{
			return new MaintenanceStatus();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus TransForm()
	{
		if (RunStatusCenter.Center.Halt)
		{
			return new HaltStatus();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ALkadiWxJ3()
	{
		bool flag = false;
		if (BreakdownManager.LalQzPqFBI().RTJGilorjP().Count() > 0)
		{
			flag = true;
		}
		if (!mYypT8dJTh && flag)
		{
			App.AGV.c3EbN3JMqK()?.Pause();
			mYypT8dJTh = true;
		}
	}
}
