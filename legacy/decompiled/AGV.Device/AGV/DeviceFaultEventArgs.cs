using System;
using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV;

public class DeviceFaultEventArgs : EventArgs
{
	[CompilerGenerated]
	private Exception m1Xn4ektO;

	[CompilerGenerated]
	private string iI0uNRQlx;

	[CompilerGenerated]
	private int TALdHSAqS;

	public Exception Exception
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return m1Xn4ektO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			m1Xn4ektO = value;
		}
	}

	public string Message
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iI0uNRQlx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			iI0uNRQlx = value;
		}
	}

	public int EventCode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TALdHSAqS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TALdHSAqS = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DeviceFaultEventArgs(string message)
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		Message = message;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DeviceFaultEventArgs(Exception e)
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		this._002Ector(e.Message);
		Exception = e;
	}
}
