using System.Runtime.CompilerServices;

namespace AGV.SencerControl;

public static class SencerControlFactory
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ISencerControl Create(bool agv = true)
	{
		return new DefaultSencerControl(agv);
	}
}
