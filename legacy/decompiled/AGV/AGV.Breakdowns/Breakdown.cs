using System;
using System.Runtime.CompilerServices;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns;

internal class Breakdown : IBreakdown
{
	[CompilerGenerated]
	private int LgSQ1ub4IQ;

	[CompilerGenerated]
	private string j0QQEUEEeS;

	[CompilerGenerated]
	private Emergency ej6QC5DhyC;

	[CompilerGenerated]
	private DateTime AtgQupJtyk;

	[CompilerGenerated]
	private Action<IBreakdown> JqpQcDGVBB;

	public int EventCode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LgSQ1ub4IQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			LgSQ1ub4IQ = lgSQ1ub4IQ;
		}
	}

	public string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return j0QQEUEEeS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			j0QQEUEEeS = text;
		}
	}

	public Emergency Emergency
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ej6QC5DhyC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			ej6QC5DhyC = emergency;
		}
	}

	public DateTime OccurredTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return AtgQupJtyk;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			AtgQupJtyk = atgQupJtyk;
		}
	}

	public Action<IBreakdown> Action
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JqpQcDGVBB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JqpQcDGVBB = jqpQcDGVBB;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Breakdown(int P_0, Emergency P_1, string P_2 = null)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		EventCode = P_0;
		if (P_2 == null)
		{
			Information = ErrorCodeDictionary.Dictionary.LookUpInfo(P_0);
		}
		else
		{
			Information = P_2;
		}
		Emergency = P_1;
		OccurredTime = DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return EventCode.ToString();
	}
}
