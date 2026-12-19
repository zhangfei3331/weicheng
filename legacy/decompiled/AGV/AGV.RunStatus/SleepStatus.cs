using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.RunStatus;

internal class SleepStatus : RunStatusBase
{
	public override string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "点击屏幕唤醒!";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SleepStatus()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector(RunStatusType.Sleep);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus Interrupt()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IRunStatus TransForm()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool TryComplete()
	{
		return false;
	}
}
