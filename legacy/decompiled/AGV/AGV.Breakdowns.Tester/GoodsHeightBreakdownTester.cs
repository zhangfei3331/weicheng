using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class GoodsHeightBreakdownTester : RuntimeBreakdownTesterBase
{
	private static readonly SwitchSencer X9iGzWMIef;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static GoodsHeightBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		X9iGzWMIef = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IBreakdown CreateBreakdown()
	{
		return new Breakdown(37748758, Emergency.Unrecoverable);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool RuntimeTest()
	{
		if (X9iGzWMIef.Overheight)
		{
			return BreakdownManager.LalQzPqFBI().ccaQZcgHCs(typeof(GoodsHeightBreakdownTester));
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GoodsHeightBreakdownTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
