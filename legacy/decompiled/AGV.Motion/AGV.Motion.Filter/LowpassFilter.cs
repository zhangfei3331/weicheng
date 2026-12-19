using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion.Filter;

public class LowpassFilter : FilterBase
{
	public int filter_count_;

	private bool GwkbIABufI;

	private double k66bo1rtlY;

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override int ProcessImpl(ref double value)
	{
		if (!GwkbIABufI)
		{
			GwkbIABufI = true;
		}
		else
		{
			value = k66bo1rtlY * (1.0 - 1.0 / (double)filter_count_) + value * 1.0 / (double)filter_count_;
		}
		k66bo1rtlY = value;
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Reset()
	{
		GwkbIABufI = false;
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LowpassFilter()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		filter_count_ = 10;
		base._002Ector();
	}
}
