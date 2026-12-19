using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using NJhfDE2ucl6It4Dgia;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication.Link;

public class LinkTcpSocket : NetworkBase, IDisposable
{
	[CompilerGenerated]
	private DateTime e1iRewe8k;

	protected Socket socket;

	private byte[] bHdZKRItD;

	public DateTime LastActiveTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return e1iRewe8k;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			e1iRewe8k = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal LinkTcpSocket(LinkInfo linkInfo, Socket socket)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector(linkInfo);
		this.socket = socket;
		LastActiveTime = DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected LinkTcpSocket(LinkInfo linkInfo)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		this._002Ector(linkInfo, null);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string GetId()
	{
		return dtggXFT8lfobaKamqf.HyNWOyy27P(156) + base.LinkInfo.Information;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		Dispose(disposing: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Send(byte[] buffer, int offset, int length)
	{
		if (!base.IsOpened)
		{
			return false;
		}
		try
		{
			socket.Send(buffer, offset, length, SocketFlags.None);
			OnMessageSent(Id, buffer, offset, length);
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
	public override bool Open()
	{
		try
		{
			bHdZKRItD = new byte[CommunicationBase.MessageBufferLength];
			socket.BeginReceive(bHdZKRItD, 0, bHdZKRItD.Length, SocketFlags.None, SJtlttbI6, null);
			base.LinkStatus = LinkStatus.Opened;
			OnConnected();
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
	private void SJtlttbI6(IAsyncResult P_0)
	{
		base.LinkStatus = LinkStatus.Busy;
		try
		{
			int num = socket.EndReceive(P_0);
			if (num > 0)
			{
				LastActiveTime = DateTime.Now;
				try
				{
					OnMessageReceived(Id, bHdZKRItD, num);
				}
				catch (Exception exception)
				{
					OnErrorOccurred(exception);
				}
				socket.BeginReceive(bHdZKRItD, 0, bHdZKRItD.Length, SocketFlags.None, SJtlttbI6, null);
				base.LinkStatus = LinkStatus.Ready;
			}
			else
			{
				Close();
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch (Exception exception2)
		{
			OnErrorOccurred(exception2);
			Close();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int IOControl(IOControlCode ioControlCode, byte[] optionInValue, byte[] optionOutValue)
	{
		return socket.IOControl(ioControlCode, optionInValue, optionOutValue);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return Id;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Timeout(TimeSpan timeout)
	{
		return LastActiveTime.Add(timeout) < DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void Dispose(bool disposing)
	{
		if (base.LinkStatus != LinkStatus.Closed)
		{
			base.LinkStatus = LinkStatus.Closed;
			OnDisconnect();
		}
		if (socket != null)
		{
			socket.Close();
		}
	}
}
