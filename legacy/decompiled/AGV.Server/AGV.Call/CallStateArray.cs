using System;

namespace AGV.Call;

public static class CallStateArray
{
	public static ICallObject Find(this ICallObject[] array, ICallObject value)
	{
		int num = Array.BinarySearch(array, value, CallObjectComparer.Comparer);
		if (num < 0)
		{
			return null;
		}
		return array[num];
	}
}
