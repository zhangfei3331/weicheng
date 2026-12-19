using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class WellLoadedTester : RuntimeBreakdownTesterBase
{
	private static readonly SwitchSencer Nbwvj6TIm3;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static WellLoadedTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		Nbwvj6TIm3 = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IBreakdown CreateBreakdown()
	{
		return new Breakdown(37748766, Emergency.Unrecoverable);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool RuntimeTest()
	{
		if (Nbwvj6TIm3.ForkWellConstricted == false)
		{
			return BreakdownManager.LalQzPqFBI().ccaQZcgHCs(typeof(WellLoadedTester));
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WellLoadedTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
