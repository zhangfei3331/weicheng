using System.Runtime.CompilerServices;
using AGV.RunStatus;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class HandleEnableTester : SwitchTesterBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (App.AGV.KNRbkBLh4g().RunStatusType == RunStatusType.Auto && base.Switch.HandleEnable)
		{
			return new Breakdown(37748786, Emergency.Unrecoverable);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HandleEnableTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
