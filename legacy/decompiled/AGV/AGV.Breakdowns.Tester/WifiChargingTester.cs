using System.Runtime.CompilerServices;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class WifiChargingTester : SwitchTesterBase
{
	private IBreakdown TDyvkBq9NP;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.ChargingSlow)
		{
			TDyvkBq9NP = ErrorCodeDictionary.Dictionary.LookUp(35651629);
		}
		return TDyvkBq9NP;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WifiChargingTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
