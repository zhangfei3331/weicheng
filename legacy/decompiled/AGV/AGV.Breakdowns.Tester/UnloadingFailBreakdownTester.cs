using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class UnloadingFailBreakdownTester : RuntimeBreakdownTesterBase
{
	private static readonly SwitchSencer AyFvHkeDsP;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static UnloadingFailBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		AyFvHkeDsP = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IBreakdown CreateBreakdown()
	{
		return new Breakdown(37748760, Emergency.Unrecoverable);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool RuntimeTest()
	{
		if (AyFvHkeDsP.ForkConstricted == true)
		{
			return BreakdownManager.LalQzPqFBI().ccaQZcgHCs(typeof(UnloadingFailBreakdownTester));
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public UnloadingFailBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
