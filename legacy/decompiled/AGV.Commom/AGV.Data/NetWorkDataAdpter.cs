using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public class NetWorkDataAdpter : DataAdapterBase
{
	private Socket E3veREkRV8;

	private IPEndPoint H2ReCuEVYd;

	public override bool IsOpened
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return E3veREkRV8?.Connected ?? false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public NetWorkDataAdpter(string info)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		H2ReCuEVYd = eOWe7T5e0a(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override bool WriteCore(byte[] buffer, int offset, int count)
	{
		if (IsOpened)
		{
			try
			{
				return E3veREkRV8.Send(buffer, offset, count, SocketFlags.None) == buffer.Length;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IPEndPoint eOWe7T5e0a(string P_0)
	{
		if (P_0.Contains(":"))
		{
			string[] array = P_0.Split(new char[1] { ':' });
			return new IPEndPoint(IPAddress.Parse(array[0]), short.Parse(array[1]));
		}
		return new IPEndPoint(IPAddress.Loopback, short.Parse(P_0));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Read(byte[] buffer, int offset, int count)
	{
		try
		{
			if (SpinWait.SpinUntil(mZSeFSp93g, 1))
			{
				return E3veREkRV8.Receive(buffer, offset, count, SocketFlags.None);
			}
		}
		catch
		{
		}
		return 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool mZSeFSp93g()
	{
		if (IsOpened)
		{
			return E3veREkRV8.Available > 0;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		if (E3veREkRV8 != null)
		{
			E3veREkRV8.Close();
		}
		E3veREkRV8 = null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Open()
	{
		try
		{
			Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			socket.Connect(H2ReCuEVYd);
			Interlocked.Exchange(ref E3veREkRV8, socket)?.Close();
		}
		catch
		{
		}
	}
}
