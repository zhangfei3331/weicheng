using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class ForwardCollisionTester : AutoStatusSwitchTesterBase
{
	protected override bool Happened
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!base.Switch.FowardCollision && !base.Switch.LeftCollision)
			{
				return base.Switch.RightCollision;
			}
			return true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IBreakdown Breakdown()
	{
		return new Breakdown(37748738, Emergency.Unrecoverable);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ForwardCollisionTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
