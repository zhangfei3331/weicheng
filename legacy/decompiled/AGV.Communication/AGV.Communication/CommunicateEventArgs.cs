using System;
using System.Runtime.CompilerServices;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication;

public class CommunicateEventArgs : EventArgs
{
	[CompilerGenerated]
	private DateTime dtCrjvoGU;

	[CompilerGenerated]
	private CommunicationBase Ec5McFjWc;

	public DateTime HappenTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dtCrjvoGU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			dtCrjvoGU = value;
		}
	}

	public CommunicationBase Communication
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Ec5McFjWc;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Ec5McFjWc = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CommunicateEventArgs(CommunicationBase communication)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector();
		Communication = communication;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CommunicateEventArgs(CommunicationBase communication, DateTime happenTime)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector();
		Communication = communication;
		HappenTime = happenTime;
	}
}
