using System.Runtime.CompilerServices;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class LightCurtainTester : SwitchTesterBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.LightCurtain)
		{
			return new Breakdown(AGV.ErrorCode.ErrorCode.LightCurtain, Emergency.Unrecoverable);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LightCurtainTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
