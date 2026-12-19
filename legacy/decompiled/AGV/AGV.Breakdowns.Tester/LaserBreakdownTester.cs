using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class LaserBreakdownTester : SwitchTesterBase
{
	private int vSKv62Bi8I;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.LaserLeftState.HasFlag(LaserState.Breakdown) || base.Switch.LaserRightState.HasFlag(LaserState.Breakdown) || base.Switch.LaserFrontState.HasFlag(LaserState.Breakdown) || base.Switch.LaserBackState.HasFlag(LaserState.Breakdown))
		{
			if (++vSKv62Bi8I > 5)
			{
				return new Breakdown(36700193, Emergency.Alarm);
			}
		}
		else
		{
			vSKv62Bi8I = 0;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LaserBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
