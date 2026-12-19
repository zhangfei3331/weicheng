using System.Linq;
using System.Runtime.CompilerServices;
using AGV.ErrorCode;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class LoadingCheckHorizontalTester : RuntimeBreakdownTesterBase
{
	private static readonly SwitchSencer Q8jGXd4fEw;

	[MethodImpl(MethodImplOptions.NoInlining)]
	static LoadingCheckHorizontalTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		Q8jGXd4fEw = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override IBreakdown CreateBreakdown()
	{
		return new Breakdown(AGV.ErrorCode.ErrorCode.LoadingHorizontalError, Emergency.Unrecoverable);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool RuntimeTest()
	{
		if (!Q8jGXd4fEw.TouchGoodsAll)
		{
			return BreakdownManager.LalQzPqFBI().ccaQZcgHCs(typeof(LoadingCheckHorizontalTester));
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LoadingCheckHorizontalTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
