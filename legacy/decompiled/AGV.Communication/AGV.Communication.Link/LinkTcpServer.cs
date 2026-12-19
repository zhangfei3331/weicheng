using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using NJhfDE2ucl6It4Dgia;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication.Link;

public sealed class LinkTcpServer : NetworkBase, IDisposable
{
	public const LinkType DefaltLinkType = LinkType.TcpServer;

	[CompilerGenerated]
	private EventHandler<SocketAcceptedEventArgs> rKQFg1kcu;

	private Socket CShegMLkG;

	public event EventHandler<SocketAcceptedEventArgs> SocketAccepted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<SocketAcceptedEventArgs> eventHandler = rKQFg1kcu;
			EventHandler<SocketAcceptedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<SocketAcceptedEventArgs> value2 = (EventHandler<SocketAcceptedEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref rKQFg1kcu, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<SocketAcceptedEventArgs> eventHandler = rKQFg1kcu;
			EventHandler<SocketAcceptedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<SocketAcceptedEventArgs> value2 = (EventHandler<SocketAcceptedEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref rKQFg1kcu, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LinkTcpServer(LinkInfo linkinfo)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector(linkinfo);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LinkTcpServer(int prot)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		this._002Ector(LinkInfo.GetTcpServerLink(prot));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string GetId()
	{
		return dtggXFT8lfobaKamqf.HyNWOyy27P(138) + base.LinkInfo.Information;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void R20YTUCG5(IAsyncResult P_0)
	{
		try
		{
			Socket socket = CShegMLkG.EndAccept(P_0);
			CShegMLkG.BeginAccept(R20YTUCG5, CShegMLkG);
			oVGQsPC3f(socket);
		}
		catch (ObjectDisposedException)
		{
		}
		catch (Exception exception)
		{
			OnErrorOccurred(exception);
			Reopen();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		bGNPoZXWK(_0020: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Open()
	{
		try
		{
			CShegMLkG = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			CShegMLkG.Bind(new IPEndPoint(IPAddress.Any, base.LinkInfo.EGFdbTPFp()));
			CShegMLkG.Listen(100);
			CShegMLkG.BeginAccept(R20YTUCG5, CShegMLkG);
			base.LinkStatus = LinkStatus.Ready;
			return true;
		}
		catch (Exception exception)
		{
			OnErrorOccurred(exception);
			Close();
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void oVGQsPC3f(Socket P_0)
	{
		IPEndPoint iPEndPoint = (IPEndPoint)P_0.RemoteEndPoint;
		LinkTcpSocket linkTcpSocket = new LinkTcpSocket(LinkInfo.GetLinkInfoByTcpSocketMode(iPEndPoint.Address.ToString(), iPEndPoint.Port), P_0);
		if (linkTcpSocket.Open())
		{
			if (rKQFg1kcu != null)
			{
				rKQFg1kcu(this, new SocketAcceptedEventArgs(this, linkTcpSocket));
			}
		}
		else
		{
			linkTcpSocket.Dispose();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Send(byte[] buffer, int offset, int size)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		bGNPoZXWK(_0020: true);
		GC.SuppressFinalize(this);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void bGNPoZXWK(bool P_0)
	{
		base.LinkStatus = LinkStatus.Closed;
		if (CShegMLkG != null && P_0)
		{
			CShegMLkG.Close();
		}
		CShegMLkG = null;
	}
}
