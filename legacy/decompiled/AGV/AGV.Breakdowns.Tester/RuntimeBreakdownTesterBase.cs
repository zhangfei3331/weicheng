using System.Runtime.CompilerServices;
using System.Threading;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public abstract class RuntimeBreakdownTesterBase : BreakdownTester
{
	private int KhJvw1Lj6H;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Raise()
	{
		if (Enable)
		{
			KhJvw1Lj6H = 1;
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (Interlocked.Exchange(ref KhJvw1Lj6H, 0) == 1)
		{
			return CreateBreakdown();
		}
		return null;
	}

	protected abstract IBreakdown CreateBreakdown();

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected RuntimeBreakdownTesterBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
