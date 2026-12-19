using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication;

public abstract class CommunicationBase
{
	[CompilerGenerated]
	private EventHandler<ErrorOccurredEventArgs> de25EAjHF;

	[CompilerGenerated]
	private EventHandler<CommunicateMessageEventArgs> LrYwTc212;

	[CompilerGenerated]
	private EventHandler<CommunicateMessageEventArgs> mbAixrOth;

	[CompilerGenerated]
	private EventHandler<CommunicateEventArgs> Qm09BxW4x;

	[CompilerGenerated]
	private EventHandler<CommunicateEventArgs> zVns5xpsM;

	[CompilerGenerated]
	private LinkInfo Y2G148e4Q;

	[CompilerGenerated]
	private LinkStatus tmXIeC4Eg;

	private static int vDxoLon8V;

	public LinkInfo LinkInfo
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Y2G148e4Q;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Y2G148e4Q = value;
		}
	}

	public LinkType LinkType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return LinkInfo.LinkType;
		}
	}

	public LinkStatus LinkStatus
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tmXIeC4Eg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			tmXIeC4Eg = value;
		}
	}

	public static int MessageBufferLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return vDxoLon8V;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (value > 0)
			{
				vDxoLon8V = value;
			}
		}
	}

	public abstract string Id { get; }

	public event EventHandler<ErrorOccurredEventArgs> ErrorOccurred
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<ErrorOccurredEventArgs> eventHandler = de25EAjHF;
			EventHandler<ErrorOccurredEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ErrorOccurredEventArgs> value2 = (EventHandler<ErrorOccurredEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref de25EAjHF, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<ErrorOccurredEventArgs> eventHandler = de25EAjHF;
			EventHandler<ErrorOccurredEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ErrorOccurredEventArgs> value2 = (EventHandler<ErrorOccurredEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref de25EAjHF, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CommunicateMessageEventArgs> MessageReceived
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<CommunicateMessageEventArgs> eventHandler = LrYwTc212;
			EventHandler<CommunicateMessageEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateMessageEventArgs> value2 = (EventHandler<CommunicateMessageEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref LrYwTc212, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<CommunicateMessageEventArgs> eventHandler = LrYwTc212;
			EventHandler<CommunicateMessageEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateMessageEventArgs> value2 = (EventHandler<CommunicateMessageEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref LrYwTc212, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CommunicateMessageEventArgs> MessageSent
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<CommunicateMessageEventArgs> eventHandler = mbAixrOth;
			EventHandler<CommunicateMessageEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateMessageEventArgs> value2 = (EventHandler<CommunicateMessageEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref mbAixrOth, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<CommunicateMessageEventArgs> eventHandler = mbAixrOth;
			EventHandler<CommunicateMessageEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateMessageEventArgs> value2 = (EventHandler<CommunicateMessageEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref mbAixrOth, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CommunicateEventArgs> Connect
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<CommunicateEventArgs> eventHandler = Qm09BxW4x;
			EventHandler<CommunicateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateEventArgs> value2 = (EventHandler<CommunicateEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Qm09BxW4x, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<CommunicateEventArgs> eventHandler = Qm09BxW4x;
			EventHandler<CommunicateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateEventArgs> value2 = (EventHandler<CommunicateEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Qm09BxW4x, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CommunicateEventArgs> Disconnect
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<CommunicateEventArgs> eventHandler = zVns5xpsM;
			EventHandler<CommunicateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateEventArgs> value2 = (EventHandler<CommunicateEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref zVns5xpsM, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<CommunicateEventArgs> eventHandler = zVns5xpsM;
			EventHandler<CommunicateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateEventArgs> value2 = (EventHandler<CommunicateEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref zVns5xpsM, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected CommunicationBase(LinkInfo linkInfo)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector();
		LinkInfo = linkInfo;
	}

	public abstract bool Open();

	public abstract void Close();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Reopen()
	{
		try
		{
			Close();
			Thread.Sleep(1000);
			return Open();
		}
		catch (Exception exception)
		{
			OnErrorOccurred(exception);
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return Id;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Send(byte[] buffer)
	{
		return Send(buffer, 0, buffer.Length);
	}

	public abstract bool Send(byte[] buffer, int offset, int size);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnErrorOccurred(Exception exception)
	{
		if (de25EAjHF != null)
		{
			de25EAjHF(this, new ErrorOccurredEventArgs(this, exception));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnMessageReceived(string address, byte[] messageContent, int messageLenth)
	{
		if (LrYwTc212 != null)
		{
			CommunicationMessage message = new CommunicationMessage(address, messageContent.Take(messageLenth));
			LrYwTc212(this, new CommunicateMessageEventArgs(this, message));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnMessageSent(string address, byte[] messageContent, int messageOffset, int messageLenth)
	{
		if (mbAixrOth != null)
		{
			CommunicationMessage message = new CommunicationMessage(address, messageContent.Skip(messageOffset).Take(messageLenth));
			mbAixrOth(this, new CommunicateMessageEventArgs(this, message));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnDisconnect()
	{
		if (zVns5xpsM != null)
		{
			zVns5xpsM(this, new CommunicateEventArgs(this));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnConnected()
	{
		if (Qm09BxW4x != null)
		{
			Qm09BxW4x(this, new CommunicateEventArgs(this));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static CommunicationBase()
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		vDxoLon8V = 1024;
	}
}
