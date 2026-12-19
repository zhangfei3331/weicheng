using System;
using System.Text;
using System.Threading;

namespace AGV.Call;

internal abstract class XmlMessageHelperBase : IXmlMessageHelper
{
	private Thread _thread;

	private object _locker = new object();

	private byte[] _data;

	private static readonly byte[] EmptyMessage = new byte[0];

	public bool IsOnline { get; private set; }

	protected bool StopFlag { get; private set; }

	protected byte[] SendData => _data;

	public event EventHandler<XmlMessageEventArgs> XmlMessage;

	public XmlMessageHelperBase()
	{
	}

	public void Start(string ip, int port)
	{
		if (_thread != null)
		{
			return;
		}
		lock (_locker)
		{
			if (_thread == null)
			{
				_thread = new Thread(ThreadMethod);
				_thread.Start(Tuple.Create(ip, port));
			}
		}
	}

	private void ThreadMethod(object state)
	{
		Tuple<string, int> tuple = state as Tuple<string, int>;
		Communicate(tuple.Item1, tuple.Item2);
	}

	protected abstract void Communicate(string ip, int port);

	protected string OnMessageReceive(string xml)
	{
		if (this.XmlMessage == null)
		{
			return null;
		}
		XmlMessageEventArgs e = new XmlMessageEventArgs();
		e.XmlMessage = xml;
		XmlMessageEventArgs e2 = e;
		this.XmlMessage(this, e2);
		return e2.XmlMessageReply;
	}

	public virtual void Stop()
	{
		StopFlag = true;
		_thread.Join();
	}

	public void SetXmlMessage(string message)
	{
		if (string.IsNullOrEmpty(message))
		{
			Interlocked.Exchange(ref _data, EmptyMessage);
		}
		else
		{
			Interlocked.Exchange(ref _data, Encoding.UTF8.GetBytes(message));
		}
	}
}
