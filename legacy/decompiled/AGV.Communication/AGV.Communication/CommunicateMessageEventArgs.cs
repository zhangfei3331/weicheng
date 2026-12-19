using System.Runtime.CompilerServices;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication;

public class CommunicateMessageEventArgs : CommunicateEventArgs
{
	[CompilerGenerated]
	private CommunicationMessage YsCHeGhco;

	public CommunicationMessage Message
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return YsCHeGhco;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			YsCHeGhco = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CommunicateMessageEventArgs(CommunicationBase communication, CommunicationMessage message)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector(communication, message.MessageTime);
		Message = message;
	}
}
