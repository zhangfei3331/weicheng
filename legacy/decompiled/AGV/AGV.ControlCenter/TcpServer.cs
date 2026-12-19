using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV.ControlCenter;

internal class TcpServer
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Init()
	{
		System.Threading.Tasks.Task.Run([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			byte[] array = new byte[256];
			ILog logger = LogManager.GetLogger("AGV");
			TcpListener tcpListener = new TcpListener(IPAddress.Any, 2500);
			tcpListener.Start();
			string empty = string.Empty;
			TcpClient tcpClient = null;
			try
			{
				while (true)
				{
					tcpClient = tcpListener.AcceptTcpClient();
					using (NetworkStream networkStream = tcpClient.GetStream())
					{
						empty = null;
						int count;
						while ((count = networkStream.Read(array, 0, array.Length)) != 0)
						{
							empty = Encoding.UTF8.GetString(array, 0, count);
							logger.Info("received:" + empty);
						}
					}
					Thread.Sleep(10);
				}
			}
			catch (Exception)
			{
				tcpClient.Close();
			}
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TcpServer()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
