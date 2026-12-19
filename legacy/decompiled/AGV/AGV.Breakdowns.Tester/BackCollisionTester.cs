using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class BackCollisionTester : AutoStatusSwitchTesterBase
{
	protected override bool Happened
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!base.Switch.RightBackCollision)
			{
				return base.Switch.LeftBackCollision;
			}
			return true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IBreakdown Breakdown()
	{
		return new Breakdown(37748737, Emergency.Unrecoverable);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BackCollisionTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
