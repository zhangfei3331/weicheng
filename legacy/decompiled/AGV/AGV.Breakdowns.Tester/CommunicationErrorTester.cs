using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class CommunicationErrorTester : SwitchTesterBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.CommunicationError)
		{
			return new Breakdown(37748740, Emergency.Warning);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CommunicationErrorTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
