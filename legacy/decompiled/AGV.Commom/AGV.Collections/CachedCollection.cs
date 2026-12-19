using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Collections;

public class CachedCollection<T>
{
	private object axxeHHi5i1;

	private Queue<T> VbZeB3VcnC;

	public int Count
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return VbZeB3VcnC.Count;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Add(T item)
	{
		lock (axxeHHi5i1)
		{
			VbZeB3VcnC.Enqueue(item);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<T> GetCached()
	{
		lock (axxeHHi5i1)
		{
			return Interlocked.Exchange(ref VbZeB3VcnC, new Queue<T>());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CachedCollection()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		axxeHHi5i1 = new object();
		VbZeB3VcnC = new Queue<T>();
		base._002Ector();
	}
}
