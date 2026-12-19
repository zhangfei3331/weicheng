using System.Collections.Generic;

namespace AGV.Call;

public class CallObjectComparer : IComparer<ICallObject>
{
	private static CallObjectComparer _comparer = new CallObjectComparer();

	public static CallObjectComparer Comparer => _comparer;

	private CallObjectComparer()
	{
	}

	public int Compare(ICallObject x, ICallObject y)
	{
		if (x.ObjectId == y.ObjectId)
		{
			return x.ObjectType.CompareTo(y.ObjectType);
		}
		return x.ObjectId.CompareTo(y.ObjectId);
	}
}
