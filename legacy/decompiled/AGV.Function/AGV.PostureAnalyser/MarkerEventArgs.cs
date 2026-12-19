using System;
using System.Runtime.CompilerServices;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.PostureAnalyser;

public class MarkerEventArgs : EventArgs
{
	[CompilerGenerated]
	private bool ll8BcHFfon;

	[CompilerGenerated]
	private int VFoBUrgsHE;

	public bool Down
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ll8BcHFfon;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			ll8BcHFfon = value;
		}
	}

	public int MarkerId
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VFoBUrgsHE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			VFoBUrgsHE = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MarkerEventArgs(bool down, int markerId)
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
		MarkerId = markerId;
		Down = down;
	}
}
