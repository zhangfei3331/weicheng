using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace AGV.Call;

public class SocketCallClient
{
	private UploadMessage _uploadMessage;

	private IXmlMessageHelper _helper;

	private ConcurrentDictionary<Guid, Tuple<RequestBase, Action<Answer>>> _requests = new ConcurrentDictionary<Guid, Tuple<RequestBase, Action<Answer>>>();

	private IEnumerable<CallSetting> _settings = new List<CallSetting>();

	public bool IsOnline => _helper.IsOnline;

	public IEnumerable<CallSetting> CurrentSettings
	{
		get
		{
			IEnumerable<CallSetting> s = _settings;
			foreach (CallSetting item in s)
			{
				yield return item;
			}
		}
	}

	public SocketCallClient(string userId, string group)
	{
		_uploadMessage = new UploadMessage(Guid.NewGuid(), "PC", userId, group);
	}

	public void Start(bool tcp, string ip, int port)
	{
		if (tcp)
		{
			_helper = new TCPXmlMessageHelper();
		}
		else
		{
			_helper = new UDPXmlMessageHelper();
		}
		_helper.XmlMessage += _helper_XmlMessage;
		_helper.SetXmlMessage(GetUploadMessageString());
		_helper.Start(ip, port);
	}

	private void _helper_XmlMessage(object sender, XmlMessageEventArgs e)
	{
		if (string.IsNullOrEmpty(e.XmlMessage))
		{
			return;
		}
		DownloadMessage downloadMessage = DownloadMessage.ParseXml(e.XmlMessage);
		Interlocked.Exchange(ref _settings, downloadMessage.Settings);
		foreach (Answer answer in downloadMessage.Answers)
		{
			if (_requests.TryRemove(answer.Id, out var value) && value.Item2 != null)
			{
				value.Item2(answer);
			}
		}
	}

	public void AddRequrest(RequestBase request, Action<Answer> answerAction)
	{
		_requests.TryAdd(request.Id, Tuple.Create(request, answerAction));
		_helper.SetXmlMessage(GetUploadMessageString());
	}

	private string GetUploadMessageString()
	{
		_uploadMessage.Requests = _requests.Values.Select((Tuple<RequestBase, Action<Answer>> item) => item.Item1).ToArray();
		return _uploadMessage.ToXml();
	}

	public void Close()
	{
		_helper.Stop();
	}
}
