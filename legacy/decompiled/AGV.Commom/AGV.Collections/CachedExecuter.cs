using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Collections;

public class CachedExecuter<T>
{
	private readonly CachedCollection<T> yrse9Xqxnv;

	[CompilerGenerated]
	private TimeSpan GMtezp6k6j;

	private Action<IEnumerable<T>> skWNyBVhvN;

	private int Xp6NrrOv8b;

	private int KjvNegtrkQ;

	private DateTime CBANNaAqyy;

	public TimeSpan ExecuteSpan
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GMtezp6k6j;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GMtezp6k6j = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CachedExecuter(Action<IEnumerable<T>> execute, int count)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		yrse9Xqxnv = new CachedCollection<T>();
		base._002Ector();
		if (execute == null)
		{
			throw new ArgumentNullException("execute");
		}
		Xp6NrrOv8b = count;
		skWNyBVhvN = execute;
		if (Xp6NrrOv8b <= 1)
		{
			throw new ArgumentException("count must bigger than 1");
		}
		Xp6NrrOv8b = count;
		ExecuteSpan = TimeSpan.FromMinutes(1.0);
		CBANNaAqyy = DateTime.Now.Add(ExecuteSpan);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Add(T value)
	{
		yrse9Xqxnv.Add(value);
		if (yrse9Xqxnv.Count > Xp6NrrOv8b || DateTime.Now > CBANNaAqyy)
		{
			Execute();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void TIpeWrIjXh(object P_0)
	{
		IEnumerable<T> obj = P_0 as IEnumerable<T>;
		skWNyBVhvN(obj);
		KjvNegtrkQ = 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Execute()
	{
		if (Interlocked.CompareExchange(ref KjvNegtrkQ, 1, 0) == 0 && KjvNegtrkQ == 1)
		{
			IEnumerable<T> cached = yrse9Xqxnv.GetCached();
			CBANNaAqyy = DateTime.Now.Add(ExecuteSpan);
			ThreadPool.QueueUserWorkItem(TIpeWrIjXh, cached);
		}
	}
}
