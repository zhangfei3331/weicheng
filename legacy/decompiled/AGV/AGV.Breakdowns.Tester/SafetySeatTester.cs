using System.Runtime.CompilerServices;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class SafetySeatTester : SwitchTesterBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.SafetySeat)
		{
			return new Breakdown(AGV.ErrorCode.ErrorCode.SafetySeat, Emergency.Unrecoverable);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SafetySeatTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
