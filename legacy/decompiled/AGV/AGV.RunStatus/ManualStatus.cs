using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.RunStatus;

internal class ManualStatus : RunStatusBase
{
	public override string Description
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "纯手动模式";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ManualStatus()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(RunStatusType.Manual);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus Interrupt()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus TransForm()
	{
		if (!base.Switch.ManualMode && base.Switch.MaintenanceMode)
		{
			return new MaintenanceStatus();
		}
		if (RunStatusCenter.Center.Halt)
		{
			return new HaltStatus();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryComplete()
	{
		RunStatusBase.LightControl.Breakdown();
		return !base.Switch.ManualMode;
	}
}
