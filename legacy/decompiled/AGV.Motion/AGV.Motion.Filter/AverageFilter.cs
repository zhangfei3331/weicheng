using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion.Filter;

public class AverageFilter : FilterBase
{
	public int filter_count_;

	private Queue<double> M7gbyMviSe;

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override int ProcessImpl(ref double value)
	{
		while (M7gbyMviSe.Count >= filter_count_)
		{
			M7gbyMviSe.Dequeue();
		}
		M7gbyMviSe.Enqueue(value);
		value = M7gbyMviSe.Average();
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Reset()
	{
		M7gbyMviSe.Clear();
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AverageFilter()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		filter_count_ = 10;
		M7gbyMviSe = new Queue<double>();
		base._002Ector();
	}
}
