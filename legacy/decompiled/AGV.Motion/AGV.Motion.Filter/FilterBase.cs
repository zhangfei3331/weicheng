using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion.Filter;

public abstract class FilterBase
{
	private bool d8QbNksaN9;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Enable(bool enable)
	{
		d8QbNksaN9 = enable;
	}

	public abstract int Reset();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Process(ref double value)
	{
		if (d8QbNksaN9)
		{
			return ProcessImpl(ref value);
		}
		return 1;
	}

	protected abstract int ProcessImpl(ref double value);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected FilterBase()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
	}
}
