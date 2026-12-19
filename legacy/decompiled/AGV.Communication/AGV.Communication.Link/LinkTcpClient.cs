using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using NJhfDE2ucl6It4Dgia;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication.Link;

public sealed class LinkTcpClient : LinkTcpSocket
{
	public override string Id
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return dtggXFT8lfobaKamqf.HyNWOyy27P(120) + base.LinkInfo.Information;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LinkTcpClient(LinkInfo linkinfo)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector(linkinfo);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LinkTcpClient(string server, int prot)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		this._002Ector(LinkInfo.GetTcpClientLink(server, prot));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Open()
	{
		if (DTWhdHRx1())
		{
			return base.Open();
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool DTWhdHRx1()
	{
		try
		{
			socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.OutOfBandInline, optionValue: false);
			socket.Blocking = true;
			socket.Connect(base.LinkInfo.vXcB7rPcq());
			OnConnected();
			return true;
		}
		catch (Exception exception)
		{
			OnErrorOccurred(exception);
			base.LinkStatus = LinkStatus.Closed;
			return false;
		}
	}
}
