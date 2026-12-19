using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace AGV.Call;

internal class UDPXmlMessageHelper : XmlMessageHelperBase
{
	protected override void Communicate(string ip, int port)
	{
		IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(ip), port);
		while (!base.StopFlag)
		{
			try
			{
				using UdpClient udpClient = new UdpClient();
				udpClient.Connect(remoteEP);
				udpClient.Client.SendTimeout = 1000;
				udpClient.Client.ReceiveTimeout = 1000;
				while (!base.StopFlag)
				{
					try
					{
						byte[] sendData = base.SendData;
						if (sendData == null || sendData.Length == 0)
						{
							Thread.Sleep(100);
							continue;
						}
						udpClient.Send(sendData, sendData.Length);
						byte[] array = udpClient.Receive(ref remoteEP);
						if (array.Length > 1)
						{
							string xml = Encoding.UTF8.GetString(array);
							string text = OnMessageReceive(xml);
							Thread.Sleep(100);
							continue;
						}
					}
					catch
					{
						continue;
					}
					break;
				}
				udpClient.Close();
			}
			catch
			{
			}
		}
	}
}
