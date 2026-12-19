using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class ManualModeTester : SwitchTesterBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ManualModeTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Enable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.ManualMode)
		{
			return Hc5vB0jnok();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Breakdown Hc5vB0jnok()
	{
		return new Breakdown(37748764, Emergency.Unrecoverable);
	}
}
