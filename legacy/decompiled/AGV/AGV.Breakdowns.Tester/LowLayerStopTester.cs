using System.Runtime.CompilerServices;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class LowLayerStopTester : SwitchTesterBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.LowLayerStop)
		{
			return new Breakdown(AGV.ErrorCode.ErrorCode.LowLayerResetNeeded, Emergency.Warning);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LowLayerStopTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
