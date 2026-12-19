using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;
using qTUR0vAZBCpqMbKDM97;

namespace AGV.RunStatus;

internal class RunStatusCenter
{
	private static readonly Lazy<RunStatusCenter> bpiafiSIqh;

	[CompilerGenerated]
	private bool oOHaaO39gN;

	private ConcurrentQueue<z3BhX8A7cWWMh32cd5Y> txIapnasLQ;

	private RunStatusType yvKamppd6a;

	private bool IDAaQjdeb3;

	public static RunStatusCenter Center
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return bpiafiSIqh.Value;
		}
	}

	public bool Halt
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return oOHaaO39gN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			oOHaaO39gN = flag;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private RunStatusCenter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		txIapnasLQ = new ConcurrentQueue<z3BhX8A7cWWMh32cd5Y>();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public z3BhX8A7cWWMh32cd5Y eH2axV3bPm()
	{
		txIapnasLQ.TryDequeue(out var result);
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Tdxa0SeMY9()
	{
		if (IDAaQjdeb3)
		{
			IDAaQjdeb3 = false;
			return false;
		}
		return txIapnasLQ.Count > 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void BvEarJck7S(z3BhX8A7cWWMh32cd5Y P_0)
	{
		txIapnasLQ.Enqueue(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void vW3aoFd7ml()
	{
		IDAaQjdeb3 = true;
		while (txIapnasLQ.Count > 0)
		{
			if (txIapnasLQ.TryDequeue(out var result))
			{
				result.Cancel();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SWPaDPbB7H(z3BhX8A7cWWMh32cd5Y P_0)
	{
		ConcurrentQueue<z3BhX8A7cWWMh32cd5Y> concurrentQueue = new ConcurrentQueue<z3BhX8A7cWWMh32cd5Y>();
		concurrentQueue.Enqueue(P_0);
		concurrentQueue.Concat(txIapnasLQ);
		txIapnasLQ = concurrentQueue;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool zRba4P36rO(out RunStatusType P_0)
	{
		if (yvKamppd6a != RunStatusType.Unknown)
		{
			P_0 = yvKamppd6a;
			yvKamppd6a = RunStatusType.Unknown;
			return true;
		}
		P_0 = RunStatusType.Unknown;
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void UlrahpiylY(RunStatusType P_0)
	{
		yvKamppd6a = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static RunStatusCenter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		bpiafiSIqh = new Lazy<RunStatusCenter>([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			return new RunStatusCenter();
		});
	}
}
