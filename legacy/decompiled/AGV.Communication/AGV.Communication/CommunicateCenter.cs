using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Communication.Link;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication;

public sealed class CommunicateCenter : IDisposable
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public CommunicateCenter _003C_003E4__this;

		public NetworkBase link;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass28_0()
		{
			SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CAddOrReplaceLink_003Eb__0(object sender, CommunicateMessageEventArgs e)
		{
			_003C_003E4__this.jGb2Bj7LF(e);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CAddOrReplaceLink_003Eb__1(object sender, CommunicateMessageEventArgs e)
		{
			_003C_003E4__this.m4hX4D5Ft(e);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CAddOrReplaceLink_003Eb__2(object sender, CommunicateEventArgs e)
		{
			_003C_003E4__this.Vk5WfyaKg(link.Id);
		}
	}

	private static readonly TimeSpan UtNO2TWeG;

	private Dictionary<string, NetworkBase> iKl8Wtqtg;

	private readonly object NXFE8lfob;

	[CompilerGenerated]
	private EventHandler<CommunicateEventArgs> mKavmqf0J;

	[CompilerGenerated]
	private EventHandler<CommunicateEventArgs> OfDaEucl6;

	[CompilerGenerated]
	private EventHandler<CommunicateMessageEventArgs> yt4NDgiaZ;

	[CompilerGenerated]
	private EventHandler<CommunicateMessageEventArgs> G3WxPFJv3;

	[CompilerGenerated]
	private TimeSpan iFUCwaUlu;

	private List<LinkTcpServer> E793Pl2VT;

	private Timer CpuSr457C;

	public TimeSpan Timeout
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iFUCwaUlu;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			iFUCwaUlu = value;
		}
	}

	public int LinksCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return iKl8Wtqtg.Count;
		}
	}

	public int ServersCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return E793Pl2VT.Count;
		}
	}

	public NetworkBase this[string linkId]
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (iKl8Wtqtg.ContainsKey(linkId))
			{
				return iKl8Wtqtg[linkId];
			}
			return null;
		}
	}

	public event EventHandler<CommunicateEventArgs> LinkAddedInList
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<CommunicateEventArgs> eventHandler = mKavmqf0J;
			EventHandler<CommunicateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateEventArgs> value2 = (EventHandler<CommunicateEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref mKavmqf0J, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<CommunicateEventArgs> eventHandler = mKavmqf0J;
			EventHandler<CommunicateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateEventArgs> value2 = (EventHandler<CommunicateEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref mKavmqf0J, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CommunicateEventArgs> LinkRemoveFromList
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<CommunicateEventArgs> eventHandler = OfDaEucl6;
			EventHandler<CommunicateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateEventArgs> value2 = (EventHandler<CommunicateEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref OfDaEucl6, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<CommunicateEventArgs> eventHandler = OfDaEucl6;
			EventHandler<CommunicateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateEventArgs> value2 = (EventHandler<CommunicateEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref OfDaEucl6, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CommunicateMessageEventArgs> LinkMessageReceived
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<CommunicateMessageEventArgs> eventHandler = yt4NDgiaZ;
			EventHandler<CommunicateMessageEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateMessageEventArgs> value2 = (EventHandler<CommunicateMessageEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref yt4NDgiaZ, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<CommunicateMessageEventArgs> eventHandler = yt4NDgiaZ;
			EventHandler<CommunicateMessageEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateMessageEventArgs> value2 = (EventHandler<CommunicateMessageEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref yt4NDgiaZ, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CommunicateMessageEventArgs> LinkMessageSent
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<CommunicateMessageEventArgs> eventHandler = G3WxPFJv3;
			EventHandler<CommunicateMessageEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateMessageEventArgs> value2 = (EventHandler<CommunicateMessageEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref G3WxPFJv3, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<CommunicateMessageEventArgs> eventHandler = G3WxPFJv3;
			EventHandler<CommunicateMessageEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CommunicateMessageEventArgs> value2 = (EventHandler<CommunicateMessageEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref G3WxPFJv3, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CommunicateCenter()
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		iKl8Wtqtg = new Dictionary<string, NetworkBase>();
		NXFE8lfob = new object();
		E793Pl2VT = new List<LinkTcpServer>();
		base._002Ector();
		Timeout = TimeSpan.FromMinutes(15.0);
		CpuSr457C = new Timer(HQlLoi0Ky, null, UtNO2TWeG, UtNO2TWeG);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddOrReplaceLink(NetworkBase link)
	{
		_003C_003Ec__DisplayClass28_0 CS_0024_003C_003E8__locals14 = new _003C_003Ec__DisplayClass28_0();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.link = link;
		lock (NXFE8lfob)
		{
			if (iKl8Wtqtg.ContainsKey(CS_0024_003C_003E8__locals14.link.Id))
			{
				dXhTKjKFg(iKl8Wtqtg[CS_0024_003C_003E8__locals14.link.Id]);
			}
			iKl8Wtqtg[CS_0024_003C_003E8__locals14.link.Id] = CS_0024_003C_003E8__locals14.link;
		}
		CS_0024_003C_003E8__locals14.link.MessageReceived += [MethodImpl(MethodImplOptions.NoInlining)] (object sender, CommunicateMessageEventArgs e) =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.jGb2Bj7LF(e);
		};
		CS_0024_003C_003E8__locals14.link.MessageSent += [MethodImpl(MethodImplOptions.NoInlining)] (object sender, CommunicateMessageEventArgs e) =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.m4hX4D5Ft(e);
		};
		CS_0024_003C_003E8__locals14.link.Disconnect += [MethodImpl(MethodImplOptions.NoInlining)] (object sender, CommunicateEventArgs e) =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.Vk5WfyaKg(CS_0024_003C_003E8__locals14.link.Id);
		};
		J0tpaY8JQ(CS_0024_003C_003E8__locals14.link);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Vk5WfyaKg(string P_0)
	{
		NetworkBase networkBase = null;
		lock (NXFE8lfob)
		{
			if (iKl8Wtqtg.ContainsKey(P_0))
			{
				networkBase = iKl8Wtqtg[P_0];
				iKl8Wtqtg.Remove(P_0);
			}
		}
		if (networkBase != null)
		{
			dXhTKjKFg(networkBase);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ReadOnlyCollection<string> AllLinkId()
	{
		lock (NXFE8lfob)
		{
			return iKl8Wtqtg.Keys.ToList().AsReadOnly();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddServer(LinkTcpServer server)
	{
		if (E793Pl2VT.Contains(server))
		{
			return;
		}
		E793Pl2VT.Add(server);
		server.SocketAccepted += [MethodImpl(MethodImplOptions.NoInlining)] (object P_0, SocketAcceptedEventArgs P_1) =>
		{
			AddOrReplaceLink(P_1.Link);
		};
		if (!server.IsOpened)
		{
			server.Open();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool AddTcpClinet(string ip, int prot)
	{
		LinkTcpClient linkTcpClient = new LinkTcpClient(ip, prot);
		if (linkTcpClient.Open())
		{
			AddOrReplaceLink(linkTcpClient);
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void HQlLoi0Ky(object P_0)
	{
		List<NetworkBase> list = new List<NetworkBase>();
		lock (NXFE8lfob)
		{
			foreach (NetworkBase value in iKl8Wtqtg.Values)
			{
				if (value is LinkTcpSocket linkTcpSocket && linkTcpSocket.Timeout(Timeout))
				{
					list.Add(linkTcpSocket);
				}
				if (!value.IsOpened)
				{
					if (value.LinkType == LinkType.SerialPort || value.LinkType == LinkType.TcpClient)
					{
						value.Reopen();
					}
					else
					{
						list.Add(value);
					}
				}
			}
		}
		list.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (NetworkBase item) =>
		{
			item.Close();
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddMessageNeedSent(CommunicationMessage message)
	{
		ThreadPool.QueueUserWorkItem(k2UjC89b3, message);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void k2UjC89b3(object P_0)
	{
		CommunicationMessage communicationMessage = P_0 as CommunicationMessage;
		if (TryGetLink(communicationMessage.Address, out var link))
		{
			lock (link)
			{
				link.Send(communicationMessage.Content);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetLink(string linkId, out NetworkBase link)
	{
		lock (NXFE8lfob)
		{
			if (iKl8Wtqtg.ContainsKey(linkId))
			{
				link = iKl8Wtqtg[linkId];
				return true;
			}
			link = null;
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ContainsLink(string linkId)
	{
		return iKl8Wtqtg.ContainsKey(linkId);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ShutDownLink(string linkId)
	{
		if (TryGetLink(linkId, out var link))
		{
			link.Close();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Close()
	{
		MhYqhZgiq(_0020: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Dispose()
	{
		MhYqhZgiq(_0020: true);
		GC.SuppressFinalize(this);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void MhYqhZgiq(bool P_0)
	{
		if (P_0)
		{
			if (CpuSr457C != null)
			{
				CpuSr457C.Dispose();
			}
			if (E793Pl2VT != null)
			{
				E793Pl2VT.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (LinkTcpServer item) =>
				{
					item.Close();
				});
				E793Pl2VT = null;
			}
			if (iKl8Wtqtg != null)
			{
				List<NetworkBase> list;
				lock (NXFE8lfob)
				{
					list = iKl8Wtqtg.Values.ToList();
				}
				list.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (NetworkBase item) =>
				{
					item.Close();
				});
			}
		}
		iKl8Wtqtg = null;
		E793Pl2VT = null;
		CpuSr457C = null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void J0tpaY8JQ(NetworkBase P_0)
	{
		if (mKavmqf0J != null)
		{
			mKavmqf0J(this, new CommunicateEventArgs(P_0));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void dXhTKjKFg(NetworkBase P_0)
	{
		if (OfDaEucl6 != null)
		{
			OfDaEucl6(this, new CommunicateEventArgs(P_0));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void jGb2Bj7LF(CommunicateMessageEventArgs P_0)
	{
		if (yt4NDgiaZ != null)
		{
			yt4NDgiaZ(this, P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void m4hX4D5Ft(CommunicateMessageEventArgs P_0)
	{
		if (G3WxPFJv3 != null)
		{
			G3WxPFJv3(this, P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static CommunicateCenter()
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		UtNO2TWeG = TimeSpan.FromSeconds(20.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void zb87obKdt(object P_0, SocketAcceptedEventArgs P_1)
	{
		AddOrReplaceLink(P_1.Link);
	}
}
