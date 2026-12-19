using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class GoodsWidthBreakdownTester : RuntimeBreakdownTesterBase
{
	private static readonly SwitchSencer q5ZvT0HSVw;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static GoodsWidthBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		q5ZvT0HSVw = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IBreakdown CreateBreakdown()
	{
		return new Breakdown(37748757, Emergency.Unrecoverable);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool RuntimeTest()
	{
		if (q5ZvT0HSVw.Overwidth)
		{
			return BreakdownManager.LalQzPqFBI().ccaQZcgHCs(typeof(GoodsWidthBreakdownTester));
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GoodsWidthBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
