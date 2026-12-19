using System.Runtime.CompilerServices;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication.Link;

public class SocketAcceptedEventArgs : CommunicateEventArgs
{
	private NetworkBase IARUSTPe8;

	public NetworkBase Link
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return IARUSTPe8;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SocketAcceptedEventArgs(CommunicationBase communication, NetworkBase link)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector(communication);
		IARUSTPe8 = link;
	}
}
