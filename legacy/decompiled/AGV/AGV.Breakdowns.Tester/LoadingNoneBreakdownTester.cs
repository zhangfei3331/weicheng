using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class LoadingNoneBreakdownTester : RuntimeBreakdownTesterBase
{
	private static readonly SwitchSencer BnIG6Sl3DW;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static LoadingNoneBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		BnIG6Sl3DW = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IBreakdown CreateBreakdown()
	{
		return new Breakdown(37748759, Emergency.Unrecoverable);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool RuntimeTest()
	{
		if (!BnIG6Sl3DW.TouchGoods)
		{
			return BreakdownManager.LalQzPqFBI().ccaQZcgHCs(typeof(LoadingNoneBreakdownTester));
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LoadingNoneBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
