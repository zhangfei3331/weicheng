using System;
using System.Runtime.CompilerServices;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication;

public class ErrorOccurredEventArgs : CommunicateEventArgs
{
	[CompilerGenerated]
	private Exception un9AiIHje;

	public Exception Exception
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return un9AiIHje;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			un9AiIHje = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ErrorOccurredEventArgs(CommunicationBase communication, Exception exception)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector(communication);
		Exception = exception;
	}
}
