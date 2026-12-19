using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public abstract class AutoStatusTesterBase : BreakdownTester
{
	protected virtual bool Happened
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		App.AGV.KNRbkBLh4g();
		if (Calculate())
		{
			return Breakdown();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual bool Calculate()
	{
		if (Happened)
		{
			return OtherCondition();
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual bool OtherCondition()
	{
		return true;
	}

	protected abstract IBreakdown Breakdown();

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected AutoStatusTesterBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
