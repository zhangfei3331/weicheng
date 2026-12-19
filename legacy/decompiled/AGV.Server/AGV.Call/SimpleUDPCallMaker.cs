using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Xml.Serialization;

namespace AGV.Call;

public class SimpleUDPCallMaker : ICallMaker
{
	[XmlAttribute]
	public string IP { get; set; }

	[XmlAttribute]
	public int Port { get; set; }

	[XmlAttribute]
	public string ClientType { get; set; }

	[XmlAttribute]
	public string UserID { get; set; }

	public bool MakeCall(RequestBase request, out string message)
	{
		Answer answer;
		bool result = MakeCall(request, out answer);
		if (answer == null)
		{
			message = "连接服务器失败";
		}
		else
		{
			message = answer.Info;
		}
		return result;
	}

	public void Start()
	{
	}

	public void Close()
	{
	}

	public bool MakeCall(RequestBase request, out Answer answer)
	{
		UploadMessage uploadMessage = new UploadMessage(Guid.NewGuid(), ClientType, UserID, "NULL");
		uploadMessage.Requests = new RequestBase[1] { request };
		string s = uploadMessage.ToXml();
		try
		{
			using UdpClient udpClient = new UdpClient();
			IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(IP), Port);
			udpClient.Connect(remoteEP);
			udpClient.Client.SendTimeout = 1000;
			udpClient.Client.ReceiveTimeout = 1000;
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			udpClient.Send(bytes, bytes.Length);
			byte[] array = udpClient.Receive(ref remoteEP);
			if (array.Length > 1)
			{
				DownloadMessage downloadMessage = DownloadMessage.Prase(array, 0, array.Length);
				if (downloadMessage.Answers.Count == 1)
				{
					answer = downloadMessage.Answers[0];
					return answer.Result == AnswerResult.Success;
				}
			}
		}
		catch
		{
		}
		answer = null;
		return false;
	}
}
