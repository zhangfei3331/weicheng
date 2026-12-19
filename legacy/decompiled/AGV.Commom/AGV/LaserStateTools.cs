using System.Runtime.CompilerServices;

namespace AGV;

public static class LaserStateTools
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetDescription(this LaserState state)
	{
		char[] array = new char[4] { ' ', ' ', ' ', ' ' };
		if (state.HasFlag(LaserState.Close))
		{
			array[0] = 'C';
		}
		if (state.HasFlag(LaserState.Medium))
		{
			array[1] = 'M';
		}
		if (state.HasFlag(LaserState.Far))
		{
			array[2] = 'F';
		}
		if (state.HasFlag(LaserState.Breakdown))
		{
			array[3] = 'B';
		}
		return new string(array);
	}
}
